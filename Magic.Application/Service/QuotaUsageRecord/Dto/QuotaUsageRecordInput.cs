using Magic.Application.Enum;
using System;
using System.Collections.Generic;

namespace Magic.Application.Service.QuotaUsageRecord.Dto
{
    public class GetQuotaUsageRecordInput : PageInputBase
    {
        /// <summary>
        /// 渠道ID
        /// </summary>
        public string ChannelId { get; set; }

        /// <summary>
        /// 渠道名称
        /// </summary>
        public string ChannelName { get; set; }

        /// <summary>
        /// 配额类型
        /// </summary>
        public QuotaTypeEnum? QuotaType { get; set; }

        /// <summary>
        /// 使用类型
        /// </summary>
        public UsageTypeEnum? UsageType { get; set; }

        /// <summary>
        /// 使用时间
        /// </summary>
        public DateTime? UseTime { get; set; }
    }

    public class QuotaUsageRecordOutput
    {
        public long Id { get; set; }
        public string QuotaId { get; set; }
        public string ProductId { get; set; }
        public string ChannelId { get; set; }
        public string ChannelName { get; set; }
        public QuotaTypeEnum QuotaType { get; set; }
        public string QuotaTypeText { get; set; }
        public int UseCount { get; set; }
        public DateTime? UseTime { get; set; }
        public UsageTypeEnum UsageType { get; set; }
        public string UsageTypeText { get; set; }
        public string Remark { get; set; }
        public DateTime? CreatedTime { get; set; }
    }

    public class AddQuotaUsageRecordInput
    {
        /// <summary>
        /// 配额ID
        /// </summary>
        public string QuotaId { get; set; }

        /// <summary>
        /// 产品ID
        /// </summary>
        public string ProductId { get; set; }

        /// <summary>
        /// 渠道ID
        /// </summary>
        public string ChannelId { get; set; }

        /// <summary>
        /// 渠道名称
        /// </summary>
        public string ChannelName { get; set; }

        /// <summary>
        /// 配额类型
        /// </summary>
        public QuotaTypeEnum QuotaType { get; set; }

        /// <summary>
        /// 使用数量
        /// </summary>
        public int UseCount { get; set; }

        /// <summary>
        /// 使用时间
        /// </summary>
        public DateTime? UseTime { get; set; }

        /// <summary>
        /// 使用类型
        /// </summary>
        public UsageTypeEnum UsageType { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
    }

    public class DeleteQuotaUsageRecordInput
    {
        public long Id { get; set; }
    }

    public class QuotaUsageRecordDetailInput
    {
        public long Id { get; set; }
    }

    public class UpdateQuotaUsageRecordInput
    {
        public long Id { get; set; }
        public string QuotaId { get; set; }
        public string ProductId { get; set; }
        public string ChannelId { get; set; }
        public string ChannelName { get; set; }
        public QuotaTypeEnum QuotaType { get; set; }
        public int UseCount { get; set; }
        public DateTime? UseTime { get; set; }
        public UsageTypeEnum UsageType { get; set; }
        public string Remark { get; set; }
    }
}
