using Magic.Application.Enum;
using MiniExcelLibs.Attributes;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using static Magic.Core.Extensions;

namespace Magic.Application.Service.FinancesAllocation.Dto
{
    public class FinancialDetailsInput
    {
        /// <summary>
        /// 收支Id
        /// </summary>           
        public long IncomeExpenditureId { get; set; }

        /// <summary>
        /// 款项Id
        /// </summary>           
        public long FinancesAllocationId { get; set; }

        /// <summary>
        /// 款项用途
        /// </summary>           
        public string FundsUse { get; set; }

        /// <summary>
        /// 款项
        /// </summary>           
        public string PaymentName { get; set; }

        /// <summary>
        /// 收费标准
        /// </summary>           
        public decimal Charges { get; set; }

        /// <summary>
        /// 优惠
        /// </summary>           
        public decimal? Preferential { get; set; }

        /// <summary>
        /// 应收
        /// </summary>           
        public decimal? Receivables { get; set; }

        /// <summary>
        /// 实收
        /// </summary>           
        public decimal? PaidBy { get; set; }

        /// <summary>
        /// 欠费
        /// </summary>           
        public decimal? AmountOwing { get; set; }

        /// <summary>
        /// 支出
        /// </summary>           
        public decimal? Expenditures { get; set; }

        /// <summary>
        /// 退款
        /// </summary>           
        public decimal? Refund { get; set; }

        /// <summary>
        /// 缴费时间
        /// </summary>           
        public DateTime? PaymentTime { get; set; }

        /// <summary>
        /// 备注
        /// </summary>           
        public string Remark { get; set; }

        /// <summary>
        /// 经办人
        /// </summary>           
        public string Agent { get; set; }

        /// <summary>
        /// 对账状态
        /// </summary>           
        public ReconciliationStatusEnum ReconciliationStatus { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>           
        public string PaymentMethod { get; set; }

        /// <summary>
        /// 系统参考号
        /// </summary>           
        public long? SystemReferenceNumber { get; set; }

        /// <summary>
        /// 缴费点
        /// </summary>           
        public string PayPoint { get; set; }
    }

    public class AddFinancialDetailsInput
    {

        /// <summary>
        /// 学生id
        /// </summary>           
        public long StudentId { get; set; }

        /// <summary>
        /// 缴费状态
        /// </summary>           
        public int PaymentStatus { get; set; }

        /// <summary>
        /// 收支Id
        /// </summary>           
        public long IncomeExpenditureId { get; set; }

        public List<FinancialDetailsInput> FinancialDetails { get; set; }
    }

    public class DeleteFinancialDetailsInput
    {
        public long Id { get; set; }
        public string DeleteReason { get; set; }
    }

    public class GetFinancialDetailsInput
    {
        public long IncomeExpenditureId { get; set; }
    }

    public class GetFinancialDetailsOutput : FinancialDetailsInput
    {
        public long Id { get; set; }

        /// <summary>
        /// 财务票号
        /// </summary>           
        public string FinancialSymbol { get; set; }
    }

    public class FinancialSummaryInput
    {
        public long? IncomeExpenditureId { get; set; }
        public DateTime? StartDatetime { get; set; }
        public DateTime? EndDatetime { get; set; }
        public ReconciliationStatusEnum? reconciliationStatus { get; set; }
        public string QueryStudent { get; set; }
        public string PayPoint { get; set; }
    }

    public class FinancialSummaryOutput
    {
        public decimal PaidBy { get; set; }
        public decimal AmountOwing { get; set; }
        public decimal Expenditures { get; set; }
        public decimal Refund { get; set; }
        public decimal? Surplus { get; set; }
    }

    public class GetClassFinancesInput
    {
        /// <summary>
        /// 班型Id
        /// </summary>
        public long ClassId { get; set; }
    }

    public class GetClassFinancesOutput
    {
        /// <summary>
        /// 款项用途
        /// </summary>           
        public string FundsUse { get; set; }

        /// <summary>
        /// 款项
        /// </summary>           
        public string PaymentName { get; set; }

        /// <summary>
        /// 款项Id
        /// </summary>           
        public long FinancesAllocationId { get; set; }

        /// <summary>
        /// 收费标准
        /// </summary>           
        public decimal Charges { get; set; }

        /// <summary>
        /// 是否可优惠
        /// </summary>           
        public bool IsDiscountedAvailability { get; set; }

        /// <summary>
        /// 优惠
        /// </summary>           
        public decimal? Preferential { get; set; }

        /// <summary>
        /// 备注
        /// </summary>           
        public string Remark { get; set; }

    }

    public class AmountOwingListInput
    {
        public long IncomeExpenditureId { get; set; }
    }

    public class AmountOwingListOutput
    {
        public long Id { get; set; }
        /// <summary>
        /// 收支Id
        /// </summary>           
        public long IncomeExpenditureId { get; set; }

        /// <summary>
        /// 款项Id
        /// </summary>           
        public long FinancesAllocationId { get; set; }

        /// <summary>
        /// 款项
        /// </summary>           
        public string PaymentName { get; set; }

        /// <summary>
        /// 欠费
        /// </summary>           
        public decimal? AmountOwing { get; set; }
    }

    public class ReconciliationInput
    {
        /// <summary>
        /// 财务票号
        /// </summary>
        public List<string> FinancialSymbol { get; set; }
    }

    public class SupplementaryPayment : FinancialDetailsInput
    {
        public long Id { get; set; }
    }

    public class SupplementaryPaymentInput
    {
        public long IncomeExpenditureId { get; set; }
        public List<SupplementaryPayment> FinancialDetails { get; set; }
    }

    public class CountReconciliationInput
    {
        public DateTime? StartDatetime { get; set; }
        public DateTime? EndDatetime { get; set; }
        public string QueryStudent { get; set; }
        public string PayPoint { get; set; }
    }
}
