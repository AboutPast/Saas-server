using SqlSugar;
using System;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Magic.Application.Entity.Prebook
{
    ///<summary>
    ///预约时间段主表
    ///</summary>
    [SugarTable("pre_timeplan", "预约时间段主表")]
    public class PrebookTimeplan : DEntityDataTenant<long>
    {

        /// <summary>
        /// 时间段名称
        /// </summary>           
        [SugarColumn(Length = 50, IsNullable = true)]
        public string Name { get; set; }

        /// <summary>
        /// 状态
        /// </summary>           
        public int Status { get; set; }
    }
}