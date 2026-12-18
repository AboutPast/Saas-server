using SqlSugar;
using System;
using System.Linq;
using System.Text;

namespace Magic.Application.Entity.ShiftManagement
{
    ///<summary>
    ///上车站点表
    ///</summary>
    [SugarTable("shift_site", "上车站点表")]
    public partial class ShiftSite
    {
        /// <summary>
        /// Id
        /// </summary>           
        [SugarColumn(IsPrimaryKey = true)]
        public long Id { get; set; }

        /// <summary>
        /// 街镇Id
        /// </summary>           
        public long StreetTown_Id { get; set; }

        /// <summary>
        /// 名字
        /// </summary>           
        [SugarColumn(Length = 20, IsNullable = true)]
        public string Name { get; set; }
    }
}