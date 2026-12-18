using SqlSugar;
using System;
using System.Linq;
using System.Text;

namespace Magic.Application.Entity.ShiftManagement
{
    ///<summary>
    ///上车街镇表
    ///</summary>
    [SugarTable("shift_street_town", "上车街镇表")]
    public partial class ShiftStreetTown  : DEntityDataTenant<long>
    {
        /// <summary>
        /// 街镇名
        /// </summary>           
        [SugarColumn(Length = 20, IsNullable = true)]
        public string Name { get; set; }

        /// <summary>
        /// 状态
        /// </summary>           
        public int Status { get; set; }    
    }
}