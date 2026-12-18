using System.ComponentModel;

namespace Magic.Application.Enum
{
    public enum UsageTypeEnum
    {
        [Description("新增")]
        Add = 0,

        [Description("核销")]
        Verify = 1,

        [Description("退回")]
        Return = 2
    }
}
