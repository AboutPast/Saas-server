using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Enum
{
    public enum PersonTypeEnum
    {
        [Description("游客")]
        游客 = 0,
        [Description("学员")]
        学员 = 1,
        [Description("教练")]
        教练 = 2
    }
}
