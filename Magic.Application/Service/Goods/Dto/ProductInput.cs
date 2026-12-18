using Magic.Application.Enum;
using Microsoft.AspNetCore.Mvc;
using MiniExcelLibs.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Magic.Application.Service.Product.Dto
{
    public class GetProductInput : PageInputBase
    {
        /// <summary>
        /// 产品ID
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 产品名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 产品类型 1模拟机 2路训仪
        /// </summary>
        public int? Type { get; set; }

        /// <summary>
        /// 使用模式（1.无限制 2.次数 3.分钟）
        /// </summary>
        public ProductTypeEnum? UseModel { get; set; }

        /// <summary>
        /// 是否启用（1.是 2.否）
        /// </summary>
        [ExcelIgnore]
        public int Enable { get; set; }

        ///// <summary>
        ///// 状态
        ///// </summary>
        //public ProductStatusEnum? Status { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? DateTime { get; set; }
    }

    public class ProductOutput
    {
        public string Id { get; set; }
        public string ProductId { get; set; }
        public string ProductName { get; set; }
        public ProductTypeEnum? ProductType { get; set; }
        public ProductUnitEnum? Unit { get; set; }
        public int? ValidityDays { get; set; }
        public string ApplicableModel { get; set; }
        public ProductStatusEnum Status { get; set; }
        public string Remark { get; set; }
        public string Version { get; set; }
        public DateTime? CreatedTime { get; set; }
        public DateTime? UpdatedTime { get; set; }
    }

    public class AddProductInput
    {
        /// <summary>
        /// 产品ID，可以自定义，不传系统自生成
        /// </summary>
        public string Id { get; set; }

        ///// <summary>
        ///// 应用ID，固定：AM260407001
        ///// </summary>
        //public string Apply { get; set; } = "AM260407001";

        /// <summary>
        /// 产品类型 1模拟机 2路训仪
        /// </summary>
        [Range(1, 2)]
        public int Type { get; set; }

        /// <summary>
        /// 产品名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 产品描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 单位
        /// </summary>
        public string Unit { get; set; }

        /// <summary>
        /// 参考价格
        /// </summary>
        public int ReferencePrice { get; set; }

        /// <summary>
        /// 使用模式（1.无限制 2.次数 3.分钟）
        /// </summary>
        public int UseModel { get; set; }

        /// <summary>
        /// 使用值（使用模式为1时，此值为0）
        /// </summary>
        public int UseValue { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 产品介绍
        /// </summary>
        public string Introduction { get; set; }
    }

    public class DeleteProductInput
    {
        public string Id { get; set; }
    }

    //public class UpdateProductInput
    //{
    //    public string Id { get; set; }
    //    /// <summary>
    //    /// 产品ID
    //    /// </summary>
    //    public string ProductId { get; set; }

    //    /// <summary>
    //    /// 产品名称
    //    /// </summary>
    //    public string ProductName { get; set; }

    //    /// <summary>
    //    /// 产品类型
    //    /// </summary>
    //    public ProductTypeEnum ProductType { get; set; }

    //    /// <summary>
    //    /// 量化单位
    //    /// </summary>
    //    public ProductUnitEnum Unit { get; set; }

    //    /// <summary>
    //    /// 有效期时长
    //    /// </summary>
    //    public int? ValidityDays { get; set; }

    //    /// <summary>
    //    /// 适用机型
    //    /// </summary>
    //    public string ApplicableModel { get; set; }

    //    /// <summary>
    //    /// 状态
    //    /// </summary>
    //    public ProductStatusEnum Status { get; set; }

    //    /// <summary>
    //    /// 备注
    //    /// </summary>
    //    public string Remark { get; set; }

    //    /// <summary>
    //    /// 产品版本
    //    /// </summary>
    //    public string Version { get; set; }
    //}

    public class ExportProductInput : GetProductInput
    {
        /// <summary>
        /// 导出Id
        /// </summary>
        public List<string> Ids { get; set; }
    }
}
