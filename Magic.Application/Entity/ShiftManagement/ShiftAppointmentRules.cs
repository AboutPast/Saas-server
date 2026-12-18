using SqlSugar;
using System;
using System.Linq;
using System.Text;

namespace Magic.Application.Entity.ShiftManagement
{
    ///<summary>
    ///预约规则表
    ///</summary>
    [SugarTable("shift_appointment_rules", "预约规则表")]
    public partial class ShiftAppointmentRules  : DEntityDataTenant<long>
    {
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
        /// 可预约天数
        /// </summary>           
        public int DayAppointmentNumber { get; set; }

        /// <summary>
        /// 状态
        /// </summary>           
        public int Status { get; set; }
    }
}
