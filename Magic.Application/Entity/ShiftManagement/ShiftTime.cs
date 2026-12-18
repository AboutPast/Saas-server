using SqlSugar;
using System;

namespace Magic.Application.Entity.ShiftManagement
{
    ///<summary>
    ///排班时间表
    ///</summary>
    [SugarTable("shift_time", "排班时间表")]
    public class ShiftTime
    {
        /// <summary>
        /// id
        /// </summary> 
        [SugarColumn(IsPrimaryKey = true)]
        public long Id { get; set; }
        /// <summary>
        /// 班次星期表id
        /// </summary>           
        public long WeekPlan_Id { get; set; }

        /// <summary>
        /// 时间段开始时间
        /// </summary>           
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 提前预约时间
        /// </summary>           
        public float CanAppointmentTime { get; set; }

    }
}
