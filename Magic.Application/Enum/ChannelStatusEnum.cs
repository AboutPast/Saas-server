using System.ComponentModel;

namespace Magic.Application.Enum
{
    public enum ChannelStatusEnum
    {
        [Description("正常")]
        Normal = 0,
        [Description("停运")]
        Disabled = 1
    }
}
