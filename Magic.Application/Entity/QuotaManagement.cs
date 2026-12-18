using Magic.Application.Enum;
using MiniExcelLibs.Attributes;
using SqlSugar;
using System;

namespace Magic.Application.Entity
{
    ///<summary>
    ///配额管理表
    ///</summary>
    [SugarTable("quota_management", "配额管理表")]
    public partial class QuotaManagement : DEntityBase<long>
    {
        /// <summary>
        /// 产品ID
        /// </summary>           
        [ExcelColumnName("产品ID")]
        [SugarColumn(Length = 50, IsNullable = true)]
        public string ProductId { get; set; }

        /// <summary>
        /// 渠道ID
        /// </summary>           
        [ExcelColumnName("渠道ID")]
        [SugarColumn(Length = 50, IsNullable = true)]
        public string ChannelId { get; set; }

        /// <summary>
        /// 配额类型（0-日配额/1-周配额/2-月配额/3-年配额）
        /// </summary>
        [ExcelIgnore]
        public QuotaTypeEnum QuotaType { get; set; }

        /// <summary>
        /// 配额类型文本
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        [ExcelColumnName("配额类型")]
        public string QuotaTypeText { get; set; }

        /// <summary>
        /// 配额数量
        /// </summary>           
        [ExcelColumnName("配额数量")]
        public int QuotaCount { get; set; }

        /// <summary>
        /// 已使用数量
        /// </summary>           
        [ExcelColumnName("已使用数量")]
        public int UsedCount { get; set; }

        /// <summary>
        /// 使用率（百分比）
        /// </summary>           
        [ExcelColumnName("使用率(%)")]
        [SugarColumn(IsNullable = true)]
        public decimal UsageRate { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>           
        [ExcelColumnName("开始时间")]
        [SugarColumn(IsNullable = true)]
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>           
        [ExcelColumnName("结束时间")]
        [SugarColumn(IsNullable = true)]
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 状态（0-正常/1-停运）
        /// </summary>  
        [ExcelIgnore]
        public ChannelStatusEnum Status { get; set; }

        /// <summary>
        /// 状态文本
        /// </summary>  
        [SugarColumn(IsIgnore = true)]
        [ExcelColumnName("状态")]
        public string StatusText { get; set; }

        /// <summary>
        /// 备注
        /// </summary>           
        [ExcelColumnName("备注")]
        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string Remark { get; set; }
    }
}
