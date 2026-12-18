using MiniExcelLibs.Attributes;
using SqlSugar;

namespace Magic.Application.Entity.FinancesManagement
{
    ///<summary>
    ///款项配置表
    ///</summary>
    [SugarTable("finances_allocation", "款项配置表")]
    public class FinancesAllocation  : DEntityDataTenant<long>
    {
        /// <summary>
        /// 款项分类
        /// </summary>           
        [SugarColumn(Length = 20, IsNullable = true)]
        public string FinancesClassification { get; set; }

        /// <summary>
        /// 款项类型
        /// </summary>           
        [SugarColumn(Length = 20, IsNullable = true)]
        public string FinancesType { get; set; }

        /// <summary>
        /// 款项名称
        /// </summary>           
        [SugarColumn(Length = 20, IsNullable = true)]
        public string PaymentName { get; set; }

        /// <summary>
        /// 款项用途
        /// </summary>           
        [SugarColumn(Length = 20, IsNullable = true)]
        public string FundsUse { get; set; }

        /// <summary>
        /// 收费标准
        /// </summary>           
        public decimal Charges { get; set; }

        /// <summary>
        /// 是否可优惠
        /// </summary>           
        public bool IsDiscountedAvailability { get; set; }

        /// <summary>
        /// 备注
        /// </summary>           
        [SugarColumn(Length = 20, IsNullable = true)]
        public string Remark { get; set; }

        /// <summary>
        /// 状态
        /// </summary>           
        public bool Status { get; set; }

    }
}
