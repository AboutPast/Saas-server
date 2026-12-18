using System.ComponentModel;

namespace Magic.Application.Entity.Student
{
    /// <summary>
    /// 分教练设置表
    /// </summary>
    [SugarTable("StudentAllocate_Setting")]
    [Description("分教练设置表")]
    public class StudentAllocate_Setting : DEntityDataTenant<long>
    {
        /// <summary>
        /// 科二实车欠费金额配置
        /// </summary>
        [SugarColumn(ColumnDataType = "decimal(10,2)")]
        public decimal? TwoCarArrearsAmount {  get; set; }
        /// <summary>
        /// 科二模拟器欠费金额配置
        /// </summary>
        [SugarColumn(ColumnDataType = "decimal(10,2)")]
        public decimal? TwoMnqCarArrearsAmount { get; set; }
        /// <summary>
        /// 科三实车欠费金额配置
        /// </summary>
        [SugarColumn(ColumnDataType = "decimal(10,2)")]
        public decimal? ThreeCarArrearsAmount { get; set; }
        /// <summary>
        /// 科三模拟器欠费金额配置
        /// </summary>
        [SugarColumn(ColumnDataType = "decimal(10,2)")]
        public decimal? ThreeMnqCarArrearsAmount { get; set; }
        /// <summary>
        /// 科二实车提前分配条件
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public int? TwoOnCarStatus { get; set; }
        /// <summary>
        /// 科二模拟器提前分配条件
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public int? TwoMnqOnCarStatus { get; set; }
        /// <summary>
        /// 科三实车提前分配条件
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public int? ThreeOnCarStatus { get;set; }
        /// <summary>
        /// 科三模拟器提前分配条件 
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public int? ThreeMnqOnCarStatus { get; set;}
        /// <summary>
        /// 科二实车提前分配天数
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public int? TwoDelay {  get; set; }
        /// <summary>
        /// 科二模拟器提前分配天数
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public int? TwoMnqDelay { get;set; }
        /// <summary>
        /// 科三实车提前分配天数
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public int? ThreeDelay { get; set; }
        /// <summary>
        /// 科三模拟器提前分配天数
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public int? ThreeMnqDelay { get; set; }
        /// <summary>
        /// 科二实操总学员
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public int? TwoMaxNum { get; set; }
        /// <summary>
        /// 科二实操初学人数
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public int? TwoMaxBeginnerNum { get; set; }
        /// <summary>
        /// 科二模拟器总学员
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public int? TwoMnqMaxNum { get; set; }
        /// <summary>
        /// 科二模拟器初学人数
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public int? TwoMnqMaxBeginnerNum { get; set; }
        /// <summary>
        /// 科三实操总学员
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public int? ThreeMaxNum { get; set; }
        /// <summary>
        /// 科三实操初学人数
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public int? ThreeMaxBeginnerNum { get; set; }
        /// <summary>
        /// 科三模拟器总学员
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public int? ThreeMnqMaxNum { get; set; }
        /// <summary>
        /// 科三模拟器初学人数
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public int? ThreeMnqMaxBeginnerNum { get; set; }
        /// <summary>
        /// 科二不合格是否重新分配
        /// </summary>
        public bool TwoReAllocate { get; set; }
        /// <summary>
        /// 科三不合格是否重新分配
        /// </summary>
        public bool ThreeReAllocate { get; set; }
        /// <summary>
        /// 不分配的门店
        /// </summary>
        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string NotAllocateOrgs { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string[] NotAllocateOrgIds { get; set; }
        /// <summary>
        /// 科二实车欠费配置
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public int? TwoCarArrears { get; set; }
        /// <summary>
        /// 科三实车欠费配置
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public int? ThreeCarArrears { get; set; }
        /// <summary>
        /// 科二模拟器欠费配置
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public int? TwoMnqCarArrears { get; set; }
        /// <summary>
        /// 科三模拟器欠费配置
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public int? ThreeMnqCarArrears { get; set; }
    }
}
