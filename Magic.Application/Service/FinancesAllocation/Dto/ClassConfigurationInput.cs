using Magic.Core;
using System.Collections.Generic;

namespace Magic.Application.Service.ClassConfiguration.Dto
{
    public class ClassConfigurationInput
    {
        /// <summary>
        /// 名称
        /// </summary>           
        public string Name { get; set; }

        /// <summary>
        /// 车型
        /// </summary>           
        public string Models { get; set; }

        /// <summary>
        /// 学费款项
        /// </summary>           
        public virtual List<FinancesAllocationOutput> FinancesTuition { get; set; }

        /// <summary>
        /// 学费标准
        /// </summary>           
        public decimal TuitionStandards { get; set; }

        /// <summary>
        /// 状态
        /// </summary>           
        public bool Status { get; set; }
    }

    public class AddClassConfigurationInput : ClassConfigurationInput
    {

    }

    public class DeleteClassConfigurationInput
    {
        public long Id { get; set; }
    }

    public class GetClassConfigurationInput : PageInputBase
    {
        /// <summary>
        /// 名称
        /// </summary>           
        public string Name { get; set; }
    }

    public class GetClassConfigurationOutout : ClassConfigurationInput
    {
        public long Id { get; set; }
    }

    public class DetailOutput : ClassConfigurationInput
    {
        public long Id { get; set; }
        public List<FinancesAllocationOutput> FinancesAllocations { set; get; } = new List<FinancesAllocationOutput>();
    }
    public class FinancesAllocationOutput
    {
        public long Id { set; get; }
        public string PaymentName { get; set; }
        public decimal Charges { get; set; }
        public decimal? Preferential { get; set; }
        public bool IsDiscountedAvailability { get; set; }
    }

    public class ClassConfigurationDetailInput
    {
        public long Id { get; set; }
    }

    public class UpdateClassConfigurationInput : ClassConfigurationInput
    {
        public long Id { get; set; }
    }

    public class UpdateClassStatusInput
    {
        public long Id { get; set; }
        public bool Status { get; set; }
    }
}
