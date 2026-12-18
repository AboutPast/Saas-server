using MiniExcelLibs.Attributes;

namespace Magic.Application.Entity
{
    ///<summary>
    ///营销商品表
    ///</summary>
    [SugarTable("goods", "营销商品表")]
    public class Goods : DEntityDataTenant<string>
    {
        /// <summary>
        /// 商品渠道ID
        /// </summary>
        [ExcelColumnName("商品渠道ID")]
        [SugarColumn(Length = 15)]
        public string ChannelId { get; set; }

        /// <summary>
        /// 基础商品ID
        /// </summary>
        [ExcelColumnName("基础商品ID")]
        [SugarColumn(Length = 15)]
        public string BaseGoodsId { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        [ExcelColumnName("商品名称")]
        [SugarColumn(Length = 100, IsNullable = false)]
        public string GoodsName { get; set; }

        /// <summary>
        /// 宣传标题
        /// </summary>
        [ExcelColumnName("宣传标题")]
        [SugarColumn(Length = 200, IsNullable = true)]
        public string GoodsTitle { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        [ExcelColumnName("描述")]
        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Description { get; set; }

        /// <summary>
        /// 封面图片
        /// </summary>
        [ExcelIgnore]
        [SugarColumn(IsNullable = true)]
        public long? CoverImage { get; set; }

        /// <summary>
        /// 内容图片集
        /// </summary>
        [ExcelIgnore]
        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Images { get; set; }

        /// <summary>
        /// 商品介绍
        /// </summary>
        [ExcelColumnName("商品介绍")]
        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Introduction { get; set; }

        /// <summary>
        /// 价格（单位：分）
        /// </summary>
        [ExcelColumnName("价格")]
        public int Price { get; set; }

        /// <summary>
        /// 动态价格范围上限（单位：分）
        /// </summary>
        [ExcelColumnName("价格上限")]
        public int PriceUpper { get; set; }

        /// <summary>
        /// 动态价格范围下限（单位：分）
        /// </summary>
        [ExcelColumnName("价格下限")]
        public int PriceLower { get; set; }

        /// <summary>
        /// 是否允许重复购买（1.是 2.否）
        /// </summary>
        [ExcelIgnore]
        public int IsRepeat { get; set; }

        /// <summary>
        /// 排序号
        /// </summary>
        [ExcelColumnName("排序号")]
        public int Index { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [ExcelColumnName("备注")]
        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Remark { get; set; }

        /// <summary>
        /// 苹果商品ID（针对苹果虚拟商品机制）
        /// </summary>
        [ExcelColumnName("苹果商品ID")]
        [SugarColumn(Length = 100, IsNullable = true)]
        public string AppleGoodsId { get; set; }

        /// <summary>
        /// 苹果商品价格（针对苹果虚拟商品机制）
        /// </summary>
        [ExcelIgnore]
        [SugarColumn(IsNullable = true)]
        public int? AppleGoodsPrice { get; set; }

        /// <summary>
        /// 上下架状态（1.上架 2.下架）
        /// </summary>
        [ExcelIgnore]
        public GoodsStatusEnum Status { get; set; }

        /// <summary>
        /// 状态文本
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        [ExcelColumnName("状态")]
        public string StatusText { get; set; }

        /// <summary>
        /// 分成信息
        /// </summary>
        [ExcelColumnName("分成信息")]
        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string ShareBenefit { get; set; }
    }
}
