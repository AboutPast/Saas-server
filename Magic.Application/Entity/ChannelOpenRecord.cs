namespace Magic.Application.Entity
{
    ///<summary>
    ///渠道开通记录表
    ///</summary>
    [SugarTable("channel_open_record", "渠道开通记录表")]
    public partial class ChannelOpenRecord : DEntityDataTenant<long>
    {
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
        /// 渠道类型（0-线上/1-线下/2-微信/3-App/4-第三方）
        /// </summary>
        [SugarColumn(ColumnDataType = "int", IsNullable = true)]
        public ChannelTypeEnum ChannelType { get; set; }

        /// <summary>
        /// 渠道类型文本
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string ChannelTypeText { get; set; }

        /// <summary>
        /// 联系人
        /// </summary>
        [SugarColumn(Length = 50, IsNullable = true)]
        public string ContactPerson { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        [SugarColumn(Length = 20, IsNullable = true)]
        public string ContactPhone { get; set; }

        /// <summary>
        /// 开通时间
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public DateTime? OpenTime { get; set; }

        /// <summary>
        /// 开通状态（0-已开通/1-已关闭）
        /// </summary>
        [SugarColumn(ColumnDataType = "int", IsNullable = true)]
        public OpenStatusEnum OpenStatus { get; set; }

        /// <summary>
        /// 开通状态文本
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string OpenStatusText { get; set; }

        /// <summary>
        /// 产品ID
        /// </summary>
        [SugarColumn(Length = 50, IsNullable = true)]
        public string ProductId { get; set; }

        /// <summary>
        /// 产品名称
        /// </summary>
        [SugarColumn(Length = 100, IsNullable = true)]
        public string ProductName { get; set; }

        /// <summary>
        /// 使用状态（0-未使用/1-已使用/2-停止使用）
        /// </summary>
        [SugarColumn(ColumnDataType = "int", IsNullable = true)]
        public UsageStatusEnum UsageStatus { get; set; }

        /// <summary>
        /// 使用状态文本
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string UsageStatusText { get; set; }

        /// <summary>
        /// 产品时长
        /// </summary>
        [SugarColumn(ColumnDataType = "decimal(18,2)", IsNullable = true)]
        public decimal ProductDuration { get; set; }

        /// <summary>
        /// 次数
        /// </summary>
        [SugarColumn(ColumnDataType = "int", IsNullable = true)]
        public int Times { get; set; }

        /// <summary>
        /// 剩余时长
        /// </summary>
        [SugarColumn(ColumnDataType = "decimal(18,2)", IsNullable = true)]
        public decimal RemainingDuration { get; set; }

        /// <summary>
        /// 剩余次数
        /// </summary>
        [SugarColumn(ColumnDataType = "int", IsNullable = true)]
        public int RemainingTimes { get; set; }

        /// <summary>
        /// 效期（天数）
        /// </summary>
        [SugarColumn(ColumnDataType = "int", IsNullable = true)]
        public int ValidityDays { get; set; }

        /// <summary>
        /// 版本
        /// </summary>
        [SugarColumn(Length = 50, IsNullable = true)]
        public string Version { get; set; }

        /// <summary>
        /// 首次使用时间
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public DateTime? FirstUseTime { get; set; }

        /// <summary>
        /// 使用次数
        /// </summary>
        [SugarColumn(ColumnDataType = "int", IsNullable = true)]
        public int UsedTimes { get; set; }

        /// <summary>
        /// 最后使用时间
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public DateTime? LastUseTime { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Remark { get; set; }
    }
}
