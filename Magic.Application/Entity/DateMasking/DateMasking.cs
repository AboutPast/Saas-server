using SqlSugar;
using System;
using System.Linq;
using System.Text;

namespace Magic.Application.Entity.DateMasking
{
    ///<summary>
    ///日期屏蔽表
    ///</summary>
    [SugarTable("datemasking", "日期屏蔽表")]
    public partial class DateMasking : Core.Entity.DEntityDataTenant
    {

        /// <summary>
        /// 名称
        ///         /// </summary>           
        public string Name { get; set; }

        /// <summary>
        /// 开始日期
        ///         /// </summary>           
        public DateTime StartDate { get; set; }

        /// <summary>
        /// 结束日期
        ///         /// </summary>           
        public DateTime EndDate { get; set; }

        /// <summary>
        /// 状态
        ///         ///         /// </summary>           
        public int? Status { get; set; }

    }
}
