using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Enum
{
    public enum ReconciliationStatusEnum
    {
        [Description("未对账")]
        未对账 = 0,
        [Description("已对账")]
        已对账 = 1,
    }
}
