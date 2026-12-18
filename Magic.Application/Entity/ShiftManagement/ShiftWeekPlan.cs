using SqlSugar;
using System;
using System.Linq;
using System.Text;

namespace Magic.Application.Entity.ShiftManagement
{
    ///<summary>
    ///班次星期表
    ///</summary>
    [SugarTable("shift_weekplan", "班次星期表")]
    public partial class ShiftWeekPlan
    {
        /// <summary>
        /// Id
        /// </summary>           
        [SugarColumn(IsPrimaryKey = true)]
        public long Id { get; set; }

        /// <summary>
        /// 班次表id
        /// </summary>           
        public long Management_Id { get; set; }

        /// <summary>
        /// 星期名称
        /// </summary>           
        [SugarColumn(Length = 20, IsNullable = true)]
        public string Name { get; set; }

        /// <summary>
        /// 状态
        /// </summary> 
        [SugarColumn(ColumnName = "Status")]
        public int WeekPlanStatus { get; set; }
    }
}