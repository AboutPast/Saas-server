using Magic.Application.Entity;
using SqlSugar;
using System;
using System.ComponentModel;
using Magic.Application;
using MiniExcelLibs.Attributes;
using System.Text.Json.Serialization;
using static Magic.Core.Extensions;
using Magic.Application.Enum;

namespace Magic.Application.Entity
{
    /// <summary>
    /// 考试记录
    /// </summary>
    [SugarTable("Exam")]
    [Description("考试记录")]
    public class Exam  : DEntityDataTenant<long>
    {
        /// <summary>
        /// 学员Id
        /// </summary>
        [ExcelIgnore]
        public long StudentId { get; set; }
        /// <summary>
        /// 科目
        /// </summary>
        [ExcelColumnName("科目")]
        public Subject Subject { get; set; }
        /// <summary>
        /// 考试日期
        /// </summary>
        [JsonConverter(typeof(DateOnlyConverter))]
        [ExcelColumnName("考试日期")]
        public DateTime ExamDate { get; set; }
        /// <summary>
        /// 考试状态
        /// </summary>
        [ExcelColumnName("考试状态")]
        public ExamState State { get; set; }
        /// <summary>
        /// 成绩
        /// </summary>
        [ExcelColumnName("分数")]
        public int Score { get; set; }
        /// <summary>
        /// 审核状态
        /// </summary>
        [ExcelColumnName("审核状态")]
        public ExamAuditEnum Audits { get; set; }
    }
}

