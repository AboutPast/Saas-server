using Magic.Application.Plugins.Dxjd.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;

namespace Magic.Application.Plugins.AnHuiJiShi;

/// <summary>
/// 安徽模拟机计时接口
/// </summary>
[ApiDescriptionSettings("Application", Name = "AnHuiJiShi")]
public class AnHuiJiShiApi : IDynamicApiController, ISingleton
{
    private readonly AnHuiJiShiHttpClient _httpClient;

    public AnHuiJiShiApi(AnHuiJiShiHttpClient httpClient)
    {
        _httpClient = httpClient;
    }
    /// <summary>
    /// 学员信息查询
    /// </summary>
    /// <param name="input">查询参数（手机号）</param>
    /// <returns>学员档案信息</returns>
    [HttpGet("/AnHuiJiShi/studentInfoQuery")]
    [AllowAnonymous]
    public async Task<AnHuiJiShiResult<StudentInfoQueryOutput>> StudentInfoQuery([FromQuery] StudentInfoQueryInput input)
    {
        var url = $"/cq_interfaceservice/studentinfoquery?phone={input.Phone}";
        var result = await _httpClient.GetAsync<StudentInfoQueryOutput>(url);
        return result;
    }

    /// <summary>
    /// 教练信息查询
    /// </summary>
    /// <param name="input">查询参数（教练编码）</param>
    /// <returns>教练档案信息</returns>
    [HttpGet("/AnHuiJiShi/teacherInfoQuery")]
    [AllowAnonymous]
    public async Task<AnHuiJiShiResult<TeacherInfoQueryOutput>> TeacherInfoQuery([FromQuery] TeacherInfoQueryInput input)
    {
        var url = $"/cq_interfaceservice/teacher?teacherCode={input.TeacherCode}";
        var result = await _httpClient.GetAsync<TeacherInfoQueryOutput>(url);
        return result;
    }

    /// <summary>
    /// 理论过程图片上传（签到、签退照片、过程中照片）
    /// </summary>
    /// <param name="input">图片上传参数</param>
    /// <returns>上传结果</returns>
    [HttpPost("/AnHuiJiShi/JsNonCarImageup")]
    public async Task<AnHuiJiShiResult<object>> JsNonCarImageup([FromBody] JsNonCarImageupInput input)
    {
        var result = await _httpClient.PostAsync<object>("/cq_interfaceservice/JsNonCarImageup", input);
        return result;
    }

    /// <summary>
    /// 上传理论教学日志培训照片（签到、签退照片）
    /// </summary>
    /// <remarks>参考部标协议：A5.3 文件资料信息接口</remarks>
    /// <param name="fullPath">图片链接</param>
    /// <param name="fileName">图片名字</param>
    /// <returns>上传结果（含文件ID，可循环使用）</returns>
    [HttpPost("/AnHuiJiShi/imageup")]
    public async Task<AnHuiJiShiResult<ImageUpOutput>> Imageup(string fullPath, string fileName)
    {
        await using var uploadStream = File.OpenRead(fullPath);
        using var content = new MultipartFormDataContent();
        content.Add(new StreamContent(uploadStream), "file", fileName);
        var url = $"/cq_interfaceservice/imageup/simulation";
        var result = await _httpClient.PostFormAsync<ImageUpOutput>(url, content);
        return result;
    }

    /// <summary>
    /// 上传教学日志（电子教学日志上报）
    /// </summary>
    /// <remarks>参数详见表A.10</remarks>
    /// <param name="input">教学日志数据</param>
    /// <returns>上传结果</returns>
    [HttpPost("/AnHuiJiShi/classRecord")]
    public async Task<AnHuiJiShiResult<ClassRecordOutput>> ClassRecord([FromBody] ClassRecordInput input)
    {
        var result = await _httpClient.PostAsync<ClassRecordOutput>("/cq_interfaceservice/classrecord", input);
        return result;
    }
}