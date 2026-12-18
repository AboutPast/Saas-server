using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Baidu.Aip.Face;
using Furion.DependencyInjection;
using Furion.FriendlyException;
using Magic.Core.Service;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
public class BaiduFace : ITransient
{
    private readonly SysConfigService _sysConfigService;
    private string _faceAccessKeyId;
    private string _faceSigningKey;

    public BaiduFace(SysConfigService sysConfigService)
    {
        _sysConfigService = sysConfigService;
    }

    private async Task InitializeKeys()
    {
        _faceAccessKeyId = await _sysConfigService.GetConfigCache("BAIDU_FACE_ACCESSKEY_ID");
        _faceSigningKey = await _sysConfigService.GetConfigCache("BAIDU_FACE_SECRETKEY");
    }

    private async Task<Face> GetFaceApi()
    {
        await InitializeKeys();
        return new Face(_faceAccessKeyId, _faceSigningKey);
    }
    public class CompareFaceInput
    { 
        public string Face1 { get; set; }
        public string Face2 { get; set; }
    }
    /// <summary>
    /// 检测人脸识别照片
    /// </summary>
    /// <param name="face"></param>
    /// <returns></returns>
    public async Task<bool> CheckFace(string face)
    {
        face = face.Replace(' ', '+');
        if (face.Length > 1048576)
            throw Oops.Bah("图像太大");
        if (!Regex.IsMatch(face, @"^([A-Za-z0-9+/]{4})*([A-Za-z0-9+/]{4}|[A-Za-z0-9+/]{3}=|[A-Za-z0-9+/]{2}==)$"))
            throw Oops.Bah("图像不正确");

        var faceAccessKeyId = await _sysConfigService.GetConfigCache("BAIDU_FACE_ACCESSKEY_ID");
        var faceSigningKey = await _sysConfigService.GetConfigCache("BAIDU_FACE_SECRETKEY");
        //百度云人脸检测
        //https://cloud.baidu.com/doc/FACE/s/yk37c1u4t
        Face faceApi = new Face(faceAccessKeyId, faceSigningKey);
        Dictionary<string, object> field = new Dictionary<string, object>();
        field["face_field"] = "quality";    //只需要返回人脸质量信息
        JObject jsData = faceApi.Detect(face, "BASE64", field);
        if (jsData == null || !jsData.ContainsKey("error_code") || jsData["error_code"].ToString() != "0")
            throw Oops.Bah("人脸检测失败");
        JObject jsResult = (JObject)jsData["result"];
        int face_num = int.Parse(jsResult["face_num"].ToString());
        if (face_num < 1)
            throw Oops.Bah("未检测到人脸信息");
        if (face_num > 1)
            throw Oops.Bah("检测到多张人脸信息，请确保只录入一张人脸");

        JObject quality = (JObject)(((JArray)(jsResult["face_list"]))[0])["quality"];   //人脸质量信息。face_field包含quality时返回
        double blur = double.Parse(quality["blur"].ToString()); //人脸模糊程度，范围[0~1]，0表示清晰，1表示模糊
        double illumination = double.Parse(quality["illumination"].ToString()); //取值范围在[0~255], 表示脸部区域的光照程度 越大表示光照越好
        double completeness = int.Parse(quality["completeness"].ToString()); //人脸完整度，0或1, 0为人脸溢出图像边界，1为人脸都在图像边界内
        JObject occlusion = (JObject)quality["occlusion"];//人脸各部分遮挡的概率，范围[0~1]，0表示完整，1表示不完整
        double left_eye = double.Parse(occlusion["left_eye"].ToString()); //左眼遮挡比例，[0-1] ，1表示完全遮挡
        double right_eye = double.Parse(occlusion["right_eye"].ToString()); //右眼遮挡比例，[0-1] ， 1表示完全遮挡
        double nose = double.Parse(occlusion["nose"].ToString()); //鼻子遮挡比例，[0-1] ， 1表示完全遮挡
        double mouth = double.Parse(occlusion["mouth"].ToString()); //嘴巴遮挡比例，[0-1] ， 1表示完全遮挡
        double left_cheek = double.Parse(occlusion["left_cheek"].ToString()); //左脸颊遮挡比例，[0-1] ， 1表示完全遮挡
        double right_cheek = double.Parse(occlusion["right_cheek"].ToString()); //右脸颊遮挡比例，[0-1] ， 1表示完全遮挡
        double chin = double.Parse(occlusion["chin_contour"].ToString()); //下巴遮挡比例，，[0-1] ， 1表示完全遮挡

        if (blur > 0.4)
            throw Oops.Bah("请保证人脸清晰");
        if (illumination < 100)
            throw Oops.Bah("请在明亮的环境下录入");
        if (completeness < 0.9)
            throw Oops.Bah("请录入整个人脸");
        const double maxOcclusion = 0.15;
        if (left_eye > maxOcclusion || right_eye > maxOcclusion || nose > maxOcclusion
            || mouth > maxOcclusion || left_cheek > maxOcclusion || right_cheek > maxOcclusion || chin > maxOcclusion)
            throw Oops.Bah("请不要遮挡面部");


        return true;
    }
    /// <summary>
    /// 人脸对比
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    public async Task<bool> CompareFace(CompareFaceInput input)
    {
        var faceAccessKeyId = await _sysConfigService.GetConfigCache("BAIDU_FACE_ACCESSKEY_ID");
        var faceSigningKey = await _sysConfigService.GetConfigCache("BAIDU_FACE_SECRETKEY");
        string face1 = input.Face1;
        string face2 = input.Face2;
        if (face1.Length > 1048576 || face2.Length > 1048576)
            throw Oops.Bah("图像太大");
        if (!Regex.IsMatch(face1, @"^([A-Za-z0-9+/]{4})*([A-Za-z0-9+/]{4}|[A-Za-z0-9+/]{3}=|[A-Za-z0-9+/]{2}==)$"))
            throw Oops.Bah("图像不正确");

        //百度云人脸比对
        //https://cloud.baidu.com/doc/FACE/s/Lk37c1tpf
        Face faceApi = new Face(faceAccessKeyId, faceSigningKey);

        JObject img1 = new JObject();
        img1["image"] = face1;
        img1["image_type"] = "BASE64";
        img1["face_type"] = "LIVE";
        img1["quality_control"] = "LOW";
        img1["liveness_control"] = "HIGH";

        JObject img2 = new JObject();
        img2["image"] = face2;
        img2["image_type"] = "BASE64";
        img2["face_type"] = "LIVE";
        img2["quality_control"] = "LOW";
        img2["liveness_control"] = "HIGH";

        JArray imgs = new JArray();
        imgs.Add(img1);
        imgs.Add(img2);

        JObject jsData = faceApi.Match(imgs);
        if (jsData == null || !jsData.ContainsKey("error_code") || jsData["error_code"].ToString() != "0")
            throw Oops.Bah("人脸比对失败");
        JObject jsResult = (JObject)jsData["result"];

        float score = float.Parse(jsResult["score"].ToString());
        if (score < 60)
            throw Oops.Bah("人脸比对结果：相似度低");

        return true;
    }
    private string ValidateImage(string image)
    {
        var face = image.Replace(' ', '+');
        if (face.Length > 1048576)
            throw new ArgumentException("图像太大");
        if (!Regex.IsMatch(face, @"^([A-Za-z0-9+/]{4})*([A-Za-z0-9+/]{4}|[A-Za-z0-9+/]{3}=|[A-Za-z0-9+/]{2}==)$"))
            throw new ArgumentException("图像不正确");
        return face;
    }

    public async Task<string> SearchAsync(string image, string imageType, string groupIdList)
    {
        var face = ValidateImage(image);
        var faceApi = await GetFaceApi();
        var field = new Dictionary<string, object> { { "match_threshold", 80 } };
        var jsData = faceApi.Search(face, "BASE64", "studentFace", field);
        var userList = (JArray)jsData["result"]["user_list"];
        var firstUser = userList.FirstOrDefault() as JObject;
        return firstUser?["user_id"]?.Value<string>();
    }

    public async Task<JObject> UserAddAsync([FromBody]string image, string imageType, string groupId, string userId)
    {
        var face = ValidateImage(image);
        var faceApi = await GetFaceApi();
        return faceApi.UserAdd(face, imageType, groupId, userId);
    }

    public async Task<JObject> UserUpdateAsync(string image, string imageType, string groupId, string userId)
    {
        var face = ValidateImage(image);
        var faceApi = await GetFaceApi();
        return faceApi.UserUpdate(face, imageType, groupId, userId);
    }

    public async Task<JObject> UserDeleteAsync(string groupId, string userId, Dictionary<string, object> options = null)
    {
        var faceApi = await GetFaceApi();
        return faceApi.UserDelete(groupId, userId);
    }

    public async Task<JObject> UserGet(string userId, string groupId)
    {
        var faceApi = await GetFaceApi();
        return faceApi.UserGet(groupId, userId);
    }
}

