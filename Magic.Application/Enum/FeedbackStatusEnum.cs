using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Enum
{
    public enum FeedbackStatusEnum
    {
        [Description("待处理")]
        待处理 = 0,
        [Description("已处理")]
        已处理 = 1
    }
}
