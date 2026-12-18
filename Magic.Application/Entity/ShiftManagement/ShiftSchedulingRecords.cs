using SqlSugar;
using System;

namespace Magic.Application.Entity.ShiftManagement
{
    ///<summary>
    ///排班记录表
    ///</summary>

    [SugarTable("shift_scheduling_records", "排班记录表")]
    public class ShiftSchedulingRecords  : DEntityDataTenant<long>
    {
        /// <summary>
        /// 车俩Id
        /// </summary>
        public long Car_Id { get; set; }

        /// <summary>
        /// 教练id
        /// </summary>           
        public long Coach_Id { get; set; }

    }
}
