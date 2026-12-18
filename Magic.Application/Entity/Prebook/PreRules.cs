using Magic.Core.Entity;
using SqlSugar;
using System;
using System.Linq;
using System.Text;

namespace Magic.Application.Entity.Prebook
{
    ///<summary>
    ///练车预约规则表
    ///</summary>
    [SugarTable("pre_rules", "练车预约规则表")]
    public partial class PreRules  : DEntityDataTenant<long>
    {
        /// <summary>
        /// 提前开放时间
        /// </summary>           
        public int OpeningDate { get; set; } = 1;

        /// <summary>
        /// 提前预约时间
        /// </summary>           
        public float CanAppointmentTime { get; set; } = 1;

        /// <summary>
        /// 取消预约时间
        /// </summary>           
        public float CancelAppointmentTime { get; set; } = 1;

        /// <summary>
        /// 爽约次数
        /// </summary>           
        public int NoShowNumber { get; set; } = 3;

        /// <summary>
        /// 禁用天数
        /// </summary>           
        public int DisabledNumber { get; set; } = 3;

        /// <summary>
        /// 可预约天数
        /// </summary>           
        public int CanAppointmentDate { get; set; } = 3;

        /// <summary>
        /// 当天预约次数
        /// </summary>           
        public int DayAppointmentNumber { get; set; } = 2;

        /// <summary>
        /// 状态
        /// </summary>           
        public int Status { get; set; } = 1;

    }
}
