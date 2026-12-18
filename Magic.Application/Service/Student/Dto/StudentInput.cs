using Magic.Application.Plugins.Dxjd.Dto;
using MiniExcelLibs.Attributes;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;

namespace Magic.Application.Service.Student.Dto
{
    public class StudentInput
    {
        /// <summary>
        /// Id
        /// </summary>
        public virtual long Id { get; set; }
        /// <summary>
        /// 姓名
        /// </summary>
        public virtual string Name { get; set; }
        /// <summary>
        /// 性别
        /// </summary>
        public virtual string Sex { get; set; }
        /// <summary>
        /// 出生日期
        /// </summary>
        public virtual DateTime? Birthday { get; set; }
        /// <summary>
        /// 身份证
        /// </summary>
        public virtual string CardId { get; set; }
        /// <summary>
        /// 手机号码
        /// </summary>
        public virtual string Phone { get; set; }
        /// <summary>
        /// 学员住址
        /// </summary>
        public virtual string Address { get; set; }
        /// <summary>
        /// 学员类型
        /// </summary>
        public virtual StudentType? StudentType { get; set; }
        /// <summary>
        /// 推介人
        /// </summary>
        public virtual string Inviter { get; set; }
        /// <summary>
        /// 推介电话
        /// </summary>
        public virtual string InviterTel { get; set; }
        /// <summary>
        /// 考试类型
        /// </summary>
        public virtual string ExamType { get; set; }
        /// <summary>
        /// 学费类型
        /// </summary>
        public virtual int? TuitionType { get; set; }
        /// <summary>
        /// 学费金额
        /// </summary>
        public virtual decimal TuitionAmount { get; set; }
        /// <summary>
        /// 学费状态
        /// </summary>
        public virtual int? TuitionState { get; set; }
        /// <summary>
        /// 头像
        /// </summary>
        public virtual string Avatar { get; set; }
        /// <summary>
        /// 分店组织id
        /// </summary>
        public virtual long? OrgId { get; set; }
        /// <summary>
        /// 教练ID
        /// </summary>
        public virtual long? CoachId { get; set; }
        public virtual DateTime? SignDateStart { get; set; }
        public virtual DateTime? SignDateEnd { get; set; }
        public DateTime? SignDate { get; set; }
        /// <summary>
        /// 是否接送
        /// </summary>
        public BoolEnum IsTransfer { get; set; }
        /// <summary>
        /// 报考类别(初驾、增驾)
        /// </summary>
        public string SignType { get; set; }
        /// <summary>
        /// 原驾照类型
        /// </summary>
        public string OriginDriveType { get; set; }
        /// <summary>
        /// 是否已面签
        /// </summary>
        public BoolEnum? IsFaceSign { get; set; }
        /// <summary>
        /// 面签时间
        /// </summary>
        public DateTime? FaceSignDate { get; set; }
        /// <summary>
        /// 面签员
        /// </summary>
        public string FaceSigner { get; set; }
        /// <summary>
        /// 招生来源
        /// </summary>
        public StudentSourceTypeEnum? SourceType { get; set; }
        /// <summary>
        /// 是否开卡
        /// </summary>
        public BoolEnum? IsIssueCard { get; set; }
        /// <summary>
        /// 学员编号
        /// </summary>           
        public string StudentNum { get; set; }
        /// <summary>
        /// 班别Id
        /// </summary>
        public long? ClassId { get; set; }
        /// <summary>
        /// 学员状态
        /// </summary>
        public StudentState? State { get; set; }
        /// <summary>
        /// 查询表头
        /// </summary>
        public StudentHeadInfo HeadInfo { get; set; }
    }
    public class QueryStudentListInput : PageInputBase
    {
        ///// <summary>
        ///// 性别
        ///// </summary>
        //public virtual string Sex { get; set; }
        /// <summary>
        /// 身份证
        /// </summary>
        public string CardId { get; set; }
    }

    public class StudentBase : StudentInput
    {
        /// <summary>
        /// 缴费状态
        /// </summary>           
        public int PaymentStatus { get; set; }

        /// <summary>
        /// 收支Id
        /// </summary>           
        public long IncomeExpenditureId { get; set; }

        public List<FinancialDetailsInput> FinancialDetails { get; set; }

        /// <summary>
        /// 上车街镇
        /// </summary>           
        public string StreetTown { get; set; } = "";

        /// <summary>
        /// 上车街镇Id
        /// </summary>           
        public long? StreetTownId { get; set; }

        /// <summary>
        /// 上车站点
        /// </summary>           
        public string Site { get; set; } = "";

        /// <summary>
        /// 上车站点Id
        /// </summary>           
        public long? SiteId { get; set; }

        /// <summary>
        /// 上车地点
        /// </summary>           
        public string PickupLocation { get; set; } = "";
    }

    public class AddStudentInput : StudentBase
    {
        /// <summary>
        /// 值
        /// </summary>
        [Required(ErrorMessage = "姓名不能为空")]
        public override string Name { get; set; }

        ///// <summary>
        ///// 门id
        ///// </summary>
        //public List<long> DeviceId { get; set; }
    }

    public class DeleteStudentInput
    {
        /// <summary>
        /// Id
        /// </summary>
        [Required(ErrorMessage = "Id不能为空")]
        public long Id { get; set; }
    }

    public class UpdateStudentInput : AddStudentInput
    {
        /// <summary>
        /// Id
        /// </summary>
        [Required(ErrorMessage = "Id不能为空")]
        public override long Id { get; set; }
    }

    public class QueryStudentInput : DeleteStudentInput
    {

    }

    public class QueryStudentOutput : Entity.Student.Student
    {
        /// <summary>
        /// 门id
        /// </summary>
        public List<long> DeviceId { get; set; }

        /// <summary>
        /// 上车街镇Id
        /// </summary>           
        public long? StreetTownId { get; set; }

        /// <summary>
        /// 上车站点Id
        /// </summary>           
        public long? SiteId { get; set; }

        /// <summary>
        /// 上车地点
        /// </summary>           
        public string PickupLocation { get; set; }
    }
    /// <summary>
    /// 学员登录输入参数
    /// </summary>
    [SuppressSniffer]
    public class StudentLoginInput
    {
        ///// <summary>
        ///// 学员唯一id（非必须）
        ///// </summary>
        //public string Id { get; set; }

        ///// <summary>
        ///// 姓名（非必须）
        ///// </summary>
        //public string Name { get; set; }

        ///// <summary>
        ///// 身份证（非必须）
        ///// </summary>
        //public string IdCard { get; set; }

        /// <summary>
        /// 手机号（必须，AES加密）
        /// </summary>
        [Required]
        public string Mobile { get; set; }

        ///// <summary>
        ///// 计时平台学员id（非必须）
        ///// </summary>
        //public string PlatId { get; set; }

        ///// <summary>
        ///// 计时平台学员所属驾校id（非必须）
        ///// </summary>
        //public string PlatSchoolId { get; set; }

        ///// <summary>
        ///// 计时平台学员所属驾校名称（非必须）
        ///// </summary>
        //public string PlatSchoolName { get; set; }

        ///// <summary>
        ///// 头像（非必须，存在档案时为学员档案照片，否则为自定义上传照片）
        ///// </summary>
        //public string Image { get; set; }

        ///// <summary>
        ///// 培训车型（非必须，如C1/C2/C3/A1/A2/A3/B1/B2等）
        ///// </summary>
        //public string TopicType { get; set; }

        ///// <summary>
        ///// 租户id（学员扫码登录需传）
        ///// </summary>
        //public long? TenantId { get; set; }

        ///// <summary>
        ///// 门店id（学员扫码登录需传）
        ///// </summary>
        //public long? OrgId { get; set; }

        /// <summary>
        /// 设备id（设备重连需传）
        /// </summary>
        public long? DeviceId { get; set; }
    }

    /// <summary>
    /// 学员通过计时平台登录
    /// </summary>
    [SuppressSniffer]
    public class StudentJiShiLoginInput : PullGuoJiaoStudentDocumentInput
    {
        /// <summary>
        /// 租户id
        /// </summary>
        [Range(1, long.MaxValue)]
        public long TenantId { get; set; }

        /// <summary>
        /// 门店id
        /// </summary>
        [Range(1, long.MaxValue)]
        public long OrgId { get; set; }

        /// <summary>
        /// 设备id（设备的唯一id）
        /// </summary>
        [Range(1, long.MaxValue)]
        public long DeviceId { get; set; }
    }

    /// <summary>
    /// 三无驾校学员登录
    /// </summary>
    [SuppressSniffer]
    public class StudentFreeLoginInput
    {
        /// <summary>
        /// 学员姓名
        /// </summary>
        [Required]
        public string Name { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        [Required]
        public string Phone { get; set; }

        /// <summary>
        /// 租户id
        /// </summary>
        [Range(1, long.MaxValue)]
        public long TenantId { get; set; }

        /// <summary>
        /// 门店id
        /// </summary>
        [Range(1, long.MaxValue)]
        public long OrgId { get; set; }

        /// <summary>
        /// 设备id（设备的唯一id）
        /// </summary>
        [Range(1, long.MaxValue)]
        public long DeviceId { get; set; }
    }

    /// <summary>
    /// 学员通过国交平台添加
    /// </summary>
    [SuppressSniffer]
    public class StudentAddByGuoJiaoInput : PullGuoJiaoStudentDocumentInput
    {
        /// <summary>
        /// 门店id
        /// </summary>
        [Range(1, long.MaxValue)]
        public long OrgId { get; set; }
    }

    [SuppressSniffer]
    public class City
    {
        public string did { get; set; }
        public string dv { get; set; }
    }

    [SuppressSniffer]
    public class RootObject
    {
        public List<City> prov { get; set; }
        public List<City> city { get; set; }
    }

    /// <summary>
    /// 学员在大象驾到APP已登录通知
    /// </summary>
    [SuppressSniffer]
    public class StudentAppLoggedInInput
    {
        ///// <summary>
        ///// 学员唯一id（必须）
        ///// </summary>
        //public string Id { get; set; }

        /// <summary>
        /// 姓名（必须）
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 身份证（非必须）
        /// </summary>
        public string IdCard { get; set; }

        /// <summary>
        /// 手机号（必须，AES加密）
        /// </summary>
        [Required]
        public string Mobile { get; set; }

        /// <summary>
        /// 计时平台学员id（非必须）
        /// </summary>
        public string PlatId { get; set; }

        /// <summary>
        /// 计时平台学员所属驾校id（非必须）
        /// </summary>
        public string PlatSchoolId { get; set; }

        /// <summary>
        /// 计时平台学员所属驾校名称（非必须）
        /// </summary>
        public string PlatSchoolName { get; set; }

        /// <summary>
        /// 头像（非必须，存在档案时为学员档案照片，否则为自定义上传照片）
        /// </summary>
        public string Image { get; set; }

        /// <summary>
        /// 培训车型（非必须，如C1/C2/C3/A1/A2/A3/B1/B2等）
        /// </summary>
        public string TopicType { get; set; }

        /// <summary>
        /// 租户id（必须）
        /// </summary>
        [Required, Range(1, long.MaxValue)]
        public long TenantId { get; set; }

        /// <summary>
        /// 门店id（必须）
        /// </summary>
        [Required, Range(1, long.MaxValue)]
        public long OrgId { get; set; }

        /// <summary>
        /// 设备ID（必须）
        /// </summary>
        [Required, Range(1, long.MaxValue)]
        public long DeviceId { get; set; }
    }

    /// <summary>
    /// 学员信息，包含限时免费训练至
    /// </summary>
    [SuppressSniffer]
    public class StudentOutput
    {
        /// <summary>
        /// 限时免费训练至
        /// </summary>
        public DateTime? TrainTempFree { get; set; }

        /// <summary>
        /// token
        /// </summary>
        public Entity.Student.Student Student { get; set; }
    }
    ///// <summary>
    ///// 延长Session
    ///// </summary>
    //public class StudentSessionSliding
    //{
    //    public string Phone { get; set; }
    //    //[Required(ErrorMessage = "SessionId不能为空")]
    //    //public string SessionId { get; set; }
    //    //public int DeviceCode { get; set; }
    //    public int DeviceType { get; set; }
    //}
    //public class LoginStudentInput
    //{
    //    /// <summary>
    //    /// 手机号
    //    /// </summary>
    //    [Required(ErrorMessage = "手机号不能为空")]
    //    public string Phone { get; set; }
    //    /// <summary>
    //    /// 设备编号
    //    /// </summary>
    //    [Required(ErrorMessage = "设备编号不能为空")]
    //    public string DeviceCode { get; set; }
    //    /// <summary>
    //    /// 是否扫码登录
    //    /// </summary>
    //    public bool IsQRLogin { get; set; }
    //    /// <summary>
    //    /// 设备类型，0模拟机，1实车平板
    //    /// </summary>
    //    public int DeviceType { get; set; }
    //}
    ///// <summary>
    ///// 延长Session
    ///// </summary>
    //public class StudentSessionSliding
    //{
    //    public string Phone { get; set; }
    //    [Required(ErrorMessage = "SessionId不能为空")]
    //    public string SessionId { get; set; }
    //    public int DeviceCode { get; set; }
    //}
    ///// <summary>
    ///// 模拟机生成登录二维码Id
    ///// </summary>
    //public class CreateQRIdInput
    //{
    //    /// <summary>
    //    /// 设备编号
    //    /// </summary>
    //    public string DeviceCode { get; set; }
    //    /// <summary>
    //    /// 设备类型，0模拟机，1实车平板
    //    /// </summary>
    //    public int DeviceType { get; set; }
    //}
    //public class LoginStudentOutput
    //{
    //    public string SessionId { get; set; }
    //    public StudentLogninResult StudentInfo { get; set; }
    //}
    //public class CheckLoginOutput : LoginStudentOutput
    //{
    //    /// <summary>
    //    /// 是否已登录
    //    /// </summary>
    //    public bool IsLogin { get; set; }
    //}
    public class UploadStudentAvatarInput
    {
        /// <summary>
        /// 学员Id
        /// </summary>
        [Required(ErrorMessage = "学员Id不能为空")]
        public long Id { get; set; }

        /// <summary>
        /// 头像文件路径标识
        /// </summary>
        [Required(ErrorMessage = "头像文件路径标识不能为空")]
        public long Avatar { get; set; }
    }

    public class OpenDeviceTrainInput
    {
        /// <summary>
        /// 学员Id
        /// </summary>
        [Required(ErrorMessage = "学员Id不能为空")]
        public long Id { get; set; }
    }

    /// <summary>
    /// 导出模板
    /// </summary>
    public class StudentExportOutPut : Entity.Student.Student
    {
        /// <summary>
        /// 班别
        /// </summary>
        [ExcelColumnName("班别")]
        [ExcelColumnIndex(11)]
        public string ClassName { get; set; }

        /// <summary>
        /// 所属门店
        /// </summary>
        [ExcelColumnName("所属门店")]
        [ExcelColumnIndex(15)]
        public string OrgName { get; set; }

        /// <summary>
        /// 学员类型
        /// </summary>           
        [ExcelColumnName("学员类型")]
        [ExcelColumnIndex(8)]
        public new StudentType? StudentType { get; set; }

        /// <summary>
        /// 招生来源
        /// </summary>
        [ExcelColumnName("招生来源")]
        [ExcelColumnIndex(22)]
        public new StudentSourceTypeEnum? SourceType { get; set; }

        /// <summary>
        /// 是否开卡
        /// </summary>
        [ExcelColumnName("是否开卡")]
        [ExcelColumnIndex(23)]
        public new BoolEnum? IsIssueCard { get; set; }

        /// <summary>
        /// 学员状态
        /// </summary>
        [ExcelColumnName("状态")]
        [ExcelColumnIndex(24)]
        public new StudentState? State { get; set; }

        /// <summary>
        /// 是否已面签
        /// </summary>
        [ExcelColumnName("是否已面签")]
        [ExcelColumnIndex(19)]
        public new BoolEnum? IsFaceSign { get; set; }

        /// <summary>
        /// 是否接送
        /// </summary>
        [ExcelColumnName("是否接送")]
        [ExcelColumnIndex(16)]
        public new TransferEnum IsTransfer { get; set; }

    }

    public class ImportStudentInput : Entity.Student.Student
    {
        /// <summary>
        /// 班别
        /// </summary>
        [ExcelColumnName("班别")]
        public string ClassName { get; set; }

        /// <summary>
        /// 所属门店
        /// </summary>
        [ExcelColumnName("所属门店")]
        public string OrgName { get; set; }

        /// <summary>
        /// 学员类型
        /// </summary>           
        [ExcelColumnName("学员类型")]
        public string StudentTypeText { get; set; }

        /// <summary>
        /// 招生来源
        /// </summary>
        [ExcelColumnName("招生来源")]
        public string SourceTypeText { get; set; }

        /// <summary>
        /// 是否开卡
        /// </summary>
        [ExcelColumnName("是否开卡")]
        public string IsIssueCardText { get; set; }

        /// <summary>
        /// 学员状态
        /// </summary>
        [ExcelColumnName("状态")]
        public string StateText { get; set; }

        /// <summary>
        /// 是否已面签
        /// </summary>
        [ExcelColumnName("是否已面签")]
        public string IsFaceSignText { get; set; }

        /// <summary>
        /// 是否接送
        /// </summary>
        [ExcelColumnName("是否接送")]
        public string IsTransferText { get; set; }
    }
    ///// <summary>
    ///// 更新学员训练场景入参
    ///// </summary>
    //public class StudentSceneInput
    //{
    //    /// <summary>
    //    /// 场景名称
    //    /// </summary>
    //    public string SceneName { get; set; }
    //    /// <summary>
    //    /// 项目所属大类
    //    /// </summary>
    //    public string ProjectCategory { get; set; }
    //    /// <summary>
    //    /// 项目名称
    //    /// </summary>
    //    public string ProjectName { get; set; }
    //    /// <summary>
    //    /// 学员Id
    //    /// </summary>
    //    public long StudentId { get; set; }
    //    /// <summary>
    //    /// 设备名称
    //    /// </summary>
    //    public int DeviceType { get; set; }
    //}
    //public class StudentLogninResult
    //{
    //    /// <summary>
    //    /// ID
    //    /// </summary>
    //    public long Id { get; set; }
    //    /// <summary>
    //    /// 姓名
    //    /// </summary>
    //    public string Name { get; set; }
    //    /// <summary>
    //    /// 考试类型
    //    /// </summary>
    //    public string ExamType { get; set; }
    //    /// <summary>
    //    /// 手机号码
    //    /// </summary>
    //    public string Phone { get; set; }
    //    public bool IsRegistFace { get; set; }
    //    public string CardId { get; set; }
    //    public string Sex { get; set; }
    //    public bool jcxlNeedPass { get; set; }
    //    public bool km2NeedPass { get; set; }
    //    public bool km3NeedPass { get; set; }
    //    public TimeSpan jcxlXcTime { get; set; }

    //    /// <summary>
    //    /// 小车科目二使用时间
    //    /// </summary>           
    //    public TimeSpan km2XcTime { get; set; }

    //    /// <summary>
    //    /// 小车科目三使用时间
    //    /// </summary>           
    //    public TimeSpan km3XcTime { get; set; }

    //    /// <summary>
    //    /// 日志编号
    //    /// </summary>           
    //    public int Recnum { get; set; }
    //}
}
