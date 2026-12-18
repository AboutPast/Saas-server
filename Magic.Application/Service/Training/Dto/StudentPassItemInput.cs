using Magic.Application.Service.Student.Dto;
using Magic.Core;
using Magic.Core.Attributes;
using MiniExcelLibs.Attributes;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using static Magic.Core.Extensions;

/// <summary>
/// 学员练习明细
/// </summary>
public class StudentPassItemInput : PageInputBase
{
    /// <summary>
    /// Id
    /// </summary>
    public virtual long Id { get; set; }
    /// <summary>
    /// 学生ID
    /// </summary>
    public virtual long StudentId { get; set; }
    /// <summary>
    /// 学生姓名
    /// </summary>
    public virtual string Name { get; set; }
    /// <summary>
    /// 项目所属大类
    /// </summary>
    public virtual string ProjectCategory { get; set; }
    /// <summary>
    /// 项目名称
    /// </summary>
    public virtual string ProjectName { get; set; }
    /// <summary>
    /// 状态
    /// </summary>
    public virtual string State { get; set; }
    /// <summary>
    /// 开始通关时间
    /// </summary>
    public virtual DateTime StartTime { get; set; }
    /// <summary>
    /// 结束通关时间
    /// </summary>
    public virtual DateTime EndTime { get; set; }
    ///// <summary>
    ///// 学员通关行驶总里程
    ///// </summary>
    //public virtual decimal CarTotalMileage { get; set; }
    /// <summary>
    /// 学员在那个场景里通过的项目
    /// </summary>
    public virtual string SceneName { get; set; }
    /// <summary>
    /// 培训次数，包含失败与成功
    /// </summary>
    public virtual int TrainCount { get; set; }
    /// <summary>
    /// 通关次数
    /// </summary>
    public virtual int PassCount { get; set; }
    /// <summary>
    /// 分数
    /// </summary>
    public virtual int Score { get; set; }
    ///// <summary>
    ///// 设备类型 0模拟机 1实车 2动感模拟器
    ///// </summary>
    //public virtual int DeviceType { get; set; }
    /// <summary>
    /// 是否通过
    /// </summary>
    public bool? IsPass { get; set; }
}
public class QueryStudentPassItemInput: StudentPassItemInput
{
    /// <summary>
    /// Id
    /// </summary>
    [Required(ErrorMessage = "Id不能为空")]
    public override long Id { get; set; }
}

public class QueryStudentPassItemOutput: StudentPassItem
{
    /// <summary>
    /// 姓名
    /// </summary>           
    public string Name { get; set; }

    /// <summary>
    /// 考试类型（C1\C2）
    /// </summary>           
    public string ExamType { get; set; }
}
public class AddStudentPassItemInput
{
    /// <summary>
    /// 学员Id
    /// </summary>
    public virtual long StudentId { get; set; }
    /// <summary>
    /// 项目所属大类
    /// </summary>
    public virtual string ProjectCategory { get; set; }
    /// <summary>
    /// 项目名称
    /// </summary>
    public virtual string ProjectName { get; set; }
    /// <summary>
    /// 开始通关时间
    /// </summary>
    public virtual DateTime StartTime { get; set; }
    /// <summary>
    /// 结束通关时间
    /// </summary>
    public virtual DateTime EndTime { get; set; }
    ///// <summary>
    ///// 学员通关行驶总里程
    ///// </summary>
    //public virtual decimal CarTotalMileage { get; set; }
    /// <summary>
    /// 学员在那个场景里通过的项目
    /// </summary>
    public virtual string SceneName { get; set; }
    /// <summary>
    /// 分数
    /// </summary>
    public virtual int Score { get; set; }
    ///// <summary>
    ///// 设备类型 0模拟机 1实车 2动感模拟器
    ///// </summary>
    //public virtual int DeviceType { get; set; }
    /// <summary>
    /// 扣分明细
    /// </summary>
    public List<Deduct> DeduceItemList { get; set; }
}

public class DeleteStudentPassItemInput
{
    /// <summary>
    /// Id
    /// </summary>
    [Required(ErrorMessage = "Id不能为空")]
    public long Id { get; set; }
}

public class UpdateStudentPassItemInput : AddStudentPassItemInput
{
    public long Id { get; set; }
}
//public class PassItemLoginRedis
//{ 
//    public string QRId { get; set; }
//    public string DeviceCode { get; set; }
//    public int DeviceType { get; set; }
//    public bool IsLogin { get; set; }
//    public string SessionId { get; set; }
//    public LoginStudentOutput LoginStudentOutput { get; set; }
//}
//public class PassItemStudentLoginInfo : PassItemLoginRedis
//{ 
//    public long StudentId { get; set; }
//}
//public class PassItemLoginState
//{ 
//    /// <summary>
//    /// 设备编码
//    /// </summary>
//    public string DeviceCode { get; set; }
//}
public class PassItemInput
{
    /// <summary>
    /// 学生ID
    /// </summary>
    [Required(ErrorMessage="学生ID不能为空")]
    public long StudentId { get; set; }
    /// <summary>
    /// 项目所属大类
    /// </summary>
    public string ProjectCategory { get; set; }
    /// <summary>
    /// 项目名称
    /// </summary>
    public string ProjectName { get; set; }
    /// <summary>
    /// 设备类型
    /// </summary>
    public int DeviceType { get; set; }
}
//public class PassItemOutput: PassItemInput
//{
//    /// <summary>
//    /// 基础训练是否需要通关
//    /// </summary>
//    public bool JCXLNeedPass { get; set; }
//    /// <summary>
//    /// 科目二训练是否需要通关
//    /// </summary>
//    public bool KM2NeedPass { get; set; }
//    /// <summary>
//    /// 科目三训练是否需要通关
//    /// </summary>
//    public bool KM3NeedPass { get; set; }
//    /// <summary>
//    /// 是否通关
//    /// </summary>
//    public bool IsPass { get; set; }
//    /// <summary>
//    /// 下一通关大类
//    /// </summary>
//    public string NextProjectCategory { get; set; }
//    /// <summary>
//    /// 下一通关项目
//    /// </summary>
//    public string NextProjectName { get; set; }
//}
public class PassItemList
{
    /// <summary>
    /// 学员ID
    /// </summary>
    public long StudentId { get; set; }
    /// <summary>
    /// 设备类型
    /// </summary>
    public int DeviceType { get; set; }
    /// <summary>
    /// 考试类型
    /// </summary>
    public string ExamType { get; set; }
    /// <summary>
    /// 基础训练是否需要通关
    /// </summary>
    public bool JCXLNeedPass { get; set; }
    /// <summary>
    /// 科目二训练是否需要通关
    /// </summary>
    public bool KM2NeedPass { get; set; }
    /// <summary>
    /// 科目三训练是否需要通关
    /// </summary>
    public bool KM3NeedPass { get; set; }
    /// <summary>
    /// 通关项目列表
    /// </summary>
    public List<PassItemInfo> PassItemInfoList { get; set; }
}
/// <summary>
/// 通关项目
/// </summary>
public class PassItemInfo
{ 
    /// <summary>
    /// 所属大类
    /// </summary>
    public string ProjectCategory { get; set; }
    /// <summary>
    /// 项目名
    /// </summary>
    public string ProjectName { get; set; }
    /// <summary>
    /// 排序号
    /// </summary>
    public int Sort { get; set; }
    /// <summary>
    /// 是否通过
    /// </summary>
    public bool IsPass { get; set; }
    /// <summary>
    /// 是否解锁
    /// </summary>
    public bool IsUnLock { get; set; }
    /// <summary>
    /// 通关合格次数
    /// </summary>
    public int PassCount { get; set; }
    /// <summary>
    /// 通关总次数
    /// </summary>
    public int TotalCount { get; set; }
}
/// <summary>
/// 扣分项目
/// </summary>
public class Deduct
{ 
    /// <summary>
    /// 项目扣分数
    /// </summary>
    public int DeductPoint { get; set; }
    /// <summary>
    /// 扣分项目
    /// </summary>
    public string DeductItem { get; set; }
}
//public class DeductListInput
//{ 
//    /// <summary>
//    /// 学员通关项目ID
//    /// </summary>
//    public long StudentPassItemId { get; set; }
//}
//public class StudentTrainningInput: PageInputBase
//{ 
//    public string Name { get; set; }
//    public int DeviceType { get; set; }
//}
//public class StudentTrainReportInput
//{ 
//    public long StudentId { get; set; }
//    public int DeviceType { get; set; }
//    public string ProjectCategory { get; set; }
//}
//public class StudentPassRate
//{
//    public long StudentId { get; set; }
//    public string Phone { get; set; }
//    public string Name { get; set; }
//    [JsonConverter(typeof(DateOnlyConverter))]
//    public DateTime StartTime {get;set;}
//    public TimeSpan TotalTrainTime { get;set;}
//    [DisplayFormat(DataFormatString = "{0:N2}")]
//    public decimal PassRate { get; set;}
//}
//public class TrainRecord
//{
//    public long StudentId { get; set; }
//    public string ProjectName { get; set; }
//    public TimeSpan TrainTime { get; set;}
//    public int TrainCount { get; set; }
//    public int PassCount { get; set; }
//    [DisplayFormat(DataFormatString = "{0:N2}")]
//    public decimal PassRate { get; set; }
//}
//public class TrainErrAnaly
//{ 
//    public string ProjectName { get; set; }
//    public string ErrorName { get; set; }
//    public int ErrorCount { get; set; }
//}
//public class StudentTrainReportOutput
//{ 
//    public StudentPassRate studentPassRate { get; set; }
//    public List<TrainRecord> trainRecords { get; set; }
//    public List<TrainErrAnaly> trainErrAnalies { get; set; }
//}
public class DeviceStateInput
{
    public string DeviceCode { get; set; }
    public string SchoolName { get; set; } = "DEVICE_STATE";
}
//public class SaveFaceInput
//{
//    public string SessionId { get; set; }
//    public string Face { get; set; }
//}
//public class FaceIsRegInput
//{
//    public string SessionId { get; set; }
//}