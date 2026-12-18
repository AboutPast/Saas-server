using System.ComponentModel;

namespace Magic.Application.Enum
{
    public enum QuotaTypeEnum
    {
        [Description("日配额")]
        Daily = 0,
        [Description("周配额")]
        Weekly = 1,
        [Description("月配额")]
        Monthly = 2,
        [Description("年配额")]
        Yearly = 3
    }
}
