using Magic.Application.Enum;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Magic.Application.Service.ChannelOpenRecord.Dto
{
    public class GetChannelOpenRecordInput : PageInputBase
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
        /// 渠道类型
        /// </summary>
        public ChannelTypeEnum? ChannelType { get; set; }

        /// <summary>
        /// 开通状态
        /// </summary>
        public OpenStatusEnum? OpenStatus { get; set; }

        /// <summary>
        /// 开通时间
        /// </summary>
        public DateTime? OpenTime { get; set; }

        /// <summary>
        /// 产品ID
        /// </summary>
        public string ProductId { get; set; }
    }

    public class ChannelOpenRecordOutput
    {
        public long Id { get; set; }
        public string ChannelId { get; set; }
        public string ChannelName { get; set; }
        public ChannelTypeEnum ChannelType { get; set; }
        public string ChannelTypeText { get; set; }
        public string ContactPerson { get; set; }
        public string ContactPhone { get; set; }
        public DateTime? OpenTime { get; set; }
        public OpenStatusEnum OpenStatus { get; set; }
        public string OpenStatusText { get; set; }
        public string ProductId { get; set; }
        public string ProductName { get; set; }
        public UsageStatusEnum UsageStatus { get; set; }
        public string UsageStatusText { get; set; }
        public decimal ProductDuration { get; set; }
        public int Times { get; set; }
        public decimal RemainingDuration { get; set; }
        public int RemainingTimes { get; set; }
        public int ValidityDays { get; set; }
        public string Version { get; set; }
        public DateTime? FirstUseTime { get; set; }
        public int UsedTimes { get; set; }
        public DateTime? LastUseTime { get; set; }
        public string Remark { get; set; }
        public DateTime? CreatedTime { get; set; }
        public DateTime? UpdatedTime { get; set; }
    }

    public class AddChannelOpenRecordInput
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
        /// 渠道类型
        /// </summary>
        public ChannelTypeEnum ChannelType { get; set; }

        /// <summary>
        /// 联系人
        /// </summary>
        public string ContactPerson { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        public string ContactPhone { get; set; }

        /// <summary>
        /// 开通时间
        /// </summary>
        public DateTime? OpenTime { get; set; }

        /// <summary>
        /// 开通状态
        /// </summary>
        public OpenStatusEnum OpenStatus { get; set; }

        /// <summary>
        /// 产品ID
        /// </summary>
        public string ProductId { get; set; }

        /// <summary>
        /// 产品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 使用状态
        /// </summary>
        public UsageStatusEnum UsageStatus { get; set; }

        /// <summary>
        /// 产品时长
        /// </summary>
        public decimal ProductDuration { get; set; }

        /// <summary>
        /// 次数
        /// </summary>
        public int Times { get; set; }

        /// <summary>
        /// 剩余时长
        /// </summary>
        public decimal RemainingDuration { get; set; }

        /// <summary>
        /// 剩余次数
        /// </summary>
        public int RemainingTimes { get; set; }

        /// <summary>
        /// 效期（天数）
        /// </summary>
        public int ValidityDays { get; set; }

        /// <summary>
        /// 版本
        /// </summary>
        public string Version { get; set; }

        /// <summary>
        /// 首次使用时间
        /// </summary>
        public DateTime? FirstUseTime { get; set; }

        /// <summary>
        /// 使用次数
        /// </summary>
        public int UsedTimes { get; set; }

        /// <summary>
        /// 最后使用时间
        /// </summary>
        public DateTime? LastUseTime { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
    }

    public class DeleteChannelOpenRecordInput
    {
        public long Id { get; set; }
    }

    public class ChannelOpenRecordDetailInput
    {
        public long Id { get; set; }
    }

    public class UpdateChannelOpenRecordInput
    {
        public long Id { get; set; }
        public string ChannelId { get; set; }
        public string ChannelName { get; set; }
        public ChannelTypeEnum ChannelType { get; set; }
        public string ContactPerson { get; set; }
        public string ContactPhone { get; set; }
        public DateTime? OpenTime { get; set; }
        public OpenStatusEnum OpenStatus { get; set; }
        public string ProductId { get; set; }
        public string ProductName { get; set; }
        public UsageStatusEnum UsageStatus { get; set; }
        public decimal ProductDuration { get; set; }
        public int Times { get; set; }
        public decimal RemainingDuration { get; set; }
        public int RemainingTimes { get; set; }
        public int ValidityDays { get; set; }
        public string Version { get; set; }
        public DateTime? FirstUseTime { get; set; }
        public int UsedTimes { get; set; }
        public DateTime? LastUseTime { get; set; }
        public string Remark { get; set; }
    }
}
