using System.ComponentModel.DataAnnotations;

namespace Magic.Application.Plugins.Dxjd.Dto;

/// <summary>
/// 校验计时权限输入
/// </summary>
public class CheckServiceInput
{
    /// <summary>
    /// 学员ID
    /// </summary>
    public string Id { get; set; }

    /// <summary>
    /// 产品ID
    /// </summary>
    public string ProductId { get; set; } = "SP21083001";
}

/// <summary>
/// 校验计时权限输出
/// </summary>
public class CheckServiceOutput
{
    /// <summary>
    /// 校验结果 1：可培训，2：不可培训
    /// </summary>
    public int Result { get; set; }

    /// <summary>
    /// 不可培训原因
    /// </summary>
    public string Reason { get; set; }
}

/// <summary>
/// 获取计时规则输入
/// </summary>
public class QueryRuleDataInput
{
    /// <summary>
    /// 驾校ID（计时平台ID）
    /// </summary>
    public string Id { get; set; }
}

/// <summary>
/// 计时规则
/// </summary>
public class RuleData
{
    ///// <summary>
    ///// 分钟
    ///// </summary>
    //public List<int> type { get; set; }

    /// <summary>
    /// 分钟
    /// </summary>
    public int? v { get; set; }

    ///// <summary>
    ///// 分钟
    ///// </summary>
    //public int? v1 { get; set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool en { get; set; }
}

/// <summary>
/// 获取广东签到/退二维码输入
/// </summary>
public class GetGuangDongQrCodeInput
{
    /// <summary>
    /// 设备IMEI号
    /// </summary>
    public string Imei { get; set; }

    /// <summary>
    /// 类型（1:签到，2:签退）
    /// </summary>
    public int Type { get; set; }
}

/// <summary>
/// 获取广东签到/退二维码输出
/// </summary>
public class GetGuangDongQrCodeOutput
{
    /// <summary>
    /// 二维码
    /// </summary>
    public string QrCode { get; set; }
}

/// <summary>
/// 查询广东签到/退码结果输入
/// </summary>
public class ScanGuangDongResultInput
{
    /// <summary>
    /// 设备IMEI号
    /// </summary>
    public string Imei { get; set; }
}

/// <summary>
/// 签到/退码callback数据内容
/// </summary>
public class ScanGuangDongCallback
{
    /// <summary>
    /// UUID（培训二维码唯一标识）
    /// </summary>
    public string u { get; set; }

    /// <summary>
    /// 培训二维码生成时间（Unix秒级时间戳）
    /// </summary>
    public long t { get; set; }

    /// <summary>
    /// 设备IMEI号
    /// </summary>
    public string i { get; set; }

    /// <summary>
    /// 签到签退类型（1:签到，2:签退）
    /// </summary>
    public int f { get; set; }
}

/// <summary>
/// 查询广东签到/退码结果输出
/// </summary>
public class ScanGuangDongResultOutput
{
    /// <summary>
    /// 签到签退信息（SigninCode/SignoutCode）
    /// </summary>
    public string code { get; set; }

    /// <summary>
    /// 学时附加信息有效截止时间
    /// </summary>
    public string expirationtime { get; set; }

    /// <summary>
    /// 学员统一编号
    /// </summary>
    public string stunum { get; set; }

    /// <summary>
    /// 计时平台传入的回调参数
    /// </summary>
    public string callback { get; set; }
}

/// <summary>
/// 照片信息实体
/// </summary>
public class SignListPhoto
{
    /// <summary>
    /// 照片地址（URL地址）
    /// </summary>
    [Required]
    public string PhotoUrl { get; set; }

    /// <summary>
    /// 照片类型（1:签到，2:签退，3:过程）
    /// </summary>
    [Range(1, 3)]
    public int Type { get; set; }

    /// <summary>
    /// 拍照时间（Unix毫秒级时间戳）
    /// </summary>
    public long Ticks { get; set; }

    /// <summary>
    /// 人脸对比值（范围：0-100）
    /// </summary>
    public int? FaceScore { get; set; }

    /// <summary>
    /// 人脸比对结果（1:合格，2:失败/不合格，3:未检测）
    /// </summary>
    public int? MatchResult { get; set; }

    /// <summary>
    /// 活体状态（1:活体，2:非活体，3:未比对）
    /// </summary>
    public int? LiveBody { get; set; }
}

/// <summary>
/// 上传计时培训数据输入
/// </summary>
public class UploadTrainRecordInput
{
    /// <summary>
    /// 学员ID（计时平台ID）
    /// </summary>
    [Required]
    public string StudentId { get; set; }

    /// <summary>
    /// 教练ID（计时平台ID）
    /// </summary>
    public string CoachId { get; set; }

    /// <summary>
    /// 科目（2:科二，3:科三）
    /// </summary>
    [Range(2, 3)]
    public int Subject { get; set; }

    /// <summary>
    /// 日志类型（1:普通日志）
    /// </summary>
    public int Category { get; set; } = 1;

    /// <summary>
    /// 开始培训时间（Unix timestamp毫秒）
    /// </summary>
    public long StartTicks { get; set; }

    /// <summary>
    /// 结束培训时间（Unix timestamp毫秒）
    /// </summary>
    public long EndTicks { get; set; }

    /// <summary>
    /// 照片信息列表
    /// </summary>
    [Required]
    public List<SignListPhoto> SignList { get; set; }

    /// <summary>
    /// 设备IMEI号
    /// </summary>
    [Required]
    public string Imei { get; set; }

    /// <summary>
    /// 经度（模拟器位置，使用网络定位，6位小数）
    /// </summary>
    public double Longitude { get; set; }

    /// <summary>
    /// 纬度（模拟器位置，使用网络定位，6位小数）
    /// </summary>
    public double Latitude { get; set; }

    /// <summary>
    /// 签到码（广东地区使用）
    /// </summary>
    public string SigninCode { get; set; }

    /// <summary>
    /// 签退码（广东地区使用）
    /// </summary>
    public string SignoutCode { get; set; }

    /// <summary>
    /// 培训分钟学时数据文件地址
    /// </summary>
    public string TrainDetailUrl { get; set; }

    /// <summary>
    /// 培训里程（模拟里程，单位：m）
    /// </summary>
    public int TrainMileage { get; set; }
}

/// <summary>
/// 上传计时培训数据输入
/// </summary>
public class UploadTrainRecordBuChuanInput : UploadTrainRecordInput
{
    [Range(1, long.MaxValue)]
    public long DeviceId { get; set; }
    [Range(1, long.MaxValue)]
    public long UserId { get; set; }
    [Range(1, long.MaxValue)]
    public long TenantId { get; set; }
    [Range(1, long.MaxValue)]
    public long OrgId { get; set; }
    public int Iat { get; set; }
}

/// <summary>
/// 上传计时培训数据输出
/// </summary>
public class UploadTrainRecordOutput
{
    /// <summary>
    /// 是否成功
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// 错误信息
    /// </summary>
    public string Message { get; set; }
}

/// <summary>
/// 学员档案信息拉取（国交平台）输入
/// </summary>
public class PullGuoJiaoStudentDocumentInput
{
    /// <summary>
    /// 学员姓名
    /// </summary>
    [Required]
    public string Name { get; set; }

    /// <summary>
    /// 证件号码
    /// </summary>
    [Required]
    public string IdCard { get; set; }

    /// <summary>
    /// 培训车型
    /// </summary>
    [Required]
    public string TrainType { get; set; }

    /// <summary>
    /// 行政区划编码（6位行政区划，学员所属驾校所在区划）
    /// </summary>
    [Required]
    public string AreaCode { get; set; }
}

/// <summary>
/// 学员档案信息拉取（国交平台）输出
/// </summary>
public class PullGuoJiaoStudentDocumentOutput
{
    /// <summary>
    /// 姓名
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// 身份证
    /// </summary>
    public string IdCard { get; set; }

    /// <summary>
    /// 手机号
    /// </summary>
    public string Mobile { get; set; }

    /// <summary>
    /// 计时平台学员Id
    /// </summary>
    public string PlatId { get; set; }

    /// <summary>
    /// 计时平台学员所属驾校Id
    /// </summary>
    public string PlatSchoolId { get; set; }

    /// <summary>
    /// 计时平台学员所属驾校名称
    /// </summary>
    public string PlatSchoolName { get; set; }

    /// <summary>
    /// 头像（学员档案照片）
    /// </summary>
    public string Image { get; set; }

    /// <summary>
    /// 培训车型（C1/C2/C3/A1/A2/A3/B1/B2等）
    /// </summary>
    public string TopicType { get; set; }
}

/// <summary>
/// 教学日志分页列表查询输入（模拟类型）
/// </summary>
public class TeachingLogQueryListInput
{
    /// <summary>
    /// 驾校ID集合（必选，至少需传一个驾校）
    /// </summary>
    [Required]
    public List<string> OwnSchoolIds { get; set; }

    /// <summary>
    /// 培训开始时间（毫秒时间戳，可选，如无传值则默认查询最近三个月，如有传值则需判断与EndTime间隔不超过三个月）
    /// </summary>
    public long? StartTime { get; set; }

    /// <summary>
    /// 培训结束时间（毫秒时间戳，可选，如无传值则默认查询最近三个月，如有传值则需判断与StartTime间隔不超过三个月）
    /// </summary>
    public long? EndTime { get; set; }

    /// <summary>
    /// 学员ID（非必须）
    /// </summary>
    public string StudentId { get; set; }

    ///// <summary>
    ///// 学员姓名（非必须）
    ///// </summary>
    //public string StudentName { get; set; }

    ///// <summary>
    ///// 学员证件号（非必须）
    ///// </summary>
    //public string StudentidCard { get; set; }

    ///// <summary>
    ///// 学员手机号（非必须）
    ///// </summary>
    //public string StudentMobile { get; set; }

    /// <summary>
    /// 培训科目（2:科二,3:科三，不传则查全部）
    /// </summary>
    public int Subject { get; set; }

    ///// <summary>
    ///// 备案状态（1:备案中,2:备案成功,3:备案失败,4:未备案，不传则查全部）
    ///// </summary>
    //public int? RecordStatus { get; set; }

    ///// <summary>
    ///// 省审核状态（1:审核通过,2:审核部分通过,3:审核不通过,4:审核中,5:未审核，不传则查全部）
    ///// </summary>
    //public int? ProvinceAuditStatus { get; set; }

    ///// <summary>
    ///// 模拟器编号（非必须）
    ///// </summary>
    //public string SimNum { get; set; }

    /// <summary>
    /// 页码（必选，从1开始）
    /// </summary>
    [Required]
    [Range(1, int.MaxValue)]
    public int PageIndex { get; set; } = 1;

    /// <summary>
    /// 每页数量（必选，最多30条）
    /// </summary>
    [Required]
    [Range(1, 30)]
    public int PageSize { get; set; } = 30;
}

/// <summary>
/// 教学日志分页列表查询输出
/// </summary>
public class TeachingLogQueryListOutput
{
    /// <summary>
    /// 总记录数
    /// </summary>
    public int rows { get; set; }

    /// <summary>
    /// 总页数
    /// </summary>
    public int pages { get; set; }

    /// <summary>
    /// 当前页码
    /// </summary>
    public int index { get; set; }

    /// <summary>
    /// 教学日志列表
    /// </summary>
    public List<TeachingLogItem> list { get; set; }
}

/// <summary>
/// 教学日志明细
/// </summary>
public class TeachingLogItem
{
    /// <summary>日志唯一ID</summary>
    public string Id { get; set; }

    /// <summary>学员ID</summary>
    public string StudentId { get; set; }

    /// <summary>学员编号（带前缀）</summary>
    public string StudentNum { get; set; }

    /// <summary>学员姓名</summary>
    public string StudentName { get; set; }

    /// <summary>学员身份证号</summary>
    public string StudentIdCard { get; set; }

    /// <summary>所属驾校ID</summary>
    public string OwnSchool { get; set; }

    /// <summary>驾校名称</summary>
    public string OwnSchoolName { get; set; }

    /// <summary>培训记录编号</summary>
    public string RecordNum { get; set; }

    /// <summary>科目代码（3212000000 科目二，3213000000 科目三）</summary>
    public string SubjectCode { get; set; }

    /// <summary>课程类型（3 为模拟器教学）</summary>
    public int CourseType { get; set; }

    /// <summary>培训车型（C1、C2等）</summary>
    public string TrainType { get; set; }

    /// <summary>培训部分（2 表示科目二，3 表示科目三）</summary>
    public int Part { get; set; }

    /// <summary>培训开始时间戳（毫秒）</summary>
    public long StartTime { get; set; }

    /// <summary>培训结束时间戳（毫秒）</summary>
    public long EndTime { get; set; }

    /// <summary>培训时长（分钟）</summary>
    public int Duration { get; set; }

    /// <summary>行驶里程（米）</summary>
    public int Mileage { get; set; }

    /// <summary>培训班次ID</summary>
    public string ClassId { get; set; }

    /// <summary>记录类型（1 为正常培训记录）</summary>
    public int RecordType { get; set; }

    /// <summary>有效学时（分钟）</summary>
    public int ValidPeriod { get; set; }

    /// <summary>有效学时状态（1 有效）</summary>
    public int ValidStatus { get; set; }

    /// <summary>有效里程（米）</summary>
    public int ValidMileage { get; set; }

    /// <summary>评分</summary>
    public int Score { get; set; }

    /// <summary>驾校审核学时（分钟）</summary>
    public int SchoolPeriod { get; set; }

    /// <summary>驾校审核状态（0 未审核）</summary>
    public int SchoolAuditStatus { get; set; }

    /// <summary>市级审核学时</summary>
    public int CityPeriod { get; set; }

    /// <summary>市级审核状态</summary>
    public int CityAuditStatus { get; set; }

    /// <summary>省级审核学时</summary>
    public int ProvincePeriod { get; set; }

    /// <summary>省级审核状态</summary>
    public int ProvinceAuditStatus { get; set; }

    /// <summary>省级审核阶段</summary>
    public int ProvinceAuditStage { get; set; }

    /// <summary>监管审核原因</summary>
    public string ProvinceAuditReason { get; set; }

    /// <summary>记录状态（1 正常，3 审核不通过）</summary>
    public int RecordStatus { get; set; }

    /// <summary>记录生成时间戳（毫秒）</summary>
    public long RecordTime { get; set; }

    /// <summary>备案失败原因</summary>
    public string RecordReason { get; set; }

    /// <summary>记录创建时间戳（毫秒）</summary>
    public long CreateTime { get; set; }

    /// <summary>品牌/制造商ID</summary>
    public string Brands { get; set; }

    /// <summary>操作员ID</summary>
    public string Operator { get; set; }

    /// <summary>模拟器编号</summary>
    public string SimNum { get; set; }

    /// <summary>培训过程抓拍照片列表</summary>
    public List<TeachingLogPhoto> Photos { get; set; }
}

/// <summary>
/// 教学日志培训过程照片
/// </summary>
public class TeachingLogPhoto
{
    /// <summary>照片ID（格式 记录ID-序号）</summary>
    public string pid { get; set; }

    /// <summary>摄像头通道号</summary>
    public int cch { get; set; }

    /// <summary>方向</summary>
    public int dir { get; set; }

    /// <summary>未知</summary>
    public int m { get; set; }

    /// <summary>识别度/置信度（99 表示高）</summary>
    public int reco { get; set; }

    /// <summary>未知</summary>
    public int mr { get; set; }

    /// <summary>未知</summary>
    public int dim { get; set; }

    /// <summary>报警标志</summary>
    public string alarm { get; set; }

    /// <summary>状态</summary>
    public string state { get; set; }

    /// <summary>照片类型/位置（17/18/19 训练前/中/后）</summary>
    public int t { get; set; }

    /// <summary>抓拍时间戳字符串（秒级）</summary>
    public string ic { get; set; }

    /// <summary>图片URL</summary>
    public string iu { get; set; }

    /// <summary>文件大小</summary>
    public int size { get; set; }

    /// <summary>抓拍真实时间戳（毫秒）</summary>
    public double gt { get; set; }

    /// <summary>经度</summary>
    public float lng { get; set; }

    /// <summary>纬度</summary>
    public float lat { get; set; }

    /// <summary>速度</summary>
    public int spd { get; set; }

    /// <summary>标签</summary>
    public int lb { get; set; }

    /// <summary>未知</summary>
    public int dl { get; set; }

    /// <summary>创建时间戳（毫秒）</summary>
    public long ct { get; set; }

    /// <summary>未知</summary>
    public int gid { get; set; }

    /// <summary>类型（0 或 1）</summary>
    public int ty { get; set; }
}