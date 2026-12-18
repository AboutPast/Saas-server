using MiniExcelLibs.Attributes;

namespace Magic.Application.Service.Withdraws
{
    /// <summary>
    /// 获取提现记录列表输入
    /// </summary>
    public class GetWithdrawListInput
    {
        /// <summary>
        /// 页码
        /// </summary>
        public int PageNo { get; set; } = 1;

        /// <summary>
        /// 页容量
        /// </summary>
        public int PageSize { get; set; } = 10;

        /// <summary>
        /// 流水号
        /// </summary>
        public string CashSerial { get; set; }

        ///// <summary>
        ///// 关联账户
        ///// </summary>
        //public string AccountId { get; set; }

        ///// <summary>
        ///// 商户编号
        ///// </summary>
        //public string MarketStore { get; set; }

        /// <summary>
        /// 提现状态（1:待处理;2:处理中;3:成功;4:失败）
        /// </summary>
        public int? Status { get; set; }

        ///// <summary>
        ///// 操作人用户编号
        ///// </summary>
        //public string Operator { get; set; }

        ///// <summary>
        ///// 操作人名称
        ///// </summary>
        //public string OperatorName { get; set; }

        /// <summary>
        /// 开始日期
        /// </summary>
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// 结束日期
        /// </summary>
        public DateTime? EndDate { get; set; }
    }

    /// <summary>
    /// 导出提现记录输入
    /// </summary>
    public class ExportWithdrawInput
    {
        /// <summary>
        /// 流水号
        /// </summary>
        public string CashSerial { get; set; }

        ///// <summary>
        ///// 关联账户
        ///// </summary>
        //public string AccountId { get; set; }

        ///// <summary>
        ///// 商户编号
        ///// </summary>
        //public string MarketStore { get; set; }

        /// <summary>
        /// 提现状态（1:待处理;2:处理中;3:成功;4:失败）
        /// </summary>
        public int? Status { get; set; }

        ///// <summary>
        ///// 操作人用户编号
        ///// </summary>
        //public string Operator { get; set; }

        ///// <summary>
        ///// 操作人名称
        ///// </summary>
        //public string OperatorName { get; set; }

        /// <summary>
        /// 开始日期
        /// </summary>
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// 结束日期
        /// </summary>
        public DateTime? EndDate { get; set; }
    }

    /// <summary>
    /// 提现记录输出
    /// </summary>
    public class WithdrawOutput
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 流水号
        /// </summary>
        public string CashSerial { get; set; }

        /// <summary>
        /// 关联账户
        /// </summary>
        public string AccountId { get; set; }

        /// <summary>
        /// 商户编号
        /// </summary>
        public string MerchantId { get; set; }

        /// <summary>
        /// 提现金额（单位：分）
        /// </summary>
        public int Amount { get; set; }

        /// <summary>
        /// 手续费（单位：分）
        /// </summary>
        public int CommissionFee { get; set; }

        /// <summary>
        /// 提现状态（1:待处理;2:处理中;3:成功;4:失败）
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 提现状态文本
        /// </summary>
        public string StatusText { get; set; }

        /// <summary>
        /// 提现失败消息
        /// </summary>
        public string Message { get; set; }

        ///// <summary>
        ///// 操作人用户编号
        ///// </summary>
        //public string Operator { get; set; }

        ///// <summary>
        ///// 操作人名称
        ///// </summary>
        //public string OperatorName { get; set; }

        /// <summary>
        /// 提现银行卡概要
        /// </summary>
        public string BankCardId { get; set; }

        ///// <summary>
        ///// 业务编号
        ///// </summary>
        //public string BusinessNatureId { get; set; }

        ///// <summary>
        ///// 业务名称
        ///// </summary>
        //public string BusinessNatureName { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedTime { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        public DateTime? UpdatedTime { get; set; }
    }
}
