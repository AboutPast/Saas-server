using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Enum
{
    public enum AllocateSettingState
    {
        [Description("报名")]
        报名 = 0,
        [Description("科一合格")]
        科一合格 = 1,
        [Description("科二合格")]
        科二合格 = 2,
        [Description("科二模拟器通关")]
        科二模拟器通关 = 3,
        [Description("科三模拟器通关")]
        科三模拟器通关 = 4,
    }
}

