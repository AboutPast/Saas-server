using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Service.FacialAccess.Dto
{
    public class FacialAccessInput
    {

    }
    public class FacialAccessAuthInput
    {
        /// <summary>
        /// 设备编号(用户账号)
        /// </summary>
        [Required]
        public string DeviceNumber { get; set; }
        /// <summary>
        /// 用户密码(默认123456)
        /// </summary>
        [Required]
        public string PassWord { get; set; }
        /// <summary>
        /// 签名（deviceNumber+passWord+timestamp 进行两次32位的MD5加密）
        /// </summary>
        [Required]
        public string Sign { get; set; }
        /// <summary>
        /// 系统时间戳 System.currentTimeMillis()
        /// </summary>
        [Required]
        public string Timestamp { get; set; }
    }
    public class FacialAccessAuthOutput
    { 
        public string Token { get; set; }
        public string ExpireTime { get; set; }
    }

    public class PersonListInput
    { 
        public string Token { get; set; }
        public string DeviceNumber { get; set; }
    }
    public class PersonListOutput
    { 
        public string PersonNumber { get; set; }
        public string UpdateTime { get; set; }
    }
    public class PersonInfoInput
    { 
        public string DeviceNumber { get; set; }
        public string PersonNumbers { get; set; }
        public int StartIndex { get; set; }
        public int Length { get; set; }
    }
    public class PersonInfoOutput
    { 
        public string PersonNumber { get; set; }
        public string Name { get; set; }
        public string IdCard { get; set; }
        public string IcCard { get; set; }
        public string FaceImage { get; set; }
        public string UpdateTime { get; set; }
        public string ExtendInfo { get; set; }
    }

    public class FacialAccessResult<T>
    {
        public int? Code { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
        public int SumSize { get; set; }
    }
    public class SyncErrorInput
    { 
        public string DeviceNumber { get; set; }
        public string PersonNumber { get; set; }
        public string PersonName { get; set; }
        public string ErrorHint { get; set; }
    }
    public class UploadRecordInput
    {
        public string DeviceNumber { get; set; }
        public string Name { get; set; }
        public string PersonNumber { get; set; }
        /// <summary>
        /// 识别时间，时间戳（毫秒），13 位
        /// </summary>
        public string RecognizeTime { get; set; }
        /// <summary>
        /// 相似度
        /// </summary>
        public float Similarity { get; set; }
        
        public string IcCard { get; set; }
        /// <summary>
        /// 身份证
        /// </summary>
        public string IdCard { get; set; }
        /// <summary>
        /// 识别类型
        /// </summary>
        /*
         -1: 失败失败（识别失败的情况 ，没有人员信息）
            1:人脸-------->0
            2:IC 卡------>1
            人卡核验----->2
            3:身份证号-->3
            人证核验----->4
            4:指令开门-->5
            健康码-------->6
         */
        public int RecognizeType {  get; set; }
        /// <summary>
        /// 人脸图片（文件数据流）
        /// </summary>
        public byte FaceImage { get; set; }
        /// <summary>
        /// 体温记录
        /// </summary>
        public float Temperature { get; set; }
        /// <summary>
        /// 扩展字段
        /// </summary>
        public string ExtendInfo { get; set; }

    }
}
