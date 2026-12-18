using System.ComponentModel;

namespace Magic.Application.Enum
{
    /// <summary>
    /// 使用状态枚举（0-未使用/1-已使用/2-停止使用）
    /// </summary>
    public enum UsageStatusEnum
    {
        [Description("未使用")]
        未使用 = 0,
        [Description("已使用")]
        已使用 = 1,
        [Description("停止使用")]
        停止使用 = 2
    }
}
