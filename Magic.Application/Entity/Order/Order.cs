namespace Magic.Application.Entity
{
    ///<summary>
    ///订单表
    ///</summary>
    [SugarTable("order", "订单表")]
    public partial class Order : DEntityDataTenant<string>
    {
        /// <summary>
        /// 营销商品ID，原字段GoodsPublish
        /// </summary>
        [SugarColumn(Length = 50, IsNullable = true)]
        public string GoodsId { get; set; }

        /// <summary>
        /// 营销商品名称，原字段GoodsPublishName
        /// </summary>
        [SugarColumn(Length = 100, IsNullable = true)]
        public string GoodsName { get; set; }

        /// <summary>
        /// 基础商品ID
        /// </summary>
        [SugarColumn(Length = 50, IsNullable = true)]
        public string BaseGoodsId { get; set; }

        ///// <summary>
        ///// 业务用户ID
        ///// </summary>
        //[SugarColumn(Length = 50, IsNullable = true)]
        //public string User { get; set; }

        /// <summary>
        /// 业务用户名称
        /// </summary>
        [SugarColumn(Length = 50, IsNullable = true)]
        public string UserName { get; set; }

        ///// <summary>
        ///// 业务用户扩展
        ///// </summary>
        //[SugarColumn(Length = 500, IsNullable = true)]
        //public string UserBusiness { get; set; }

        /// <summary>
        /// 学员手机号
        /// </summary>
        [SugarColumn(Length = 15, IsNullable = true)]
        public string UserPhone { get; set; }

        ///// <summary>
        ///// 业务用户区域代码
        ///// </summary>
        //[SugarColumn(IsNullable = true)]
        //public int? UserRegion { get; set; }

        /// <summary>
        /// 学员IP
        /// </summary>
        [SugarColumn(Length = 50, IsNullable = true)]
        public string Ip { get; set; }

        /// <summary>
        /// 应付金额（单位：分）
        /// </summary>
        public int Amount { get; set; }

        /// <summary>
        /// 状态（0:待支付 1:成功 2:失败 4:已退款 5:取消订单）
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public int Status { get; set; }

        /// <summary>
        /// 实付金额（单位：分）
        /// </summary>
        public int PayAmount { get; set; }

        /// <summary>
        /// 支付渠道（W06:微信小程序支付 H01:H5支付）
        /// </summary>
        [SugarColumn(Length = 10, IsNullable = true)]
        public string PayChannel { get; set; }

        /// <summary>
        /// 支付时间
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public DateTime? PayTime { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Remark { get; set; }

        /// <summary>
        /// 订单来源 APP：APP H5：H5
        /// </summary>
        [SugarColumn(Length = 10, IsNullable = true)]
        public string CredentialSource { get; set; }

        /// <summary>
        /// 扫码的设备ID
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public long? DeviceId { get; set; }

        ///// <summary>
        ///// 订单系统来源
        ///// </summary>
        //[SugarColumn(Length = 10, IsNullable = true)]
        //public string SystemSource { get; set; }

        ///// <summary>
        ///// 发起支付流水号
        ///// </summary>
        //[SugarColumn(Length = 50, IsNullable = true)]
        //public string PayApplySerial { get; set; }

        /// <summary>
        /// 退款流水号
        /// </summary>
        [SugarColumn(Length = 20, IsNullable = true)]
        public string RefundSerial { get; set; }

        /// <summary>
        /// 退款原因
        /// </summary>
        [SugarColumn(Length = 100, IsNullable = true)]
        public string RefundReason { get; set; }

        ///// <summary>
        ///// 退款金额（单位：分）
        ///// </summary>
        //public int Amount { get; set; }

        /// <summary>
        /// 退款状态（1:待退款 2:已退款 3:退款失败 4:拒绝退款 5:退款中）
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public int? RefundStatus { get; set; }

        /// <summary>
        /// 退款失败原因
        /// </summary>
        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string RefundMessage { get; set; }

        /// <summary>
        /// 退款到账时间
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public DateTime? RefundTime { get; set; }

        ///// <summary>
        ///// 退款原始流水号
        ///// </summary>
        //public string OriginalSerial { get; set; }

        /// <summary>
        /// 申请退款时间
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public DateTime? ApplyRefundTime { get; set; }

        /// <summary>
        /// 获得模拟训练时长-分钟
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public int? TrainMinute { get; set; }
    }
}
