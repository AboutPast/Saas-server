using System.ComponentModel;

namespace Magic.Application.Enum
{
    public enum OpenStatusEnum
    {
        [Description("已开通")]
        Opened = 0,

        [Description("已关闭")]
        Closed = 1
    }
}
