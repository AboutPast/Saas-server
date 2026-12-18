using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Enum
{
    public enum StudentType
    {
        [Description("社会人员")]
        社会人员 = 0,
        [Description("在校学生")]
        在校学生 = 1,
        [Description("插班生")]
        插班生 = 2
    }
    public enum StudentState
    {
        [Description("在训")]
        在训 = 0,
        [Description("毕业")]
        毕业 = 1,
        [Description("停训")]
        停训 = 2,
        [Description("转学")]
        转学 = 3,
        [Description("档案到期")]
        档案到期 = 4,
        [Description("五次不过")]
        五次不过 = 5,
        [Description("退学")]
        退学 = 6
    }
    public enum StudentHeadInfo
    {
        全部 = 0,
        在训 = 1,
        科一 = 2,
        科二 = 3,
        科三 = 4,
        科四 = 5,
        毕业 = 6,
        退学 = 7,
        其他 = 8
    }
}
