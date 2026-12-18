using Magic.Core.Entity;
using SqlSugar;
using System;
using System.Linq;
using System.Text;

namespace Magic.Application.Entity.BusManagement
{
    ///<summary>
    ///大巴停靠表
    ///</summary>
    [SugarTable("bus_stops", "大巴停靠表")]
    public partial class BusStops  : DEntityDataTenant<long>
    {

        /// <summary>
        /// 大巴路线Id
        /// </summary>           
        public long Routes_Id { get; set; }

        /// <summary>
        /// 停靠时间
        /// </summary>           
        public DateTime StopTime { get; set; }

        /// <summary>
        /// 停靠地点
        /// </summary>           
        [SugarColumn(Length = 50, IsNullable = true)]
        public string Stop { get; set; }
    }
}