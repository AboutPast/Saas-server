namespace Magic.Application.Service.MarketingChannel.Dto
{
    public class GetChannelInput : PageInputBase
    {
        /// <summary>
        /// 商品渠道
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 渠道名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int? Enable { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? DateTime { get; set; }
    }

    public class ChannelOutput
    {
        public string Id { get; set; }

        /// <summary>
        /// 商户编号
        /// </summary>
        public string MerchantId { get; set; }

        /// <summary>
        /// 渠道名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 渠道描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 排序号
        /// </summary>
        public int Index { get; set; }

        /// <summary>
        /// 标识/标记
        /// </summary>
        public string FeatureCode { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 是否启用（1.是 2.否）
        /// </summary>
        public int Enable { get; set; }

        /// <summary>
        /// 启用状态文本
        /// </summary>
        public string EnableText { get; set; }

        public DateTime? CreatedTime { get; set; }
        public DateTime? UpdatedTime { get; set; }
    }

    public class DeleteChannelInput
    {
        public string Id { get; set; }
    }

    public class UpdateChannelInput
    {
        public string Id { get; set; }

        /// <summary>
        /// 商品渠道
        /// </summary>
        public string GoodsChannel { get; set; }

        /// <summary>
        /// 渠道名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 渠道描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 排序号
        /// </summary>
        public int Index { get; set; }

        /// <summary>
        /// 标识/标记
        /// </summary>
        public string FeatureCode { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 是否启用（1.是 2.否）
        /// </summary>
        public int Enable { get; set; }
    }

    public class ExportChannelInput : GetChannelInput
    {
        /// <summary>
        /// 导出Id
        /// </summary>
        public List<long> Ids { get; set; }
    }
}