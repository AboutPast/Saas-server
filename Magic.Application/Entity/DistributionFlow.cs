namespace Magic.Application.Entity
{
    ///<summary>
    ///分账流水表
    ///</summary>
    [SugarTable("distribution_flow", "分账流水表")]
    public partial class DistributionFlow : DEntityDataTenant<long>
    {
        /// <summary>
        /// 分账编号
        /// </summary>
        [SugarColumn(Length = 50, IsNullable = true)]
        public string DistributionNo { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        [SugarColumn(Length = 50, IsNullable = true)]
        public string OrderNo { get; set; }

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
        /// 分账金额
        /// </summary>
        [SugarColumn(ColumnDataType = "decimal(18,2)", IsNullable = true)]
        public decimal DistributionAmount { get; set; }

        /// <summary>
        /// 分账比例(%)
        /// </summary>
        [SugarColumn(ColumnDataType = "decimal(5,2)", IsNullable = true)]
        public decimal DistributionRatio { get; set; }

        /// <summary>
        /// 分账类型（0-自动分账/1-手动分账）
        /// </summary>
        [SugarColumn(ColumnDataType = "int", IsNullable = true)]
        public DistributionTypeEnum DistributionType { get; set; }

        /// <summary>
        /// 分账状态（0-待分账/1-分账中/2-分账成功/3-分账失败/4-已撤销）
        /// </summary>
        [SugarColumn(ColumnDataType = "int", IsNullable = true)]
        public DistributionStatusEnum DistributionStatus { get; set; }

        /// <summary>
        /// 分账状态文本
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string DistributionStatusText { get; set; }

        /// <summary>
        /// 分账时间
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public DateTime? DistributionTime { get; set; }

        /// <summary>
        /// 分账说明
        /// </summary>
        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string DistributionDesc { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Remark { get; set; }
    }
}
