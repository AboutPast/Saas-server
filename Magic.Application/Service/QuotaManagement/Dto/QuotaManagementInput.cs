using Magic.Application.Enum;
using System;
using System.Collections.Generic;

namespace Magic.Application.Service.QuotaManagement.Dto
{
    public class GetQuotaManagementInput : PageInputBase
    {
        /// <summary>
        /// 渠道ID
        /// </summary>
        public string ChannelId { get; set; }

        /// <summary>
        /// 配额类型（0-日配额/1-周配额/2-月配额/3-年配额）
        /// </summary>
        public QuotaTypeEnum? QuotaType { get; set; }

        /// <summary>
        /// 状态（0-正常/1-停运）
        /// </summary>
        public ChannelStatusEnum? Status { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? DateTime { get; set; }
    }

    public class QuotaManagementOutput
    {
        public long Id { get; set; }
        public string ProductId { get; set; }
        public string ChannelId { get; set; }
        public QuotaTypeEnum QuotaType { get; set; }
        public int? QuotaCount { get; set; }
        public int? UsedCount { get; set; }
        public int? AvailableQuota { get; set; }
        public decimal? UsageRate { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public ChannelStatusEnum Status { get; set; }
        public string Remark { get; set; }
        public DateTime? CreatedTime { get; set; }
        public DateTime? UpdatedTime { get; set; }
    }

    public class AddQuotaManagementInput
    {
        /// <summary>
        /// 产品ID
        /// </summary>
        public string ProductId { get; set; }

        /// <summary>
        /// 渠道ID
        /// </summary>
        public string ChannelId { get; set; }

        /// <summary>
        /// 配额类型（0-日配额/1-周配额/2-月配额/3-年配额）
        /// </summary>
        public QuotaTypeEnum QuotaType { get; set; }

        /// <summary>
        /// 配额数量
        /// </summary>
        public int QuotaCount { get; set; }

        /// <summary>
        /// 已使用数量
        /// </summary>
        public int? UsedCount { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
    }

    public class DeleteQuotaManagementInput
    {
        public long Id { get; set; }
    }

    public class QuotaManagementDetailInput
    {
        public long Id { get; set; }
    }

    public class UpdateQuotaManagementInput
    {
        public long Id { get; set; }
        /// <summary>
        /// 产品ID
        /// </summary>
        public string ProductId { get; set; }

        /// <summary>
        /// 渠道ID
        /// </summary>
        public string ChannelId { get; set; }

        /// <summary>
        /// 配额类型（0-日配额/1-周配额/2-月配额/3-年配额）
        /// </summary>
        public QuotaTypeEnum QuotaType { get; set; }

        /// <summary>
        /// 配额数量
        /// </summary>
        public int QuotaCount { get; set; }

        /// <summary>
        /// 已使用数量
        /// </summary>
        public int? UsedCount { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 状态（0-正常/1-停运）
        /// </summary>
        public ChannelStatusEnum Status { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
    }

    public class ExportQuotaManagementInput
    {
        /// <summary>
        /// 渠道ID
        /// </summary>
        public string ChannelId { get; set; }

        /// <summary>
        /// 配额类型
        /// </summary>
        public QuotaTypeEnum? QuotaType { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public ChannelStatusEnum? Status { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? DateTime { get; set; }

        /// <summary>
        /// 导出Id
        /// </summary>
        public List<long> Id { get; set; }
    }
}
