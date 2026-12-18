using Magic.Application.Entity.FinancesManagement;
using Magic.Application.Enum;
using Magic.Core;
using MiniExcelLibs.Attributes;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using static Magic.Core.Extensions;

namespace Magic.Application.Service.FinancesAllocation.Dto
{
    public class FinancesIncomeExpenditureInput
    {
        /// <summary>
        /// 学生id
        /// </summary>           
        public long StudentId { get; set; }

        /// <summary>
        /// 缴费状态
        /// </summary>           
        public PaymentStatusEnum PaymentStatus { get; set; }
    }

    public class getFinancesIncomeExpenditureInput : PageInputBase
    {
        public string QueryStudent { get; set; }
        public string OrgName { get; set; }
        public PaymentStatusEnum? PaymentStatus { get; set; }
        public string ClassName { get; set; }
        public DateTime StartDatetime { get; set; }
        public DateTime EndDatetime { get; set; }
    }

    public class GetFinancesIncomeExpenditureOutput
    {
        [ExcelIgnore]
        public long Id { get; set; }
        [ExcelIgnore]
        public long StudentId { get; set; }
        [ExcelColumnName("姓名")]
        public string Name { get; set; }
        [ExcelColumnName("身份证号")]
        public string CardId { get; set; }
        [ExcelColumnName("报名日期")]
        public DateTime SignDate { get; set; }
        [ExcelColumnName("支付状态")]
        public PaymentStatusEnum PaymentStatus { get; set; }
        [ExcelColumnName("班名")]
        public string ClassName { get; set; }
        [ExcelColumnName("收费标准")]
        public decimal TuitionStandards { get; set; }
        [ExcelColumnName("优惠")]
        public decimal Preferential { get; set; }
        [ExcelColumnName("应收")]
        public decimal Receivables { get; set; }
        [ExcelColumnName("实收")]
        public decimal PaidBy { get; set; }
        [ExcelColumnName("欠费")]
        public decimal AmountOwing { get; set; }
        [ExcelColumnName("支出")]
        public decimal Expenditures { get; set; }
        [ExcelColumnName("退费")]
        public decimal Refund { get; set; }
        [ExcelColumnName("剩余")]
        public decimal? Surplus { get; set; }
        [ExcelColumnName("电话")]
        public string Phone { get; set; }
        [ExcelColumnName("驾校")]
        public string OrgName { get; set; }
    }

    public class ImportIncomeExpenditure : IncomeExpenditureStatementOutput
    {
        public long StudentId { get; set; }
    }

    public class IncomeExpenditureStatementInput : PageInputBase
    {
        public ReconciliationStatusEnum? ReconciliationStatus { get; set; }
        public string QueryStudent { get; set; }
        public string PayPoint { get; set; }
        public string ClassName { get; set; }
        public DateTime StartDatetime { get; set; }
        public DateTime EndDatetime { get; set; }
    }

    public class DeleteInExpRecordsInput : PageInputBase
    {
        public ReconciliationStatusEnum? ReconciliationStatus { get; set; }
        public string QueryStudent { get; set; }
        public string PayPoint { get; set; }
        public DateTime StartDatetime { get; set; }
        public DateTime EndDatetime { get; set; }
    }

    public class IncomeExpenditureStatementOutput : FinancialDetails
    {
        /// <summary>
        /// 姓名
        /// </summary>           
        [ExcelColumnName("姓名")]
        public string Name { get; set; }

        /// <summary>
        /// 身份证号
        /// </summary>           
        [ExcelColumnName("身份证号")]
        public string CardId { get; set; }

        /// <summary>
        /// 款项用途
        /// </summary>           
        [ExcelColumnName("款项用途")]
        public string FundsUse { get; set; }

        /// <summary>
        /// 款项
        /// </summary>           
        [ExcelColumnName("款项")]
        public string PaymentName { get; set; }

        /// <summary>
        /// 收费标准
        /// </summary>           
        [ExcelColumnName("收费标准")]
        public decimal Charges { get; set; }
    }

    public class StatementDetailsInput
    {
        /// <summary>
        /// 财务票号
        /// </summary>           
        public string FinancialSymbol { get; set; }
    }

    public class NotDeleteIncomeExpenditureOutput : IncomeExpenditureStatementOutput
    {
        /// <summary>
        /// 删除理由
        /// </summary> 
        [JsonIgnore]
        [ExcelIgnore]
        public override string DeleteReason { get; set; }
    }

    public class CountReconciliationOutput
    {
        public int Reconciliation { get; set; }
        public int UReconciliation { get; set; }
    }

    public class StatementPrintInput
    {
        public long? IncomeExpenditureId { get; set; }
        public List<string> FinancialSymbol { get; set; }
    }

    public class StatementPrintOutput
    {
        /// <summary>
        /// 姓名
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 身份证
        /// </summary>
        public string CardId { get; set; }

        /// <summary>
        /// 财务票号
        /// </summary>           
        public string FinancialSymbol { get; set; }

        public List<PaymentList> Table { get; set; }

        /// <summary>
        /// 缴费时间
        /// </summary>           
        [JsonConverter(typeof(DateOnlyConverter))]
        public DateTime? PaymentTime { get; set; }

        /// <summary>
        /// 经办人
        /// </summary>           
        public string Agent { get; set; }

        /// <summary>
        /// 缴费点
        /// </summary>           
        public string PayPoint { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>           
        public string PaymentMethod { get; set; }

        /// <summary>
        /// 合计大写
        /// </summary>
        public string TotalCapital { get; set; }

        /// <summary>
        /// 合计
        /// </summary>
        public decimal Total { get; set; }
    }

    public class PaymentList
    {
        /// <summary>
        /// 款项项目
        /// </summary>           
        public string PaymentName { get; set; }

        /// <summary>
        /// 金额
        /// </summary>           
        public decimal? Money { get; set; }

        /// <summary>
        /// 备注
        /// </summary>           
        public string Remark { get; set; }
    }

    public class Paymentdata
    {
        public List<PaymentList> PaymentLists { get; set; }
        public decimal Total { get; set; }
    }
}
