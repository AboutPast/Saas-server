namespace Magic.Application.Entity
{
    ///<summary>
    ///配额使用记录表
    ///</summary>
    [SugarTable("quota_usage_record", "配额使用记录表")]
    public partial class QuotaUsageRecord : DEntityDataTenant<long>
    {
        /// <summary>
        /// 配额ID
        /// </summary>
        [SugarColumn(Length = 50, IsNullable = true)]
        public string QuotaId { get; set; }

        /// <summary>
        /// 产品ID
        /// </summary>
        [SugarColumn(Length = 50, IsNullable = true)]
        public string ProductId { get; set; }

        /// <summary>
        /// 渠道ID
        /// </summary>
        [SugarColumn(Length = 50, IsNullable = true)]
        public string ChannelId { get; set; }

        /// <summary>
        /// 渠道名称
        /// </summary>
        [SugarColumn(Length = 100, IsNullable = true)]
        public string ChannelName { get; set; }

        /// <summary>
        /// 配额类型（0-日配额/1-周配额/2-月配额/3-年配额）
        /// </summary>
        [SugarColumn(ColumnDataType = "int", IsNullable = true)]
        public QuotaTypeEnum QuotaType { get; set; }

        /// <summary>
        /// 配额类型文本
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string QuotaTypeText { get; set; }

        /// <summary>
        /// 使用数量
        /// </summary>
        public int UseCount { get; set; }

        /// <summary>
        /// 使用时间
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public DateTime? UseTime { get; set; }

        /// <summary>
        /// 使用类型（0-新增/1-核销/2-退回）
        /// </summary>
        [SugarColumn(ColumnDataType = "int", IsNullable = true)]
        public UsageTypeEnum UsageType { get; set; }

        /// <summary>
        /// 使用类型文本
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string UsageTypeText { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Remark { get; set; }
    }
}
