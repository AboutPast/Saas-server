using Magic.Core;
using MiniExcelLibs.Attributes;

namespace Magic.Application.Service.FinancesAllocation.Dto
{
    public class FinancesAllocationInput
    {
        /// <summary>
        /// 款项分类
        /// </summary>           
        public string FinancesClassification { get; set; }

        /// <summary>
        /// 款项类型
        /// </summary>           
        public string FinancesType { get; set; }

        /// <summary>
        /// 款项名称
        /// </summary>           
        public string PaymentName { get; set; }

        /// <summary>
        /// 款项用途
        /// </summary>           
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
        public string Remark { get; set; }

        /// <summary>
        /// 状态
        /// </summary>           
        public bool Status { get; set; }
    }

    public class AddFinancesAllocationInput : FinancesAllocationInput
    {

    }

    public class DeleteFinancesAllocationInput
    {
        /// <summary>
        /// 款项配置Id
        /// </summary>
        public long Id { get; set; }
    }

    public class GetFinancesAllocationInput : PageInputBase
    {
        /// <summary>
        /// 款项分类
        /// </summary>           
        public string PaymentsClassification { get; set; }

        /// <summary>
        /// 款项类型
        /// </summary>           
        public string FinancesType { get; set; }

        /// <summary>
        /// 款项名称
        /// </summary>           
        public string PaymentName { get; set; }

        /// <summary>
        /// 款项用途
        /// </summary>           
        public string FundsUse { get; set; }
    }

    public class GetFinancesAllocationOutput : FinancesAllocationInput
    {
        /// <summary>
        /// 款项配置Id
        /// </summary>
        public long Id { get; set; }
    }

    public class FinancesAllocationDetailInput : DeleteFinancesAllocationInput
    {

    }

    public class FinancesAllocationDetailOutput : GetFinancesAllocationOutput
    {

    }

    public class UpdateFinancesAllocationInput : GetFinancesAllocationOutput
    {

    }
}
