using Magic.Application.Enum;
using MiniExcelLibs.Attributes;
using SqlSugar;
using System;
using System.Text.Json.Serialization;
using static Magic.Core.Extensions;

namespace Magic.Application.Entity.FinancesManagement
{
    ///<summary>
    ///财务详情表
    ///</summary>
    [SugarTable("financialdetails", "财务详情表")]
    public class FinancialDetails : DEntityDataTenant<long>
    {
        /// <summary>
        /// 收支Id
        /// </summary>           
        [ExcelIgnore]
        public long IncomeExpenditureId { get; set; }

        /// <summary>
        /// 款项Id
        /// </summary>           
        [ExcelIgnore]
        public long FinancesAllocationId { get; set; }

        /// <summary>
        /// 优惠
        /// </summary>           
        [ExcelColumnName("优惠")]
        [SugarColumn(ColumnDataType = "decimal(10,2)")]
        public decimal? Preferential { get; set; }

        /// <summary>
        /// 应收
        /// </summary>           
        [ExcelColumnName("应收")]
        [SugarColumn(ColumnDataType = "decimal(10,2)")]
        public decimal? Receivables { get; set; }

        /// <summary>
        /// 实收
        /// </summary>           
        [ExcelColumnName("实收")]
        [SugarColumn(ColumnDataType = "decimal(10,2)")]
        public decimal? PaidBy { get; set; }

        /// <summary>
        /// 欠费
        /// </summary>           
        [ExcelColumnName("欠费")]
        [SugarColumn(ColumnDataType = "decimal(10,2)")]
        public decimal? AmountOwing { get; set; }

        /// <summary>
        /// 支出
        /// </summary>           
        [ExcelColumnName("支出")]
        [SugarColumn(ColumnDataType = "decimal(10,2)")]
        public decimal? Expenditures { get; set; }

        /// <summary>
        /// 退款
        /// </summary>           
        [ExcelColumnName("退款")]
        [SugarColumn(ColumnDataType = "decimal(10,2)")]
        public decimal? Refund { get; set; }

        /// <summary>
        /// 财务票号
        /// </summary>           
        [ExcelColumnName("票号")]
        [SugarColumn(Length = 255, IsNullable = true)]
        public string FinancialSymbol { get; set; }

        /// <summary>
        /// 缴费时间
        /// </summary>           
        [JsonConverter(typeof(DateOnlyConverter))]
        [ExcelColumnName("缴费时间")]
        [SugarColumn(IsNullable = true)]
        public virtual DateTime? PaymentTime { get; set; }

        /// <summary>
        /// 备注
        /// </summary>           
        [ExcelColumnName("备注")]
        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Remark { get; set; }

        /// <summary>
        /// 经办人
        /// </summary>           
        [ExcelColumnName("经办人")]
        [SugarColumn(Length = 50, IsNullable = true)]
        public string Agent { get; set; }

        /// <summary>
        /// 对账状态
        /// </summary>           
        [ExcelColumnName("对账状态")]
        public ReconciliationStatusEnum ReconciliationStatus { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>           
        [ExcelColumnName("支付方式")]
        [SugarColumn(Length = 20, IsNullable = true)]
        public string PaymentMethod { get; set; }

        /// <summary>
        /// 系统参考号
        /// </summary>           
        [ExcelColumnName("系统参考号")]
        [SugarColumn(IsNullable = true)]
        public long? SystemReferenceNumber { get; set; }

        /// <summary>
        /// 缴费点
        /// </summary>           
        [ExcelColumnName("缴费点")]
        [SugarColumn(Length = 255, IsNullable = true)]
        public string PayPoint { get; set; }

        /// <summary>
        /// 对账人
        /// </summary> 
        [ExcelColumnName("对账人")]
        [SugarColumn(Length = 20, IsNullable = true)]
        public string Reconciler { get; set; }

        /// <summary>
        /// 对账时间
        /// </summary> 
        [ExcelColumnName("对帐时间")]
        [SugarColumn(IsNullable = true)]
        public DateTime? ReconciliationTime { get; set; }

        /// <summary>
        /// 删除理由
        /// </summary> 
        [ExcelColumnName("删除理由")]
        [SugarColumn(Length = 255, IsNullable = true)]
        public virtual string DeleteReason { get; set; }
    }
}