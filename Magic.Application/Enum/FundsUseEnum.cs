using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Enum
{
    public enum FundsUseEnum
    {
        [Description("收入")]
        收入 = 0,
        [Description("支出")]
        支出 = 1,
        [Description("退费")]
        退费 = 2,
    }
}
