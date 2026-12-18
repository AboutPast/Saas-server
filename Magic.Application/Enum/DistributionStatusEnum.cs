using System.ComponentModel;

namespace Magic.Application.Enum
{
    /// <summary>
    /// 分账状态枚举（0-待分账/1-分账中/2-分账成功/3-分账失败/4-已撤销）
    /// </summary>
    public enum DistributionStatusEnum
    {
        [Description("待分账")]
        待分账 = 0,
        [Description("分账中")]
        分账中 = 1,
        [Description("分账成功")]
        分账成功 = 2,
        [Description("分账失败")]
        分账失败 = 3,
        [Description("已撤销")]
        已撤销 = 4
    }

    /// <summary>
    /// 分账类型枚举（0-自动分账/1-手动分账）
    /// </summary>
    public enum DistributionTypeEnum
    {
        [Description("自动分账")]
        自动分账 = 0,
        [Description("手动分账")]
        手动分账 = 1
    }
}
