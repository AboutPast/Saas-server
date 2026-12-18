using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Enum
{
    public enum StudentSourceTypeEnum
    {
        [Description("非转入")]
        非转入 = 0,
        [Description("转入考科二和科三和科四")]
        转入考科二和科三和科四 = 1,
        [Description("转入考科二和科四")]
        转入考科二和科四 = 2,
        [Description("转入考科三和科四")]
        转入考科三和科四 = 3,
        [Description("科四转入")]
        科四转入 = 4,
        [Description("插班生")]
        插班生 = 5,
    }
}
