using Magic.Application.Enum;
using Magic.Application.Service.Student.Dto;
using Magic.Core;
using Magic.Core.Service;
using MiniExcelLibs.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using static Magic.Core.Extensions;

namespace Magic.Application.Service.Exam.Dto
{
    public class ExamInput : PageInputBase
    {
        public virtual long Id { get; set; }
        /// <summary>
        /// 学员Id
        /// </summary>
        public virtual long StudentId { get; set; }
        public string Name { get; set; }
        public string ExamType { get; set; }
        /// <summary>
        /// 科目
        /// </summary>
        public virtual Subject Subject { get; set; }
        /// <summary>
        /// 考试日期
        /// </summary>
        public DateTime ExamDate { get; set; }
        /// <summary>
        /// 考试状态
        /// </summary>
        public ExamState? State { get; set; }
        /// <summary>
        /// 成绩
        /// </summary>
        public int? Score { get; set; }
        /// <summary>
        /// 次数
        /// </summary>
        public int? Count { get; set; }
        /// <summary>
        /// 审核状态
        /// </summary>
        public ExamAuditEnum Audits { get; set; }
        /// <summary>
        /// 报名日期查询范围
        /// </summary>
        public DateTime[] SignDates { get; set; }
        /// <summary>
        /// 考试日期查询范围
        /// </summary>
        public DateTime[] ExamDates { get; set; }
    }
    public class AddExamInput : ExamInput
    {
        /// <summary>
        /// StudentId
        /// </summary>
        [Required(ErrorMessage = "学员Id不能为空")]
        public override long StudentId { get; set; }
    }

    public class DeleteExamInput
    {
        /// <summary>
        /// Id
        /// </summary>
        [Required(ErrorMessage = "Id不能为空")]
        public long Id { get; set; }
    }

    public class QueryExamListInput : ExamInput
    {
        public new List<Subject> Subject { get; set; }
    }

    public class UpdateExamInput : AddExamInput
    {
        /// <summary>
        /// Id
        /// </summary>
        [Required(ErrorMessage = "Id不能为空")]
        public override long Id { get; set; }
    }

    public class QueryExamInput : DeleteExamInput
    {

    }

    public class FailedFiveTime
    {
        public long StudentId { get; set; }
        public Subject Subject { get; set; }
        public DateTime? SignTime { get; set; }
    }

    public class DataSynchronizationInput
    {
        public List<QueryExamListOutput> ImportList { get; set; }
        public long UserId { get; set; }
        public string Name { get; set; }
        public string FileName { get; set; }
        public List<FailedFiveTime> FailedFiveTimes { get; set; }
        public List<long> Graduate { get; set; }
        public List<string> FailList { get; set; }
    }

    public class ExamListSave
    {
        public List<ExamSave> examList { get; set; }
    }
    public class ExamSave
    {
        /// <summary>
        /// 用于判断保存动作
        /// 0不变，1编辑，2新增，3删除
        /// </summary>
        public int Type { get; set; }
        public long Id { get; set; }

        /// <summary>
        /// 学员Id
        /// </summary>
        public long StudentId { get; set; }
        /// <summary>
        /// 科目
        /// </summary>
        public Subject Subject { get; set; }
        /// <summary>
        /// 考试日期
        /// </summary>
        public DateTime ExamDate { get; set; }
        /// <summary>
        /// 考试状态
        /// </summary>
        public ExamState State { get; set; }
        /// <summary>
        /// 成绩
        /// </summary>
        public int? Score { get; set; }
        /// <summary>
        /// 次数
        /// </summary>
        public int? Count { get; set; }
    }

    public class ExamExportOutput : Entity.Exam
    {
        /// <summary>
        /// 姓名
        /// </summary>
        [ExcelColumnName("姓名")]
        public string Name { get; set; }
        [ExcelColumnName("身份证号")]
        public string CardId { get; set; }
        [ExcelColumnName("手机号码")]
        public string Phone { get; set; }

        [ExcelColumnName("考试类型")]
        public string ExamType { get; set; }
    }

    public class QueryExamListOutput : ExamExportOutput
    {
        [ExcelColumnName("门店")]
        [ExcelColumnIndex(3)]
        public string Org { get; set; }
        [ExcelColumnName("考试次数")]
        [ExcelColumnIndex(10)]
        public int Count { get; set; }
    }

    public class ExamAuditsInput
    {
        /// <summary>
        /// Id
        /// </summary>
        public List<long> Id { get; set; }
    }

    public class DeleteExamRangeInput : ExamAuditsInput
    {

    }

    public class ExportList
    {
        /// <summary>
        /// 姓名
        /// </summary>
        [ExcelColumnName("姓名")]
        public string Name { get; set; }
        [ExcelColumnName("身份证号")]
        public string CardId { get; set; }
        [ExcelColumnName("手机号码")]
        public string Phone { get; set; }

        [ExcelColumnName("考试类型")]
        public string ExamType { get; set; }
        [ExcelColumnName("驾校分店")]
        public string SysOrgName { get; set; }
        [ExcelColumnName("科一考试次数")]
        public int Subject1Count {  get; set; }
        [ExcelColumnName("科二考试次数")]
        public int Subject2Count { get; set; }
        [ExcelColumnName("科三考试次数")]
        public int Subject3Count { get; set; }
        [ExcelColumnName("科四考试次数")]
        public int Subject4Count { get; set; }
    }
}
