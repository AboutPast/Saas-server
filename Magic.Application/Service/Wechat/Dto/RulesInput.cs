using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Service.Wechat.Dto
{
    public class RulesOutput
    {
        /// <summary>
        /// 提前预约天数
        /// </summary>
        public int CanAppointmentDate { get; set; }

        /// <summary>
        /// 提前取消时间
        /// </summary>
        public float CancelAppointmentTime { get; set; }

        /// <summary>
        /// 禁止预约开始日期
        /// </summary>
        public string DisabledDateStart { get; set; }

        /// <summary>
        /// 禁止预约结束日期
        /// </summary>
        public string DisabledDateEnd { get; set; }
    }
}
