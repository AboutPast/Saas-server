using System.ComponentModel;

namespace Magic.Application.Enum
{
    public enum GoodsStatusEnum
    {
        [Description("上架")]
        OnShelf = 1,
        [Description("下架")]
        OffShelf = 2
    }
}
