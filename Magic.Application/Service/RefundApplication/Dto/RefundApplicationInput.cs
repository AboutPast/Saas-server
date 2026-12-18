using Magic.Application.Enum;
using System;

namespace Magic.Application.Service.RefundApplication.Dto
{
    public class GetRefundApplicationInput : PageInputBase
    {
        public string RefundNo { get; set; }
        public string OrderNo { get; set; }
        public string ChannelId { get; set; }
        public string ChannelName { get; set; }
        public string UserId { get; set; }
        public RefundStatusEnum? RefundStatus { get; set; }
        public RefundTypeEnum? RefundType { get; set; }
        public DateTime? RefundTime { get; set; }
    }

    public class RefundApplicationOutput
    {
        public long Id { get; set; }
        public string RefundNo { get; set; }
        public string OrderNo { get; set; }
        public string ChannelId { get; set; }
        public string ChannelName { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
        public decimal RefundAmount { get; set; }
        public RefundTypeEnum RefundType { get; set; }
        public RefundStatusEnum RefundStatus { get; set; }
        public string RefundStatusText { get; set; }
        public string RefundReason { get; set; }
        public string AuditPerson { get; set; }
        public DateTime? AuditTime { get; set; }
        public string AuditRemark { get; set; }
        public DateTime? RefundTime { get; set; }
        public string Remark { get; set; }
        public DateTime? CreatedTime { get; set; }
        public DateTime? UpdatedTime { get; set; }
    }

    public class AddRefundApplicationInput
    {
        public string RefundNo { get; set; }
        public string OrderNo { get; set; }
        public string ChannelId { get; set; }
        public string ChannelName { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
        public decimal RefundAmount { get; set; }
        public RefundTypeEnum RefundType { get; set; }
        public RefundStatusEnum RefundStatus { get; set; }
        public string RefundReason { get; set; }
        public string Remark { get; set; }
    }

    public class DeleteRefundApplicationInput
    {
        public long Id { get; set; }
    }

    public class RefundApplicationDetailInput
    {
        public long Id { get; set; }
    }

    public class UpdateRefundApplicationInput
    {
        public long Id { get; set; }
        public string RefundNo { get; set; }
        public string OrderNo { get; set; }
        public string ChannelId { get; set; }
        public string ChannelName { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
        public decimal RefundAmount { get; set; }
        public RefundTypeEnum RefundType { get; set; }
        public RefundStatusEnum RefundStatus { get; set; }
        public string RefundReason { get; set; }
        public string AuditPerson { get; set; }
        public DateTime? AuditTime { get; set; }
        public string AuditRemark { get; set; }
        public DateTime? RefundTime { get; set; }
        public string Remark { get; set; }
    }
}
