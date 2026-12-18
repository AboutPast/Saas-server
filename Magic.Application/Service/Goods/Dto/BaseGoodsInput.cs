using Magic.Application.Enum;
using Magic.Application.Plugins.Dxjd.Dto;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace Magic.Application.Service.BaseGoodsService.Dto
{
    // 基础商品相关DTO
    public class GetBaseGoodsInput : PageInputBase
    {
        /// <summary>
        /// 基础商品ID
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public GoodsStatusEnum? Status { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? DateTime { get; set; }
    }

    public class DeleteBaseGoodsInput
    {
        public string Id { get; set; }
    }

    public class AddBaseGoodsInput
    {
        /// <summary>
        /// 产品ID
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 封面
        /// </summary>
        public long CoverImage { get; set; }

        /// <summary>
        /// 图片集
        /// </summary>
        public string Images { get; set; }

        /// <summary>
        /// 产品集（产品ID集合，可以单个或者多个）
        /// </summary>
        public string[] Products { get; set; }

        /// <summary>
        /// 商品介绍
        /// </summary>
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
        public int Status { get; set; }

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
        public string Remark { get; set; }
    }
}
