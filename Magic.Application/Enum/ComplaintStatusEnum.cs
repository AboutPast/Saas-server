using System.ComponentModel;

namespace Magic.Application.Enum
{
    /// <summary>
    /// 投诉处理状态
    /// </summary>
    public enum ComplaintStatusEnum
    {
        [Description("待处理")]
        Pending = 0,
        [Description("处理中")]
        Processing = 1,
        [Description("已处理")]
        Completed = 2,
        [Description("已关闭")]
        Closed = 3
    }
}
