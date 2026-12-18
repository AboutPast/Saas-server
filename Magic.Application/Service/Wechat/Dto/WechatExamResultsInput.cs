using MiniExcelLibs.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Magic.Core.Extensions;

namespace Magic.Application.Service.Wechat.Dto
{
    public class GetExamRecordsInput
    {
        public long Id { get; set; }
    }

    public class GetExamRecordsOutput
    {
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
    }

    public class RecentExamOutput
    {
        public long Id { get; set; }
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
    }

    public class RecentExamInput : GetExamRecordsInput
    {

    }

    public class UpdateExamStatusInput
    {
        /// <summary>
        /// 考试记录Id
        /// </summary>
        public long ExamId { get; set; }

        /// <summary>
        /// 考试状态
        /// </summary>
        public ExamState State { get; set; }
    }
}
