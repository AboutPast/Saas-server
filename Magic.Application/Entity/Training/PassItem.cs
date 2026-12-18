using System.ComponentModel;

namespace Magic.Application.Entity.Student
{
    /// <summary>
    /// 通关项目表
    /// </summary>
    [SugarTable("PassItem")]
    [Description("通关项目表")]
    public class PassItem : DEntityBase<long>
    {
        /// <summary>
        /// 项目所属大类
        /// </summary>
        [SugarColumn(Length = 30, IsNullable = true)]
        public string ProjectCategory { get; set; }
        /// <summary>
        /// 通关项目名称
        /// </summary>
        [SugarColumn(Length = 50, IsNullable = true)]
        public string ProjectName { get; set; }
        /// <summary>
        /// 顺序号
        /// </summary>
        public int Sort { get; set; }
        /// <summary>
        /// 是否所属大类最后一项
        /// </summary>
        public bool IsEnd { get; set; }
        /// <summary>
        /// C2是否不需要练习
        /// </summary>
        public bool C2NotNeedPass { get; set; }
        /// <summary>
        /// 通过次数
        /// </summary>
        public int PassCount { get; set; }
        /// <summary>
        /// 合格分数
        /// </summary>
        [SugarColumn(ColumnDataType = "decimal(5,2)")]
        public decimal PassScore { get; set; }
    }
}