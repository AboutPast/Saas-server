using System.ComponentModel;

namespace Magic.Application.Enum
{
    public enum ChannelTypeEnum
    {
        [Description("线上")]
        Online = 0,
        [Description("线下")]
        Offline = 1,
        [Description("微信")]
        Wechat = 2,
        [Description("App")]
        App = 3,
        [Description("第三方")]
        ThirdParty = 4
    }
}
