using System.ComponentModel;

namespace Magic.Application.Enum
{
    public enum ProductUnitEnum
    {
        [Description("分钟")]
        Minute = 0,
        [Description("次")]
        Times = 1,
        [Description("项目次")]
        Item = 2
    }
}
