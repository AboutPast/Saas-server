using System.ComponentModel.DataAnnotations;

namespace Magic.Application.Plugins.AnHuiJiShi;

/// <summary>
/// 学员信息查询输入
/// </summary>
public class StudentInfoQueryInput
{
    /// <summary>
    /// 手机号
    /// </summary>
    [Required]
    public string Phone { get; set; }
}

/// <summary>
/// 学员信息查询输出
/// </summary>
public class StudentInfoQueryOutput
{
    /// <summary>
    /// 机构编码
    /// </summary>
    public string inscode { get; set; }

    /// <summary>
    /// 学员编号
    /// </summary>
    public string stunum { get; set; }

    /// <summary>
    /// 证件类型（1:身份证）
    /// </summary>
    public string cardtype { get; set; }

    /// <summary>
    /// 身份证号
    /// </summary>
    public string idcard { get; set; }

    /// <summary>
    /// 国籍
    /// </summary>
    public string nationality { get; set; }

    /// <summary>
    /// 姓名
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// 性别（1:男，2:女）
    /// </summary>
    public string sex { get; set; }

    /// <summary>
    /// 手机号
    /// </summary>
    public string phone { get; set; }

    /// <summary>
    /// 地址
    /// </summary>
    public string address { get; set; }

    /// <summary>
    /// 照片（学员档案照片URL）
    /// </summary>
    public string photo { get; set; }

    /// <summary>
    /// 指纹
    /// </summary>
    public string fingerprint { get; set; }

    /// <summary>
    /// 业务类型
    /// </summary>
    public string busitype { get; set; }

    /// <summary>
    /// 驾驶证号
    /// </summary>
    public string drillicnum { get; set; }

    /// <summary>
    /// 初次领证日期
    /// </summary>
    public string fstdrillicdate { get; set; }

    /// <summary>
    /// 原准驾车型
    /// </summary>
    public string perdrillictype { get; set; }

    /// <summary>
    /// 培训车型（C1/C2/C3/A1/A2/A3/B1/B2等）
    /// </summary>
    public string traintype { get; set; }

    /// <summary>
    /// 申请日期
    /// </summary>
    public string applydate { get; set; }
}

/// <summary>
/// 教练信息查询输入
/// </summary>
public class TeacherInfoQueryInput
{
    /// <summary>
    /// 教练编码/手机号
    /// </summary>
    [Required]
    public string TeacherCode { get; set; }
}

/// <summary>
/// 教练信息查询输出
/// </summary>
public class TeacherInfoQueryOutput
{
    /// <summary>
    /// 教师ID
    /// </summary>
    public string teacherid { get; set; }

    /// <summary>
    /// 身份证号
    /// </summary>
    public string idcard { get; set; }

    /// <summary>
    /// 机构编码
    /// </summary>
    public string orgcode { get; set; }

    /// <summary>
    /// 姓名
    /// </summary>
    public string name { get; set; }

    /// <summary>
    /// 教学类型（1）
    /// </summary>
    public string teachtype { get; set; }

    /// <summary>
    /// 教师编码
    /// </summary>
    public string teachercode { get; set; }

    /// <summary>
    /// 机构编码
    /// </summary>
    public string inscode { get; set; }

    /// <summary>
    /// 教练编号
    /// </summary>
    public string coachnum { get; set; }

    /// <summary>
    /// 准驾车型（C1/C2等）
    /// </summary>
    public string normalcartype { get; set; }

    /// <summary>
    /// 机构ID
    /// </summary>
    public string orgid { get; set; }
}

/// <summary>
/// 理论过程图片上传输入（签到、签退照片、过程中照片）
/// </summary>
public class JsNonCarImageupInput
{
    /// <summary>
    /// 驾培机构平台编号
    /// </summary>
    [Required]
    public string inscode { get; set; }

    /// <summary>
    /// 学员编号
    /// </summary>
    [Required]
    public string stunum { get; set; }

    /// <summary>
    /// 教练编号（可选，统一编号）
    /// </summary>
    public string coachnum { get; set; }

    /// <summary>
    /// 课程编码（见A.4.2）
    /// </summary>
    [Required]
    public string subjcode { get; set; }

    /// <summary>
    /// 终端编号
    /// </summary>
    [Required]
    public string devnum { get; set; }

    /// <summary>
    /// 照片编号（长度10位）
    /// </summary>
    [Required]
    public string picno { get; set; }

    /// <summary>
    /// 事件类型（1:学员培训过程中拍照；2:学员登录拍照；3:学员登出拍照）
    /// </summary>
    [Required]
    public string reason { get; set; }

    /// <summary>
    /// 培训类型（2:课堂教学；3:模拟器教学；4:远程教学；5:智能教练）
    /// </summary>
    [Required]
    public string type { get; set; }

    /// <summary>
    /// 课堂ID
    /// </summary>
    [Required]
    public int classid { get; set; }

    /// <summary>
    /// 图片资料的地址（网络地址，可以直接访问）
    /// </summary>
    [Required]
    public string picurl { get; set; }

    /// <summary>
    /// 图片尺寸（1:320x240；2:640x480；3:800x600；4:1024x768；5:176x144[Qcif]；6:352x288[Cif]；7:704x288[HALF D1]）
    /// </summary>
    [Required]
    public string size { get; set; }

    /// <summary>
    /// 定位时间/照片时间（毫秒为单位时间戳）
    /// </summary>
    [Required]
    public long postime { get; set; }

    /// <summary>
    /// 经度
    /// </summary>
    public double? longitude { get; set; }

    /// <summary>
    /// 纬度
    /// </summary>
    public double? latitude { get; set; }

    /// <summary>
    /// 报警标识
    /// </summary>
    public long? alarmflag { get; set; }

    /// <summary>
    /// 状态
    /// </summary>
    [Required]
    public long stateflag { get; set; }

    /// <summary>
    /// 上传方式（1:平台拍照指令后上传；2:平台查询要求上传；129:终端主动照片上传；255:停止拍照并上传图片）
    /// </summary>
    public int? mode { get; set; }

    /// <summary>
    /// 摄像头通道号
    /// </summary>
    public int? camerach { get; set; }

    /// <summary>
    /// 人脸识别
    /// </summary>
    public int? recognition { get; set; }
}

/// <summary>
/// 上传理论教学日志培训照片输入（签到、签退照片）
/// </summary>
public class ImageUpInput
{
    /// <summary>
    /// 文件业务类型（simulation:模拟教学过程照片）
    /// </summary>
    [Required]
    public string Type { get; set; }

    /// <summary>
    /// 图片文件内容（Base64编码或文件流）
    /// </summary>
    [Required]
    public IFormFile File { get; set; }
}

/// <summary>
/// 上传理论教学日志培训照片输出
/// </summary>
public class ImageUpOutput
{
    /// <summary>
    /// 成功上传的文件ID（接收方自行编号，可循环使用）
    /// </summary>
    public string id { get; set; }
}

/// <summary>
/// 上传教学日志输入（电子教学日志请求报文）
/// </summary>
public class ClassRecordInput
{
    /// <summary>
    /// 培训机构编号（统一编号）
    /// </summary>
    [Required]
    public string inscode { get; set; }

    /// <summary>
    /// 学员编号（统一编号）
    /// </summary>
    [Required]
    public string stunum { get; set; }

    /// <summary>
    /// 教练员编号（统一编号）
    /// </summary>
    [Required]
    public string coachnum { get; set; }

    /// <summary>
    /// 设备编号
    /// </summary>
    [Required]
    public string simunum { get; set; }

    /// <summary>
    /// 签到照片（长度10位，图片文件1ID）
    /// </summary>
    [Required]
    public string photo1 { get; set; }

    /// <summary>
    /// 随机照片（长度10位，超过15分钟的教学必签）
    /// </summary>
    //[Required]
    public string photo2 { get; set; }

    /// <summary>
    /// 签退照片（长度10位，图片文件3ID）
    /// </summary>
    [Required]
    public string photo3 { get; set; }

    /// <summary>
    /// 培训开始时间（格式：YYYYMMDDHHmmss）
    /// </summary>
    [Required]
    public string starttime { get; set; }

    /// <summary>
    /// 培训结束时间（格式：YYYYMMDDHHmmss）
    /// </summary>
    [Required]
    public string endtime { get; set; }

    /// <summary>
    /// 培训学时（单位：min）
    /// </summary>
    [Required]
    public string duration { get; set; }

    /// <summary>
    /// 课程编号
    /// </summary>
    [Required]
    public string subjcode { get; set; }

    /// <summary>
    /// 总数
    /// </summary>
    [Required]
    public int total { get; set; }

    /// <summary>
    /// 培训里程-公里
    /// </summary>
    [Required]
    public string mileage { get; set; }
}

/// <summary>
/// 上传教学日志输出
/// </summary>
public class ClassRecordOutput
{
    /// <summary>
    /// 附加信息
    /// </summary>
    public object data { get; set; }

    /// <summary>
    /// 日志记录ID
    /// </summary>
    public string id { get; set; }
}

/// <summary>
/// 学员登录输入参数
/// </summary>
[SuppressSniffer]
public class AnQingStudentLoginInput
{
    /// <summary>
    /// 教练手机号
    /// </summary>
    [Required]
    public string CoachPhone { get; set; }

    /// <summary>
    /// 学员手机号
    /// </summary>
    [Required]
    public string Phone { get; set; }

    /// <summary>
    /// 设备id
    /// </summary>
    [Required, Range(1, long.MaxValue)]
    public long DeviceId { get; set; }
}

/// <summary>
/// 模拟器获取登录码/url输入
/// </summary>
public class GetAnQingQrCodeInput
{
    /// <summary>
    /// 教练手机号
    /// </summary>
    public string CoachPhone { get; set; }

    /// <summary>
    /// 设备id（设备的唯一id）
    /// </summary>
    [Range(1, long.MaxValue)]
    public long DeviceId { get; set; }
}

/// <summary>
/// 上传教学日志输入（电子教学日志请求报文）
/// </summary>
public class ClassRecordSimpleInput
{
    ///// <summary>
    ///// 培训开始时间
    ///// </summary>
    //[Required]
    //public DateTime StartTime { get; set; }

    ///// <summary>
    ///// 培训结束时间
    ///// </summary>
    //[Required]
    //public DateTime EndTime { get; set; }

    ///// <summary>
    ///// 培训学时（单位：min）
    ///// </summary>
    ////[Required]
    //public int Duration { get; set; }

    ///// <summary>
    ///// 总数
    ///// </summary>
    ////[Required]
    //public int Total { get; set; }

    /// <summary>
    /// 培训里程-公里
    /// </summary>
    [Required]
    public string Mileage { get; set; }
}