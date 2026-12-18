using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Magic.Application.Entity.DrivingEncyclopedia
{
    ///<summary>
    ///驾校百科表
    ///</summary>
    [SugarTable("driving_encyclopedia", "驾校百科表")]
    public partial class DrivingEncyclopedia  : DEntityDataTenant<long>
    {

        /// <summary>
        /// 父Id
        /// </summary>           
        public long Pid { get; set; }

        /// <summary>
        /// 父Ids
        /// </summary>           
        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Pids { get; set; }

        /// <summary>
        /// 名称
        /// </summary>           
        [SugarColumn(Length = 500, IsNullable = true)]
        public string Name { get; set; }

        /// <summary>
        /// 类型
        /// </summary>           
        public int Type { get; set; }

        /// <summary>
        /// 答案
        /// </summary>           
        [SugarColumn(ColumnDataType = "mediumtext", IsNullable = true)]
        public string Answer { get; set; }

        /// <summary>
        /// 状态
        /// </summary>           
        public int Status { get; set; }

        [SugarColumn(IsIgnore = true)]
        public List<DrivingEncyclopedia> Children { get; set; }
    }
}