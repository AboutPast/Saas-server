using Magic.Application.Entity;
using Magic.Application.Enum;
using Magic.Core;
using Magic.Core.Entity;
using MiniExcelLibs.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using static Magic.Core.Extensions;

namespace Magic.Application.Service.Student.Dto
{
    public class StudentAllocateInput : PageInputBase
    {
        /// <summary>
        /// Id
        /// </summary>
        public virtual long Id { get; set; }
        /// <summary>
        /// 科目类型
        /// </summary>
        public Subject? Subject { get; set; }
        /// <summary>
        /// 学生Id
        /// </summary>
        public virtual long StudentId { get; set; }
        /// <summary>
        /// 分配教练员工ID
        /// </summary>
        public long CoachId { get; set; }
        /// <summary>
        /// 分配类型：1实车，0模拟机
        /// </summary>
        public int? DeviceType { get; set; }
        /// <summary>
        /// 首次上车时间
        /// </summary>
        public DateTime StartTime { get; set; }
        /// <summary>
        /// 是否已分配
        /// </summary>
        public bool IsAllocate { get; set; } = false;
        /// <summary>
        /// 科目一考试状态
        /// </summary>
        public bool ExamOneState { get; set; }
        /// <summary>
        /// 科目二考试状态
        /// </summary>
        public bool ExamTwoState { get; set; }
        /// <summary>
        /// 科目三考试状态
        /// </summary>
        public bool ExamThreeState { get; set; }
        /// <summary>
        /// 科目四考试状态
        /// </summary>
        public bool ExamFourState { get; set; }
        public string ExamType { get; set; }
        public long? OrgId { get; set; }
        public string CoachName { get; set; }
        public string Remark { get; set; }
        public DateTime? ExamDate { get; set; }
        public bool IsBookExam { get; set; }
        public string StreetTown { get; set; }
    }
    public class AddStudentAllocateInput
    {
        public List<StudentAllocate> studentAllocates { get; set; }
    }

    public class DeleteStudentAllocateInput
    {
        /// <summary>
        /// Id
        /// </summary>
        [Required(ErrorMessage = "Id不能为空")]
        public long Id { get; set; }
    }

    public class GetCoachListOutput
    {
        public string ExamTypes {  get; set; }
        public string TeachCourses { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Tel { get; set; }
        public CommonStatus Status { get; set; }
        //public long? TenantId { get; set; }
        public long Id { get; set; }
        public int StudentCount { get; set; } = 0;
    }

    public class QueryAllocatePageInput : PageInputBase
    {
        public bool IsAllocate { get; set; } = false;
        public Subject? Subject { get; set; }
        public int? DeviceType { get; set; }
        public string ExamType { get; set; }
        public long? OrgId { get; set; }
        public string CoachName { get; set; }
        public DateTime? StartExamDate { get; set; }
        public DateTime? EndExamDate { get; set; }
        public string StreetTown { get; set; }
    }

    public class BulkDeleteAllocateInput
    {
        public long[] Ids { get; set; }
    }

    public class UpdateStudentAllocateInput : StudentAllocateInput
    {
        /// <summary>
        /// Id
        /// </summary>
        [Required(ErrorMessage = "Id不能为空")]
        public override long Id { get; set; }
    }

    public class QueryStudentAllocateInput : DeleteStudentAllocateInput
    {

    }
    public class QueryAllocateOutPut
    {
        public string Name { get; set; }
        //public Subject? Subject { get; set; }

        //public int? DeviceType { get; set; }
        public DateTime? CreatedTime { get; set; }
        public long StudentId { get; set; }
        public bool IsAllocate { get; set; }
        public string CardId { get; set; }
        public string Phone { get; set; }
        public string ExamType { get; set; }
        public long? OrgId { get; set; }
        public string Sex { get; set; }
        public bool ExamOneState { get; set; }
        public bool ExamTwoState { get; set; }
        public bool ExamThreeState { get; set; }
        public bool ExamFourState { get; set; }
        [JsonConverter(typeof(DateOnlyConverter))]
        public DateTime? SignDate { get; set; }
        public string Remark { get; set; }
        [JsonConverter(typeof(DateOnlyConverter))]
        public DateTime? ExamDate { get; set; }
        public string StreetTown { get; set; }
    }

    public class UnassignedExportOutput
    {
        [ExcelColumnName("姓名")]
        public string Name { get; set; }
        [ExcelColumnName("性别")]
        public string Sex { get; set; }
        [ExcelColumnName("电话")]
        public string Phone { get; set; }
        [ExcelColumnName("考试车型")]
        public string ExamType { get; set; }
        [ExcelColumnName("门店")]
        public string Org {  get; set; }
        [ExcelColumnName("考试日期")]
        [JsonConverter(typeof(DateOnlyConverter))]
        public DateTime? ExamDate { get; set; }
        [ExcelColumnName("接送地址")]
        public string StreetTown { get; set; }
    }

    public class QueryAllocateListOutPut : QueryAllocateOutPut
    {
        public long Id { get; set; }
        public int DeviceType { get; set; }
        public long CoachId { get; set; }
        public string CoachName { get; set; }
        public Subject Subject { get; set; }
    }
    public class OneKeyAllocateInput
    {
        public List<long> CoachIds { get; set; }
        public List<long> StudentIds { get; set; }
        public Subject Subject { get; set; }
        public int DeviceType { get; set; }
        /// <summary>
        /// 科二、科三优先分配相同教练
        /// </summary>
        public bool IsSameCoach { get; set; }
        /// <summary>
        /// 介绍人为教练时优先分配
        /// </summary>
        public bool IsInivter { get; set; }
        /// <summary>
        /// 大于60岁的学员，分配给名下大龄在训学员较少的教练
        /// </summary>
        public bool IsOlder { get; set; }
        /// <summary>
        /// 分配给在训人数最少的教练
        /// </summary>
        public bool IsLeast { get; set; }
    }
    public class AllocateCoach
    {
        public long CoachId { get; set; }
        public string Phone { get; set; }
        public int StudentCount { get; set; }
        public int StudentAvgAge { get; set; }
        public List<SysUserExamType> sysUserExamTypes { get; set; }
        public List<SysUserTeachCourse> sysUserTeachCourses { get; set; }
    }
    public class AllocateExport
    {
        [ExcelColumnName("学员")]
        public string StudentName { get; set; }
        [ExcelColumnName("教练")]
        public string CoachName { get; set; }
        [ExcelColumnName("学员电话")]
        public string StudentTel { get; set; }
        [ExcelColumnName("科目")]
        public Subject Subject { get; set; }
        [ExcelColumnName("考试日期")]
        public DateTime? ExamDate { get; set; }
        [ExcelColumnName("车型")]
        public string ExamType { get; set; }
        [ExcelColumnName("设备类型")]
        public DeviceType? DeviceType { get; set; }
        [ExcelColumnName("所属分店")]
        public string OrgName { get; set; }
        [ExcelColumnName("接送地址")]
        public string StreetTown { get; set; }
    }
}
