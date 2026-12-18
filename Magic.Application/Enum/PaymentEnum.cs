using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Enum
{
    public enum PaymentEnum
    {
        [Description("未收齐")]
        未收齐 = 0,
        [Description("收齐")]
        收齐 = 1,
    }

    public enum PaymentStatusEnum
    {
        [Description("未缴费")]
        未缴费 = 0,
        [Description("缴清")]
        缴清 = 1,
        [Description("欠费")]
        欠费 = 2,
    }
}
