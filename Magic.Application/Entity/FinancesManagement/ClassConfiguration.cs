using MiniExcelLibs.Attributes;
using SqlSugar;

namespace Magic.Application.Entity.FinancesManagement
{
    ///<summary>
    ///班型配置表
    ///</summary>
    [SugarTable("finances_classconfiguration", "班型配置表")]
    public class ClassConfiguration  : DEntityDataTenant<long>
    {

        /// <summary>
        /// 名称
        /// </summary>           
        [SugarColumn(Length = 20, IsNullable = true)]
        public string Name { get; set; }

        /// <summary>
        /// 车型
        /// </summary>           
        [SugarColumn(Length = 200, IsNullable = true)]
        public string Models { get; set; }

        /// <summary>
        /// 学费标准
        /// </summary>           
        [SugarColumn(ColumnDataType = "decimal(10,2)")]
        public decimal TuitionStandards { get; set; }

        /// <summary>
        /// 状态
        /// </summary>           
        public bool Status { get; set; }
    }
}
