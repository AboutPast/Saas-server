using MiniExcelLibs.Attributes;

namespace Magic.Application.Entity
{
    ///<summary>
    ///商品渠道表
    ///</summary>
    [SugarTable("channel", "商品渠道表")]
    public class Channel : DEntityBase<string>
    {
        ///// <summary>
        ///// 商品渠道
        ///// </summary>
        //[ExcelColumnName("商品渠道")]
        //[SugarColumn(Length = 15, IsNullable = false)]
        //public string GoodsChannel { get; set; }

        /// <summary>
        /// 渠道名称
        /// </summary>
        [ExcelColumnName("渠道名称")]
        [SugarColumn(Length = 100, IsNullable = false)]
        public string Name { get; set; }

        /// <summary>
        /// 渠道描述
        /// </summary>
        [ExcelColumnName("渠道描述")]
        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Description { get; set; }

        /// <summary>
        /// 排序号
        /// </summary>
        [ExcelColumnName("排序号")]
        [SugarColumn(ColumnDataType = "int", IsNullable = false)]
        public int Index { get; set; }

        /// <summary>
        /// 标识/标记
        /// </summary>
        [ExcelColumnName("标识")]
        [SugarColumn(Length = 50, IsNullable = true)]
        public string FeatureCode { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [ExcelColumnName("备注")]
        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Remark { get; set; }

        /// <summary>
        /// 是否启用（1.是 2.否）
        /// </summary>
        [ExcelIgnore]
        public int Enable { get; set; }

        /// <summary>
        /// 启用状态文本
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        [ExcelColumnName("启用状态")]
        public string EnableText { get; set; }

        ///// <summary>
        ///// 渠道类型（0-线上/1-线下/2-微信/3-App/4-第三方）
        ///// </summary>
        //[ExcelIgnore]
        //[SugarColumn(ColumnDataType = "int", IsNullable = true)]
        //public ChannelTypeEnum ChannelType { get; set; }

        ///// <summary>
        ///// 联系人
        ///// </summary>
        //[ExcelColumnName("联系人")]
        //[SugarColumn(Length = 50, IsNullable = true)]
        //public string ContactPerson { get; set; }

        ///// <summary>
        ///// 联系电话
        ///// </summary>
        //[ExcelColumnName("联系电话")]
        //[SugarColumn(Length = 20, IsNullable = true)]
        //public string ContactPhone { get; set; }

        ///// <summary>
        ///// 渠道地址
        ///// </summary>
        //[ExcelColumnName("渠道地址")]
        //[SugarColumn(Length = 200, IsNullable = true)]
        //public string ChannelAddress { get; set; }
    }
}
