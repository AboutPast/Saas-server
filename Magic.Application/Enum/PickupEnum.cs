using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Enum
{
    public enum PickupEnum
    {
        [Description("已取消")]
        Cancel = 0,
        [Description("待接送")]
        Booking = 1,
        [Description("已签到")]
        Finish = 2, 
        [Description("已爽约")]
        NoShow = 3
    }
    public enum CourseEnum
    {
        [Description("已取消")]
        Cancel = 0,
        [Description("已预约")]
        Booking = 1,
        [Description("已签到")]
        Finish = 2,
        [Description("已爽约")]
        NoShow = 3
    }
}
