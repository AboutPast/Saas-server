using Magic.Application.Entity.BusManagement;
using Magic.Core;
using System;

namespace Magic.Application.Service.BusManagement.Dto
{
    public class RepeatType
    {
        /// <summary>
        /// 名称
        /// </summary>   
        public string RepeatTypeName { get; set; }

        /// <summary>
        /// 周一
        /// </summary>           
        public int Mon { get; set; }

        /// <summary>
        /// 周二
        /// </summary>           
        public int Tue { get; set; }

        /// <summary>
        /// 周三
        /// </summary>           
        public int Wed { get; set; }

        /// <summary>
        /// 周四
        /// </summary>           
        public int Thu { get; set; }

        /// <summary>
        /// 周五
        /// </summary>           
        public int Fri { get; set; }

        /// <summary>
        /// 周六
        /// </summary>           
        public int Sat { get; set; }

        /// <summary>
        /// 周日
        /// </summary>           
        public int Sun { get; set; }
    }

    public class BusRule
    {
        /// <summary>
        /// 名称
        /// </summary>           
        public string Name { get; set; }

        /// <summary>
        /// 规则启用日期
        /// </summary>           
        public DateTime StartDate { get; set; }

        /// <summary>
        /// 是否永久
        /// </summary>           
        public int IsForever { get; set; }

        /// <summary>
        /// 提前预约时间
        /// </summary>           
        public float CanAppointmentTime { get; set; }

        /// <summary>
        /// 取消预约时间
        /// </summary>           
        public float CancelAppointmentTime { get; set; }

        /// <summary>
        /// 爽约次数
        /// </summary>           
        public int NoShowNumber { get; set; }

        /// <summary>
        /// 禁用天数
        /// </summary>           
        public int DisabledNumber { get; set; }

        /// <summary>
        /// 可预约天数
        /// </summary>           
        public int CanAppointmentDate { get; set; }

        /// <summary>
        /// 当天预约次数
        /// </summary>           
        public int DayAppointmentNumber { get; set; }

        /// <summary>
        /// 状态
        /// </summary>           
        public int Status { get; set; }
    }

    public class AddBusRulesInput : BusRule
    {
        public RepeatType RepeatTypes { get; set; }
    }

    public class DeleteBusRulesInput
    {
        /// <summary>
        /// 规则id
        /// </summary>
        public long Id { get; set; }
    }

    public class GetBusRulesInput : PageInputBase
    {
        /// <summary>
        /// 名称
        /// </summary>           
        public string Name { get; set; }

        /// <summary>
        /// 规则启用日期
        /// </summary>           
        public DateTime StartDate { get; set; }
    }

    public class BusRulesDetailInput : DeleteBusRulesInput
    {

    }

    public class BusRulesDetailOutput
    {
        public BusRulesDetail BusRules { get; set; }

        public BusRulesRepeatType RepeatType { get; set; }
    }

    public class BusRulesDetail : BusRule
    {
        /// <summary>
        /// 规则id
        /// </summary>
        public long Id { get; set; }
    }

    public class UpdateBusRulesInput
    {
        public BusRulesDetail BusRule { get; set; }

        public BusRulesRepeatType RepeatType { get; set; }
    }
}
