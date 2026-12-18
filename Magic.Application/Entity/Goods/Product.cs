using Magic.Application.Enum;
using MiniExcelLibs.Attributes;
using SqlSugar;

namespace Magic.Application.Entity
{
    ///<summary>
    ///产品表
    ///</summary>
    [SugarTable("product", "产品表")]
    public partial class Product : DEntityBase<string>
    {
        ///// <summary>
        ///// 产品ID
        ///// </summary>
        //[ExcelColumnName("产品ID")]
        //[SugarColumn(Length = 15, IsNullable = false)]
        //public string ProductId { get; set; }

        /// <summary>
        /// 产品类型 1模拟机 2路训仪
        /// </summary>
        [ExcelColumnName("产品类型")]
        public int Type { get; set; }

        /// <summary>
        /// 产品名称
        /// </summary>
        [ExcelColumnName("产品名称")]
        [SugarColumn(Length = 100)]
        public string Name { get; set; }

        /// <summary>
        /// 产品描述
        /// </summary>
        [ExcelColumnName("产品描述")]
        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Description { get; set; }

        /// <summary>
        /// 单位（minute-分钟/times-次/item-项目次等）
        /// </summary>
        [ExcelColumnName("单位")]
        [SugarColumn(Length = 20, IsNullable = true)]
        public string Unit { get; set; }

        /// <summary>
        /// 参考价格
        /// </summary>
        [ExcelColumnName("参考价格")]
        public int ReferencePrice { get; set; }

        /// <summary>
        /// 使用模式（1.无限制 2.次数 3.分钟）
        /// </summary>
        [ExcelIgnore]
        public ProductTypeEnum UseModel { get; set; }

        /// <summary>
        /// 使用模式文本
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        [ExcelColumnName("使用模式")]
        public string UseModelText { get; set; }

        /// <summary>
        /// 使用值（使用模式为1时，此值为0）
        /// </summary>
        [ExcelColumnName("使用值")]
        public int UseValue { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [ExcelColumnName("备注")]
        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Remark { get; set; }

        /// <summary>
        /// 产品介绍
        /// </summary>
        [ExcelColumnName("产品介绍")]
        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Introduction { get; set; }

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
    }
}