using Magic.Application.Enum;
using System;

namespace Magic.Application.Service.Order.Dto
{
    public class GetOrderInput : PageInputBase
    {
        /// <summary>
        /// 营销商品名称
        /// </summary>
        [SugarColumn(Length = 100, IsNullable = true)]
        public string GoodsName { get; set; }

        /// <summary>
        /// 基础商品ID
        /// </summary>
        [SugarColumn(Length = 50, IsNullable = true)]
        public string BaseGoodsId { get; set; }

        /// <summary>
        /// 业务用户名称
        /// </summary>
        [SugarColumn(Length = 50, IsNullable = true)]
        public string UserName { get; set; }

        /// <summary>
        /// 学员手机号
        /// </summary>
        [SugarColumn(Length = 15, IsNullable = true)]
        public string UserPhone { get; set; }

        ///// <summary>
        ///// 应付金额（单位：分）
        ///// </summary>
        //public int Amount { get; set; }

        /// <summary>
        /// 状态（0:待支付 1:成功 2:失败 3:退款中 4:已退款 5:取消订单）
        /// </summary>
        public int? Status { get; set; }

        /// <summary>
        /// 退款状态（1:待退款 2:已退款 3:退款失败 4:取消退款 5:退款中）
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public int? RefundStatus { get; set; }

        ///// <summary>
        ///// 实付金额（单位：分）
        ///// </summary>
        //public int PayAmount { get; set; }

        /// <summary>
        /// 支付渠道（W06:微信小程序支付 H01:H5支付）
        /// </summary>
        [SugarColumn(Length = 10, IsNullable = true)]
        public string PayChannel { get; set; }

        ///// <summary>
        ///// 支付时间
        ///// </summary>
        //[SugarColumn(IsNullable = true)]
        //public DateTime? PayTime { get; set; }

        ///// <summary>
        ///// 备注
        ///// </summary>
        //[SugarColumn(Length = 500, IsNullable = true)]
        //public string Remark { get; set; }

        /// <summary>
        /// 订单来源 APP：APP H5：H5
        /// </summary>
        public string CredentialSource { get; set; }

        /// <summary>
        /// 订单创建日期
        /// </summary>
        public DateTime? CreateDate { get; set; }

        /// <summary>
        /// 订单创建结束日期
        /// </summary>
        public DateTime? EndDate { get; set; }

        public virtual long? TenantId { get; set; }

        /// <summary>
        /// 仅正式订单
        /// </summary>
        public bool NotTest { get; set; }
    }

    public class GetOrderStatsInput
    {
        ///// <summary>
        ///// 营销商品名称
        ///// </summary>
        //[SugarColumn(Length = 100, IsNullable = true)]
        //public string GoodsName { get; set; }

        /// <summary>
        /// 基础商品ID
        /// </summary>
        public List<string> BaseGoodsIds { get; set; }

        ///// <summary>
        ///// 业务用户名称
        ///// </summary>
        //[SugarColumn(Length = 50, IsNullable = true)]
        //public string UserName { get; set; }

        ///// <summary>
        ///// 学员手机号
        ///// </summary>
        //[SugarColumn(Length = 15, IsNullable = true)]
        //public string UserPhone { get; set; }

        /// <summary>
        /// 状态（0:待支付 1:成功 2:失败 3:退款中 4:已退款 5:取消订单）
        /// </summary>
        public int? Status { get; set; }

        ///// <summary>
        ///// 退款状态（1:待退款 2:已退款 3:退款失败 4:取消退款 5:退款中）
        ///// </summary>
        //[SugarColumn(IsNullable = true)]
        //public int? RefundStatus { get; set; }

        ///// <summary>
        ///// 支付渠道（W06:微信小程序支付 H01:H5支付）
        ///// </summary>
        //[SugarColumn(Length = 10, IsNullable = true)]
        //public string PayChannel { get; set; }

        ///// <summary>
        ///// 支付时间
        ///// </summary>
        //[SugarColumn(IsNullable = true)]
        //public DateTime? PayTime { get; set; }

        ///// <summary>
        ///// 备注
        ///// </summary>
        //[SugarColumn(Length = 500, IsNullable = true)]
        //public string Remark { get; set; }

        ///// <summary>
        ///// 订单来源 APP：APP H5：H5
        ///// </summary>
        //public string CredentialSource { get; set; }

        /// <summary>
        /// 订单创建日期
        /// </summary>
        public DateTime? CreateDate { get; set; }

        /// <summary>
        /// 订单创建结束日期
        /// </summary>
        public DateTime? EndDate { get; set; }

        public List<long> TenantIds { get; set; }

        /// <summary>
        /// 仅正式订单
        /// </summary>
        public bool NotTest { get; set; }
    }

    public class OrderOutput
    {
        public string Id { get; set; }
        public string OrderNo { get; set; }
        public string ChannelId { get; set; }
        public string ChannelName { get; set; }
        public string ProductId { get; set; }
        public string ProductName { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
        public decimal OrderAmount { get; set; }
        public decimal PayAmount { get; set; }
        public OrderStatusEnum OrderStatus { get; set; }
        public string OrderStatusText { get; set; }
        public PayTypeEnum PayType { get; set; }
        public string PayTypeText { get; set; }
        public DateTime? PayTime { get; set; }
        public string Remark { get; set; }
        public DateTime? CreatedTime { get; set; }
        public DateTime? UpdatedTime { get; set; }
    }

    public class AddOrderInput
    {
        /// <summary>
        /// 营销商品ID，原字段GoodsPublish
        /// </summary>
        [SugarColumn(Length = 50, IsNullable = true)]
        public string GoodsId { get; set; }

        ///// <summary>
        ///// 营销商品名称，原字段GoodsPublishName
        ///// </summary>
        //[SugarColumn(Length = 100, IsNullable = true)]
        //public string GoodsName { get; set; }

        ///// <summary>
        ///// 业务用户名称
        ///// </summary>
        //[SugarColumn(Length = 50, IsNullable = true)]
        //public string UserName { get; set; }

        ///// <summary>
        ///// 业务用户扩展
        ///// </summary>
        //[SugarColumn(Length = 500, IsNullable = true)]
        //public string UserBusiness { get; set; }

        ///// <summary>
        ///// 学员手机号
        ///// </summary>
        //[SugarColumn(Length = 15, IsNullable = true)]
        //public string UserPhone { get; set; }

        ///// <summary>
        ///// 应付金额（单位：分）
        ///// </summary>
        //public int Amount { get; set; }

        ///// <summary>
        ///// 状态（0:待支付 1:成功 2:失败 3:退款中 4:已退款 5:取消订单）
        ///// </summary>
        //[SugarColumn(IsNullable = true)]
        //public int Status { get; set; }

        ///// <summary>
        ///// 实付金额（单位：分）
        ///// </summary>
        //public int PayAmount { get; set; }

        /// <summary>
        /// 支付渠道（W06:微信小程序支付 H01:H5支付）
        /// </summary>
        [SugarColumn(Length = 10, IsNullable = true)]
        public string PayChannel { get; set; }

        ///// <summary>
        ///// 支付时间
        ///// </summary>
        //[SugarColumn(IsNullable = true)]
        //public DateTime? PayTime { get; set; }

        ///// <summary>
        ///// 备注
        ///// </summary>
        //[SugarColumn(Length = 500, IsNullable = true)]
        //public string Remark { get; set; }

        /// <summary>
        /// 订单来源 APP：APP H5：H5
        /// </summary>
        [SugarColumn(Length = 10, IsNullable = true)]
        public string CredentialSource { get; set; }

        ///// <summary>
        ///// 发起支付流水号
        ///// </summary>
        //[SugarColumn(Length = 50, IsNullable = true)]
        //public string PayApplySerial { get; set; }
    }

    public class DeleteOrderInput
    {
        public string Id { get; set; }
    }

    public class UpdateOrderInput
    {
        public string Id { get; set; }
        public string OrderNo { get; set; }
        public string ChannelId { get; set; }
        public string ChannelName { get; set; }
        public string ProductId { get; set; }
        public string ProductName { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
        public decimal OrderAmount { get; set; }
        public decimal PayAmount { get; set; }
        public OrderStatusEnum OrderStatus { get; set; }
        public PayTypeEnum PayType { get; set; }
        public DateTime? PayTime { get; set; }
        public string Remark { get; set; }
    }

    /// <summary>
    /// 支付回调通知数据模型
    /// </summary>
    public class PaymentCallbackModel
    {
        /// <summary>
        /// 支付订单ID
        /// </summary>
        public string OrderId { get; set; }

        /// <summary>
        /// 营销商品ID
        /// </summary>
        public string Goods { get; set; }

        /// <summary>
        /// 状态（成功：SUCCESS）
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// 金额（单位：分）
        /// </summary>
        public long Amount { get; set; }

        /// <summary>
        /// 结果（1.成功）
        /// </summary>
        public int Result { get; set; }

        /// <summary>
        /// 附加数据（业务回调地址通知中原样返回，可作为自定义参数使用）
        /// </summary>
        public string AttachData { get; set; }

        /// <summary>
        /// 支付方式（W06：微信小程序支付；H01：H5支付）
        /// </summary>
        public string PayType { get; set; }
    }
}
