using MiniExcelLibs.Attributes;
using SqlSugar;

namespace Magic.Application.Entity
{
    ///<summary>
    ///提现记录表
    ///</summary>
    [SugarTable("withdraw", "提现记录表")]
    public partial class Withdraw : DEntityBase<string>
    {
        ///// <summary>
        ///// 流水号
        ///// </summary>
        //[ExcelColumnName("流水号")]
        //[SugarColumn(Length = 50, IsNullable = false)]
        //public string CashSerial { get; set; }

        /// <summary>
        /// 关联账户
        /// </summary>
        [ExcelColumnName("关联账户")]
        [SugarColumn(Length = 15, IsNullable = false)]
        public string AccountId { get; set; }

        /// <summary>
        /// 商户编号
        /// </summary>
        [ExcelColumnName("商户编号")]
        [SugarColumn(Length = 15, IsNullable = true)]
        public string MerchantId { get; set; }

        /// <summary>
        /// 提现金额（单位：分）
        /// </summary>
        [ExcelColumnName("提现金额")]
        public int Amount { get; set; }

        /// <summary>
        /// 手续费（单位：分）
        /// </summary>
        [ExcelColumnName("手续费")]
        public int CommissionFee { get; set; }

        /// <summary>
        /// 提现状态（1:待处理;2:处理中;3:成功;4:失败）
        /// </summary>
        [ExcelIgnore]
        public int Status { get; set; }

        /// <summary>
        /// 提现状态文本
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        [ExcelColumnName("提现状态")]
        public string StatusText { get; set; }

        /// <summary>
        /// 提现失败消息
        /// </summary>
        [ExcelColumnName("失败原因")]
        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Message { get; set; }

        /// <summary>
        /// 提现银行卡概要（格式：银行名称(卡号后六位)）
        /// </summary>
        [ExcelColumnName("银行卡信息")]
        [SugarColumn(Length = 200, IsNullable = true)]
        public string BankCardId { get; set; }

        ///// <summary>
        ///// 提现的业务编号
        ///// </summary>
        //[ExcelColumnName("业务编号")]
        //[SugarColumn(Length = 50, IsNullable = true)]
        //public string BusinessNatureId { get; set; }

        ///// <summary>
        ///// 提现的业务名称
        ///// </summary>
        //[ExcelColumnName("业务名称")]
        //[SugarColumn(Length = 100, IsNullable = true)]
        //public string BusinessNatureName { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [ExcelColumnName("备注")]
        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Memo { get; set; }
    }
}
