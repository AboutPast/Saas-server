using Magic.Application.Entity;
using Magic.Application.Enum;
using Magic.Application.Plugins.Dxjd.Dto;
using Microsoft.AspNetCore.Mvc;
using MiniExcelLibs.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Magic.Application.Service.GoodsService.Dto
{
    /// <summary>
    /// 获取营销商品列表输入
    /// </summary>
    public class GetGoodsInput : PageInputBase
    {
        /// <summary>
        /// 营销商品ID
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 商品渠道
        /// </summary>
        public string ChannelId { get; set; }

        ///// <summary>
        ///// 商户ID
        ///// </summary>
        //public string MarketStore { get; set; }

        ///// <summary>
        ///// 商品渠道
        ///// </summary>
        //public string GoodsChannel { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string GoodsName { get; set; }

        /// <summary>
        /// 状态（1.上架 2.下架）
        /// </summary>
        public GoodsStatusEnum? Status { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? DateTime { get; set; }
    }

    /// <summary>
    /// 渠道的营销商品输出
    /// </summary>
    public class ChannelGoodsOutput
    {
        /// <summary>
        /// ID
        /// </summary>
        [ExcelColumnName("ID")]
        [SugarColumn(Length = 100, IsNullable = false)]
        public string Id { get; set; }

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
        public string Description { get; set; }

        /// <summary>
        /// 封面图片
        /// </summary>
        public string CoverImage { get; set; }

        /// <summary>
        /// 内容图片集
        /// </summary>
        public string Images { get; set; }

        /// <summary>
        /// 商品介绍
        /// </summary>
        public string Introduction { get; set; }

        /// <summary>
        /// 价格（单位：分）
        /// </summary>
        public int Price { get; set; }

        ///// <summary>
        ///// 动态价格范围上限（单位：分）
        ///// </summary>
        //[ExcelColumnName("价格上限")]
        //public int PriceUpper { get; set; }

        ///// <summary>
        ///// 动态价格范围下限（单位：分）
        ///// </summary>
        //[ExcelColumnName("价格下限")]
        //public int PriceLower { get; set; }

        /// <summary>
        /// 是否允许重复购买（1.是 2.否）
        /// </summary>
        [ExcelIgnore]
        public int IsRepeat { get; set; }

        ///// <summary>
        ///// 排序号
        ///// </summary>
        //[ExcelColumnName("排序号")]
        //public int Index { get; set; }

        ///// <summary>
        ///// 备注
        ///// </summary>
        //[ExcelColumnName("备注")]
        //[SugarColumn(Length = 500, IsNullable = true)]
        //public string Remark { get; set; }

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
    }

    /// <summary>
    /// 添加营销商品输入
    /// </summary>
    public class AddGoodsInput : UpdateGoodsInput
    {
        /// <summary>
        /// 基础商品ID
        /// </summary>
        [Required]
        public string BaseGoodsId { get; set; }
    }

    /// <summary>
    /// 删除营销商品输入
    /// </summary>
    public class DeleteGoodsInput
    {
        public string Id { get; set; }
    }

    /// <summary>
    /// 修改营销商品输入
    /// </summary>
    public class UpdateGoodsInput
    {
        public string Id { get; set; }

        /// <summary>
        /// 商品渠道ID
        /// </summary>
        [Required]
        public string ChannelId { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        [Required]
        public string GoodsName { get; set; }

        /// <summary>
        /// 宣传标题
        /// </summary>
        [Required]
        public string GoodsTitle { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 封面图片
        /// </summary>
        public long CoverImage { get; set; }

        /// <summary>
        /// 内容图片集
        /// </summary>
        public string Images { get; set; }

        /// <summary>
        /// 商品介绍
        /// </summary>
        public string Introduction { get; set; }

        ///// <summary>
        ///// 基础商品ID（单个基础商品）
        ///// </summary>
        //public string Goods { get; set; }

        /// <summary>
        /// 价格（单位：分）
        /// </summary>
        public int Price { get; set; }

        /// <summary>
        /// 动态价格范围上限（单位：分）
        /// </summary>
        public int PriceUpper { get; set; }

        /// <summary>
        /// 动态价格范围下限（单位：分）
        /// </summary>
        public int PriceLower { get; set; }

        /// <summary>
        /// 是否允许重复购买（1.是 2.否）
        /// </summary>
        public int IsRepeat { get; set; }

        /// <summary>
        /// 排序号
        /// </summary>
        public int Index { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 苹果商品ID（针对苹果虚拟商品机制）
        /// </summary>
        public string AppleGoodsId { get; set; }

        /// <summary>
        /// 苹果商品价格（针对苹果虚拟商品机制）
        /// </summary>
        public int? AppleGoodsPrice { get; set; }
    }

    /// <summary>
    /// 导出营销商品输入
    /// </summary>
    public class ExportGoodsInput : GetGoodsInput
    {
        /// <summary>
        /// 导出Id
        /// </summary>
        public List<string> Ids { get; set; }
    }
}