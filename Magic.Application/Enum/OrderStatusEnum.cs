using System.ComponentModel;

namespace Magic.Application.Enum
{
    /// <summary>
    /// 订单状态枚举（0-待支付/1-已支付/2-已完成/3-已取消/4-已退款）
    /// </summary>
    public enum OrderStatusEnum
    {
        [Description("待支付")]
        待支付 = 0,
        [Description("已支付")]
        已支付 = 1,
        [Description("已完成")]
        已完成 = 2,
        [Description("已取消")]
        已取消 = 3,
        [Description("已退款")]
        已退款 = 4
    }

    /// <summary>
    /// 支付方式枚举（0-微信/1-支付宝/2-银行卡/3-现金）
    /// </summary>
    public enum PayTypeEnum
    {
        [Description("微信")]
        微信 = 0,
        [Description("支付宝")]
        支付宝 = 1,
        [Description("银行卡")]
        银行卡 = 2,
        [Description("现金")]
        现金 = 3
    }
}
