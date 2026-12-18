using Magic.Application.Entity.BusManagement;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Magic.Application.Service.Wechat.Dto
{
    public class WechatGetBusInput
    {
        /// <summary>
        /// 预约日期
        /// </summary>   
        [Required]
        public DateTime BusAppointmentDate { get; set; }
    }

    public class WechatGetBusOutput
    {
        public long Rules_Id { get; set; }
        public long BusScheduling_Id { get; set; }
        public long Routes_Id { get; set; }
        public int BusType { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int BusStopsNumber { get; set; }
        public string BusRoutesName { get; set; }
        public string CarNubmer { get; set; }
        public int SeatNumber { get; set; }
        public bool IsOverdue { get; set; }
    }

    public class WechatQueryBusStopsInput
    {
        /// <summary>
        /// 大巴路线Id
        /// </summary>           
        [Required]
        public long Id { get; set; }
    }

    public class WechatQueryBusRulesInput
    {
        /// <summary>
        /// 大巴规则id
        /// </summary>
        [Required]
        public long Id { get; set; }

        /// <summary>
        /// 学生id
        /// </summary>        
        [Required]
        public long Student_Id { get; set; }
    }

    public class WechatQueryBusRulesOutput : RulesOutput
    {
        public float CanAppointmentTime { get; set; }
        public BusRulesRepeatType BusRulesRepeatType { get; set; }
    }

    public class WechatAddBusAppointmentInput
    {
        /// <summary>
        /// 学生id
        /// </summary>           
        public long Student_Id { get; set; }

        /// <summary>
        /// 大巴排班id
        /// </summary>           
        public long BusScheduling_Id { get; set; }

        /// <summary>
        /// 大巴规则id
        /// </summary>           
        public long Rules_Id { get; set; }

        /// <summary>
        /// 预约日期
        /// </summary>           
        public DateTime BusAppointmentDate { get; set; }

        /// <summary>
        /// 停靠点Id
        /// </summary>           
        public long Stop_Id { get; set; }
    }

    public class RulesLimitOutput
    {
        public int CanAppointmentDate { get; set; }
        public float CanAppointmentTime { get; set; }
        public float CancelAppointmentTime { get; set; }
        public long RepeatType_Id { get; set; }
        public int NoShowNumber { get; set; }
        public int DayAppointmentNumber { get; set; }
        public int DisabledNumber { get; set; }
        public List<Limit> Limits { get; set; }
    }

    public class Limit
    {
        public long Id { get; set; }
        public DateTime AppointmentDate { get; set; }
    }

    public class WechatUpdateBusStatusInput
    {
        /// <summary>
        /// 预约表id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 取消原因
        /// </summary>
        public string Cause { get; set; }
    }

    public class WechatBusSigninInput
    {
        /// <summary>
        /// 练车预约表id
        /// </summary>
        [Required]
        public long Id { get; set; }
    }
}
