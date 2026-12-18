using MiniExcelLibs.Attributes;

namespace Magic.Application.Entity
{
    ///<summary>
    ///商户表
    ///</summary>
    [SugarTable("merchant", "商户表")]
    public class Merchant : DBEntityTenant<string>
    {
        ///// <summary>
        ///// 资金系统里的商户编号
        ///// </summary>
        //[SugarColumn(Length = 15, IsNullable = true)]
        //public string MarketStore { get; set; }

        /// <summary>
        /// 资金系统里的收款账户ID
        /// </summary>
        [ExcelColumnName("收款账户ID")]
        [SugarColumn(Length = 15, IsNullable = true)]
        public string AccountId { get; set; }

        ///// <summary>
        ///// 区域负责人id（固定：AP28040700）
        ///// </summary>
        //[ExcelColumnName("区域负责人")]
        //[SugarColumn(Length = 50, IsNullable = false)]
        //public string AreaPrincipal { get; set; } = "AP28040700";

        /// <summary>
        /// 商户名称
        /// </summary>
        [ExcelColumnName("商户名称")]
        [SugarColumn(Length = 100)]
        public string Name { get; set; }

        /// <summary>
        /// 类型（1:个人, 2:企业）
        /// </summary>
        [ExcelIgnore]
        public int Type { get; set; }

        /// <summary>
        /// 联系人姓名
        /// </summary>
        [ExcelColumnName("联系人")]
        [SugarColumn(Length = 50, IsNullable = true)]
        public string Contact { get; set; }

        /// <summary>
        /// 联系人电话
        /// </summary>
        [ExcelColumnName("联系电话")]
        [SugarColumn(Length = 20, IsNullable = true)]
        public string ContactPhone { get; set; }

        /// <summary>
        /// 联系人地址
        /// </summary>
        [ExcelColumnName("联系人地址")]
        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string ContactAddress { get; set; }

        /// <summary>
        /// 联系人邮箱
        /// </summary>
        [ExcelColumnName("联系人邮箱")]
        [SugarColumn(Length = 100, IsNullable = true)]
        public string ContactMail { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [ExcelColumnName("备注")]
        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Remark { get; set; }

        /// <summary>
        /// 详细信息
        /// </summary>
        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        [ExcelColumnName("详情")]
        public string Detail { get; set; }

        /// <summary>
        /// 成功签约时间
        /// </summary>
        [SugarColumn(IsNullable = true)]
        [ExcelColumnName("成功签约时间")]
        public DateTime? SignTime { get; set; }
    }
}
