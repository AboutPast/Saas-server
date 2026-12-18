using SqlSugar;
using System;
using System.Linq;
using System.Text;

namespace Models
{
    ///<summary>
    ///预约取消原因表
    ///</summary>
    [SugarTable("cancellation_appointment", "预约取消原因表")]
    public partial class CancellationAppointment
    {
        /// <summary>
        /// Id
        /// </summary>           
        [SugarColumn(IsPrimaryKey = true)]
        public long Id { get; set; }

        /// <summary>
        /// Id
        /// </summary>           
        public long AppointmentId { get; set; }

        /// <summary>
        /// 取消原因
        /// </summary>           
        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Cause { get; set; }
    }
}