namespace Magic.Application.Entity
{
    ///<summary>
    ///退款申请表
    ///</summary>
    [SugarTable("refund_application", "退款申请表")]
    public partial class RefundApplication : DEntityDataTenant<long>
    {
        /// <summary>
        /// 退款编号
        /// </summary>
        [SugarColumn(Length = 50, IsNullable = true)]
        public string RefundNo { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        [SugarColumn(Length = 50, IsNullable = true)]
        public string OrderNo { get; set; }

        /// <summary>
        /// 渠道ID
        /// </summary>
        [SugarColumn(Length = 50, IsNullable = true)]
        public string ChannelId { get; set; }

        /// <summary>
        /// 渠道名称
        /// </summary>
        [SugarColumn(Length = 100, IsNullable = true)]
        public string ChannelName { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        [SugarColumn(Length = 50, IsNullable = true)]
        public string UserId { get; set; }

        /// <summary>
        /// 用户名称
        /// </summary>
        [SugarColumn(Length = 50, IsNullable = true)]
        public string UserName { get; set; }

        /// <summary>
        /// 退款金额
        /// </summary>
        [SugarColumn(ColumnDataType = "decimal(18,2)", IsNullable = true)]
        public decimal RefundAmount { get; set; }

        /// <summary>
        /// 退款类型（0-全额退款/1-部分退款）
        /// </summary>
        [SugarColumn(ColumnDataType = "int", IsNullable = true)]
        public RefundTypeEnum RefundType { get; set; }

        /// <summary>
        /// 退款状态（0-待审核/1-审核通过/2-审核拒绝/3-已退款/4-退款失败）
        /// </summary>
        [SugarColumn(ColumnDataType = "int", IsNullable = true)]
        public RefundStatusEnum RefundStatus { get; set; }

        /// <summary>
        /// 退款状态文本
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string RefundStatusText { get; set; }

        /// <summary>
        /// 退款原因
        /// </summary>
        [SugarColumn(Length = 500, IsNullable = true)]
        public string RefundReason { get; set; }

        /// <summary>
        /// 审核人
        /// </summary>
        [SugarColumn(Length = 50, IsNullable = true)]
        public string AuditPerson { get; set; }

        /// <summary>
        /// 审核时间
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public DateTime? AuditTime { get; set; }

        /// <summary>
        /// 审核备注
        /// </summary>
        [SugarColumn(Length = 500, IsNullable = true)]
        public string AuditRemark { get; set; }

        /// <summary>
        /// 退款时间
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public DateTime? RefundTime { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [SugarColumn(Length = 500, IsNullable = true)]
        public string Remark { get; set; }
    }
}
