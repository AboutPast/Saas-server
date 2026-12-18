using Magic.Core.Attributes;
using MiniExcelLibs.Attributes;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using static Magic.Core.Extensions;

namespace Magic.Application.Entity.Student
{
    /// <summary>
    /// 学员信息表
    /// </summary>
    [SugarTable("student")]
    [Description("学员档案")]
    public class Student : DEntityDataTenant<long>
    {
        /// <summary>
        /// 学员编号
        /// </summary>           
        [ExcelColumnName("学员编号")]
        [SugarColumn(Length = 128, IsNullable = true)]
        public string StudentNum { get; set; }

        /// <summary>
        /// 姓名
        /// </summary>           
        [ExcelColumnName("姓名")]
        [SugarColumn(Length = 50, IsNullable = true)]
        public string Name { get; set; }

        /// <summary>
        /// 性别
        /// </summary>           
        [ExcelColumnName("性别")]
        [SugarColumn(Length = 10, IsNullable = true)]
        public string Sex { get; set; }

        /// <summary>
        /// 出生日期
        /// </summary>           
        [JsonConverter(typeof(DateOnlyConverter))]
        [ExcelColumnName("出生日期")]
        [SugarColumn(IsNullable = true)]
        public DateTime? Birthday { get; set; }

        /// <summary>
        /// 身份证号
        /// </summary>           
        [ExcelColumnName("身份证号")]
        [SugarColumn(Length = 50, IsNullable = true)]
        public string CardId { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>           
        [PhoneNumber(ErrorMessage = ("请输入正确的手机号码"))]
        [ExcelColumnName("联系电话")]
        [SugarColumn(Length = 20, IsNullable = true)]
        public string Phone { get; set; }

        /// <summary>
        /// 学员住址
        /// </summary>           
        [ExcelColumnName("学员住址")]
        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Address { get; set; }

        /// <summary>
        /// 学员类型
        /// </summary>           
        [SugarColumn(IsNullable = true)]
        public virtual StudentType? StudentType { get; set; }

        /// <summary>
        /// 推介人
        /// </summary>           
        [ExcelColumnName("推介人")]
        [SugarColumn(Length = 50, IsNullable = true)]
        public string Inviter { get; set; }

        /// <summary>
        /// 推介电话
        /// </summary>           
        [ExcelColumnName("推介电话")]
        [SugarColumn(Length = 20, IsNullable = true)]
        public string InviterTel { get; set; }

        /// <summary>
        /// 考试类型（C1\C2）
        /// </summary>           
        [ExcelColumnName("考试类型")]
        [Required]
        [SugarColumn(Length = 5, IsNullable = true)]
        public string ExamType { get; set; }

        /// <summary>
        /// 班别Id
        /// </summary>
        [ExcelIgnore]
        [SugarColumn(IsNullable = true)]
        public long? ClassId { get; set; }

        /// <summary>
        /// 学费类型
        /// </summary>           
        [ExcelIgnore]
        [SugarColumn(IsNullable = true)]
        public int? TuitionType { get; set; }

        /// <summary>
        /// 学费金额
        /// </summary>           
        [ExcelColumnName("学费金额")]
        [SugarColumn(ColumnDataType = "decimal(10,2)", IsNullable = true)]
        public decimal? TuitionAmount { get; set; }

        /// <summary>
        /// 学费状态
        /// </summary>           
        [ExcelIgnore]
        [SugarColumn(IsNullable = true)]
        public int? TuitionState { get; set; }

        /// <summary>
        /// 电子邮箱
        /// </summary>           
        [ExcelColumnName("电子邮箱")]
        [SugarColumn(Length = 100, IsNullable = true)]
        public string Email { get; set; }

        /// <summary>
        /// 所属驾校组织id
        /// </summary>           
        [ExcelIgnore]
        [SugarColumn(IsNullable = true)]
        public long? OrgId { get; set; }


        /// <summary>
        /// 教练员工ID
        /// </summary>           
        [ExcelIgnore]
        [SugarColumn(IsNullable = true)]
        public long? CoachId { get; set; }

        /// <summary>
        /// 头像
        /// </summary>           
        [ExcelIgnore]
        [SugarColumn(Length = 200, IsNullable = true)]
        public string Avatar { get; set; }

        /// <summary>
        /// 学员学习的车型  大车   小车
        /// </summary>           
        [ExcelIgnore]
        [SugarColumn(IsNullable = true)]
        public int? CarType { get; set; }

        /// <summary>
        /// 小车基础训练使用时间
        /// </summary>           
        [ExcelIgnore]
        public TimeSpan jcxlXcTime { get; set; }

        /// <summary>
        /// 小车科目二使用时间
        /// </summary>           
        [ExcelIgnore]
        public TimeSpan km2XcTime { get; set; }

        /// <summary>
        /// 小车科目三使用时间
        /// </summary>           
        [ExcelIgnore]
        public TimeSpan km3XcTime { get; set; }
        /// <summary>
        /// 基础训练次数
        /// </summary>           
        [ExcelIgnore]
        [SugarColumn(IsNullable = true)]
        public int? jcxlPracticeCount { get; set; }

        /// <summary>
        /// 科目二训练次数
        /// </summary>           
        [ExcelIgnore]
        [SugarColumn(IsNullable = true)]
        public int? km2PracticeCount { get; set; }

        /// <summary>
        /// 科目三训练次数
        /// </summary>           
        [ExcelIgnore]
        [SugarColumn(IsNullable = true)]
        public int? km3PracticeCount { get; set; }
        /// <summary>
        /// 基础训练是否需要通关  1需要  0不需要
        /// </summary>
        [ExcelIgnore]
        public bool jcxlNeedPass { get; set; } = true;
        /// <summary>
        /// 科二是否需要通关  1需要  0不需要
        /// </summary>           
        [ExcelIgnore]
        public bool km2NeedPass { get; set; } = true;

        /// <summary>
        /// 科三是否需要通关  1需要  0不需要
        /// </summary>           
        [ExcelIgnore]
        public bool km3NeedPass { get; set; } = true;

        /// <summary>
        /// 备注
        /// </summary>           
        [ExcelIgnore]
        [SugarColumn(Length = 100, IsNullable = true)]
        public string remark { get; set; }
        /// <summary>
        /// 人脸信息
        /// </summary>
        [ExcelIgnore]
        [SugarColumn(Length = 100, IsNullable = true)]
        public string Face { get; set; }
        /// <summary>
        /// 科目一考试状态
        /// </summary>
        [ExcelIgnore]
        public bool ExamOneState { get; set; }
        /// <summary>
        /// 科目二考试状态
        /// </summary>
        [ExcelIgnore]
        public bool ExamTwoState { get; set; }
        /// <summary>
        /// 科目三考试状态
        /// </summary>
        [ExcelIgnore]
        public bool ExamThreeState { get; set; }
        /// <summary>
        /// 科目四考试状态
        /// </summary>
        [ExcelIgnore]
        public bool ExamFourState { get; set; }
        /// <summary>
        /// 报名日期
        /// </summary>
        [JsonConverter(typeof(DateOnlyConverter))]
        [ExcelColumnName("报名日期")]
        [SugarColumn(IsNullable = true)]
        public DateTime? SignDate { get; set; }
        /// <summary>
        /// 是否接送
        /// </summary>
        public virtual TransferEnum IsTransfer { get; set; }
        /// <summary>
        /// 报考类别(初驾、增驾)
        /// </summary>
        [ExcelColumnName("报考类别")]
        [SugarColumn(Length = 10, IsNullable = true)]
        public string SignType { get; set; }
        /// <summary>
        /// 原驾照类型
        /// </summary>
        [ExcelColumnName("原驾照类型")]
        [SugarColumn(Length = 10, IsNullable = true)]
        public string OriginDriveType { get; set; }
        /// <summary>
        /// 是否已面签
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public virtual BoolEnum? IsFaceSign { get; set; }
        /// <summary>
        /// 面签时间
        /// </summary>
        [JsonConverter(typeof(DateOnlyConverter))]
        [ExcelColumnName("面签时间")]
        [SugarColumn(IsNullable = true)]
        public DateTime? FaceSignDate { get; set; }
        /// <summary>
        /// 面签员
        /// </summary>
        [ExcelColumnName("面签员")]
        [SugarColumn(Length = 50, IsNullable = true)]
        public string FaceSigner { get; set; }
        /// <summary>
        /// 招生来源
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public virtual StudentSourceTypeEnum? SourceType { get; set; }

        /// <summary>
        /// 是否开卡
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public virtual BoolEnum? IsIssueCard { get; set; }
        /// <summary>
        /// 科目一考试预约时间
        /// </summary>
        [JsonConverter(typeof(DateOnlyConverter))]
        [ExcelIgnore]
        [SugarColumn(IsNullable = true)]
        public DateTime? ExamOneDate { get; set; }
        /// <summary>
        /// 科目二考试预约时间
        /// </summary>
        [JsonConverter(typeof(DateOnlyConverter))]
        [ExcelIgnore]
        [SugarColumn(IsNullable = true)]
        public DateTime? ExamTwoDate { get; set; }
        /// <summary>
        /// 科目三考试预约时间
        /// </summary>
        [JsonConverter(typeof(DateOnlyConverter))]
        [ExcelIgnore]
        [SugarColumn(IsNullable = true)]
        public DateTime? ExamThreeDate { get; set; }
        /// <summary>
        /// 科目四考试预约时间
        /// </summary>
        [JsonConverter(typeof(DateOnlyConverter))]
        [ExcelIgnore]
        [SugarColumn(IsNullable = true)]
        public DateTime? ExamFourDate { get; set; }

        /// <summary>
        /// 学员状态
        /// </summary>
        public virtual StudentState State { get; set; }

        /// <summary>
        /// 日志编号
        /// </summary>
        [ExcelIgnore]
        public int Recnum { get; set; }

        /// <summary>
        /// 科目二已是否分配教练
        /// </summary>
        [ExcelIgnore]
        public bool Km2Allocate { get; set; }
        /// <summary>
        /// 科目三是已否分配教练
        /// </summary>
        [ExcelIgnore]
        public bool Km3Allocate { get; set; }
        /// <summary>
        /// 模拟科目二是否已分配教练
        /// </summary>
        [ExcelIgnore]
        public bool SimulateKm2Allocate { get; set; }
        /// <summary>
        /// 模拟科目三是否已分配教练
        /// </summary>
        [ExcelIgnore]
        public bool SimulateKm3Allocate { get; set; }

        /// <summary>
        /// 模拟训练剩余时长-分钟
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public int TrainLeftMinute { get; set; }

        /// <summary>
        /// 计时平台学员Id
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public string PlatId { get; set; }

        /// <summary>
        /// 计时平台学员所属驾校Id
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public string PlatSchoolId { get; set; }
    }

    /// <summary>
    /// 所有学员信息表
    /// </summary>
    [SugarTable("all_student")]
    [Description("学员档案")]
    public class AllStudent : PrimaryKeyEntity<long>
    {
        ///// <summary>
        ///// 学员编号
        ///// </summary>           
        //[ExcelColumnName("学员编号")]
        //[SugarColumn(Length = 128, IsNullable = true)]
        //public string StudentNum { get; set; }

        /// <summary>
        /// 姓名
        /// </summary>           
        [SugarColumn(Length = 50, IsNullable = true)]
        public string Name { get; set; }

        ///// <summary>
        ///// 性别
        ///// </summary>           
        //[ExcelColumnName("性别")]
        //[SugarColumn(Length = 10, IsNullable = true)]
        //public string Sex { get; set; }

        ///// <summary>
        ///// 出生日期
        ///// </summary>           
        //[JsonConverter(typeof(DateOnlyConverter))]
        //[ExcelColumnName("出生日期")]
        //public DateTime? Birthday { get; set; }

        ///// <summary>
        ///// 身份证号
        ///// </summary>           
        //[ExcelColumnName("身份证号")]
        //[SugarColumn(Length = 50, IsNullable = true)]
        //public string CardId { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>           
        [PhoneNumber(ErrorMessage = ("请输入正确的手机号码"))]
        [ExcelColumnName("联系电话")]
        [SugarColumn(Length = 20, IsNullable = true)]
        public string Phone { get; set; }

        /// <summary>
        /// 租户id（必须）
        /// </summary>
        public long TenantId { get; set; }

        /// <summary>
        /// 所属驾校组织id
        /// </summary>           
        public long OrgId { get; set; }
    }
}
