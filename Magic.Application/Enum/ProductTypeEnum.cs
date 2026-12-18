using System.ComponentModel;

namespace Magic.Application.Enum
{
    public enum ProductTypeEnum
    {
        [Description("无限制")]
        Permanent = 1,
        [Description("次数")]
        Times = 2,
        [Description("分钟")]
        Duration = 3
    }
}