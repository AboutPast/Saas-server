namespace Magic.Application.Entity
{
    ///<summary>
    ///基础商品-产品关联表
    ///</summary>
    [SugarTable("basegoods_product", "基础商品-产品关联表")]
    public partial class BaseGoodsProduct
    {
        /// <summary>
        /// 基础商品ID
        /// </summary>           
        [SugarColumn(IsPrimaryKey = true, Length = 15)]
        public string BaseGoodsId { get; set; }

        /// <summary>
        /// 产品Id
        /// </summary>
        [SugarColumn(IsPrimaryKey = true, Length = 15)]
        public string ProductId { get; set; }
    }
}