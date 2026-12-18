using SqlSugar;
using System;
using System.Linq;
using System.Text;

namespace Magic.Application.Entity.FinancesManagement
{
    ///<summary>
    ///学费款项表
    ///</summary>
    [SugarTable("finances_tuitions", "学费款项表")]
    public class FinancesTuitions
    {
        /// <summary>
        /// Id
        /// </summary>   
        [SugarColumn(IsPrimaryKey = true)]
        public long Id { get; set; }

        /// <summary>
        /// 班型Id
        /// </summary>           
        public long ClassConfigurationId { get; set; }

        /// <summary>
        /// 款项Id
        /// </summary>           
        public long FinancesAllocationId { get; set; }

        /// <summary>
        /// 优惠
        /// </summary>           
        [SugarColumn(ColumnDataType = "decimal(10,2)")]
        public decimal? Preferential { get; set; }
    }
}