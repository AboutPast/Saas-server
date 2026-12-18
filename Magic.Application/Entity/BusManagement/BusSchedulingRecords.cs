using SqlSugar;
using System;
using System.Linq;
using System.Text;

namespace Magic.Application.Entity.BusManagement
{
    ///<summary>
    ///大巴排班表
    ///</summary>
    [SugarTable("bus_scheduling_records", "大巴排班表")]
    public partial class BusSchedulingRecords  : DEntityDataTenant<long>
    {
        /// <summary>
        /// 教练id
        /// </summary>           
        public long Coach_Id { get; set; }

        /// <summary>
        /// 车id
        /// </summary>           
        public long Car_Id { get; set; }

        /// <summary>
        /// 大巴规则id
        /// </summary>           
        public long Rules_Id { get; set; }

        /// <summary>
        /// 大巴路线Id
        /// </summary>           
        public long Routes_Id { get; set; }

        /// <summary>
        /// 状态
        /// </summary>           
        public int Status { get; set; }

    }
}
