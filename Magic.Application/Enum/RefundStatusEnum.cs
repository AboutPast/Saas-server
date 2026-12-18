using System.ComponentModel;

namespace Magic.Application.Enum
{
    /// <summary>
    /// 退款状态枚举（0-待审核/1-审核通过/2-审核拒绝/3-已退款/4-退款失败）
    /// </summary>
    public enum RefundStatusEnum
    {
        [Description("待审核")]
        待审核 = 0,
        [Description("审核通过")]
        审核通过 = 1,
        [Description("审核拒绝")]
        审核拒绝 = 2,
        [Description("已退款")]
        已退款 = 3,
        [Description("退款失败")]
        退款失败 = 4
    }

    /// <summary>
    /// 退款类型枚举（0-全额退款/1-部分退款）
    /// </summary>
    public enum RefundTypeEnum
    {
        [Description("全额退款")]
        全额退款 = 0,
        [Description("部分退款")]
        部分退款 = 1
    }
}
