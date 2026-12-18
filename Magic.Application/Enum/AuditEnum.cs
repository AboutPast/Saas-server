using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Enum
{
    public enum AuditEnum
    {
        [Description("未通过")]
        未通过 = 0,
        [Description("通过")]
        通过 = 1,
    }

    public enum ExamAuditEnum
    {
        [Description("未审核")]
        未审核 = 0,
        [Description("已审核")]
        已审核 = 1,
    }
}

