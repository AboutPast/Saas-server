using Magic.Application.Enum;
using System;

namespace Magic.Application.Service.DistributionFlow.Dto
{
    public class GetDistributionFlowInput : PageInputBase
    {
        public string DistributionNo { get; set; }
        public string OrderNo { get; set; }
        public string ChannelId { get; set; }
        public string ChannelName { get; set; }
        public DistributionStatusEnum? DistributionStatus { get; set; }
        public DistributionTypeEnum? DistributionType { get; set; }
        public DateTime? DistributionTime { get; set; }
    }

    public class DistributionFlowOutput
    {
        public long Id { get; set; }
        public string DistributionNo { get; set; }
        public string OrderNo { get; set; }
        public string ChannelId { get; set; }
        public string ChannelName { get; set; }
        public decimal DistributionAmount { get; set; }
        public decimal DistributionRatio { get; set; }
        public DistributionTypeEnum DistributionType { get; set; }
        public DistributionStatusEnum DistributionStatus { get; set; }
        public string DistributionStatusText { get; set; }
        public DateTime? DistributionTime { get; set; }
        public string DistributionDesc { get; set; }
        public string Remark { get; set; }
        public DateTime? CreatedTime { get; set; }
        public DateTime? UpdatedTime { get; set; }
    }

    public class AddDistributionFlowInput
    {
        public string DistributionNo { get; set; }
        public string OrderNo { get; set; }
        public string ChannelId { get; set; }
        public string ChannelName { get; set; }
        public decimal DistributionAmount { get; set; }
        public decimal DistributionRatio { get; set; }
        public DistributionTypeEnum DistributionType { get; set; }
        public DistributionStatusEnum DistributionStatus { get; set; }
        public DateTime? DistributionTime { get; set; }
        public string DistributionDesc { get; set; }
        public string Remark { get; set; }
    }

    public class DeleteDistributionFlowInput
    {
        public long Id { get; set; }
    }

    public class DistributionFlowDetailInput
    {
        public long Id { get; set; }
    }

    public class UpdateDistributionFlowInput
    {
        public long Id { get; set; }
        public string DistributionNo { get; set; }
        public string OrderNo { get; set; }
        public string ChannelId { get; set; }
        public string ChannelName { get; set; }
        public decimal DistributionAmount { get; set; }
        public decimal DistributionRatio { get; set; }
        public DistributionTypeEnum DistributionType { get; set; }
        public DistributionStatusEnum DistributionStatus { get; set; }
        public DateTime? DistributionTime { get; set; }
        public string DistributionDesc { get; set; }
        public string Remark { get; set; }
    }
}
