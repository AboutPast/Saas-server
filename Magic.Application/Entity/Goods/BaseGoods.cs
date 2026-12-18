using MiniExcelLibs.Attributes;

namespace Magic.Application.Entity
{
    ///<summary>
    ///基础商品表
    ///</summary>
    [SugarTable("basegoods", "基础商品表")]
    public class BaseGoods : DEntityBase<string>
    {
        ///// <summary>
        ///// 基础商品ID
        ///// </summary>           
        //[ExcelColumnName("基础商品ID")]
        //[SugarColumn(Length = 15)]
        //public string BaseGoodsId { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        [SugarColumn(Length = 100)]
        public string Title { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Description { get; set; }

        /// <summary>
        /// 封面
        /// </summary>
        public long CoverImage { get; set; }

        /// <summary>
        /// 图片集
        /// </summary>
        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Images { get; set; }

        /// <summary>
        /// 产品集
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        [Navigate(typeof(BaseGoodsProduct), nameof(BaseGoodsProduct.BaseGoodsId), nameof(BaseGoodsProduct.ProductId))]
        [ExcelIgnore]
        public List<Product> ProductList { get; set; }

        /// <summary>
        /// 商品介绍
        /// </summary>
        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Introduction { get; set; }

        /// <summary>
        /// 价格（单位：分）
        /// </summary>
        public int Price { get; set; }

        /// <summary>
        /// 价格上限（单位：分）
        /// </summary>
        public int PriceUpper { get; set; }

        /// <summary>
        /// 价格下限（单位：分）
        /// </summary>
        public int PriceLower { get; set; }

        /// <summary>
        /// 状态（1.上架 2.下架）
        /// </summary>
        public GoodsStatusEnum Status { get; set; }

        /// <summary>
        /// 是否重复购买（1.是 2.否）
        /// </summary>
        public int IsRepeat { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int Index { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Remark { get; set; }
    }
}
