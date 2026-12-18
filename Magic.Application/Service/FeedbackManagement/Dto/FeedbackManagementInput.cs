using Magic.Core;
using System;
using System.Collections.Generic;

namespace Magic.Application.Service.FeedbackManagement.Dto
{
    public class FeedbackManagementInput
    {
        /// <summary>
        /// 姓名
        /// </summary>           
        public string Name { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>           
        public string Phone { get; set; }

        /// <summary>
        /// 人员类型
        /// </summary>           
        public int PersonType { get; set; }

        /// <summary>
        /// 意见类型
        /// </summary>           
        public string OpinionType { get; set; }

        /// <summary>
        /// 意见
        /// </summary>           
        public string Opinion { get; set; }

        /// <summary>
        /// 图片Id
        /// </summary>           
        public virtual List<long> Image { get; set; }

        /// <summary>
        /// 处理状态
        /// </summary>           
        public int Status { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? CreatedTime { get; set; }
    }

    public class GetFeedbackManagementInput : PageInputBase
    {
        /// <summary>
        /// 反馈日期
        /// </summary>
        /// 
        public DateTime? DateTime { get; set; }

        /// <summary>
        /// 反馈类型
        /// </summary>
        public string OpinionType { get; set; }

        /// <summary>
        /// 处理状态
        /// </summary>           
        public int? Status { get; set; }
    }

    public class FeedbackManagementOutput : FeedbackManagementInput
    {
        public long Id { get; set; }

        /// <summary>
        /// 图片Id
        /// </summary>           
        public new string Image { get; set; }
    }

    public class DeleteFeedbackManagementInput
    {
        public long Id { get; set; }
    }

    public class FeedbackManagementDetailInput : DeleteFeedbackManagementInput
    {

    }

    public class UpdateFeedbackManagementInput : DeleteFeedbackManagementInput
    {
        public int Status { get; set; }
    }

    public class ExportFeedbackManagementInput
    {
        /// <summary>
        /// 反馈日期
        /// </summary>
        /// <example>null</example>
        public DateTime? DateTime { get; set; }

        /// <summary>
        /// 反馈类型
        /// </summary>
        /// <example>null</example>
        public string OpinionType { get; set; }

        /// <summary>
        /// 处理状态
        /// </summary>           
        /// <example>null</example>
        public int? Status { get; set; }

        /// <summary>
        /// 导出Id
        /// </summary>
        /// <example>null</example>
        public List<long> Id { get; set; }
    }
}
