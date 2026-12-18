namespace Magic.Application.Entity.Prebook
{
    ///<summary>
    ///排课计划表
    ///</summary>
    [SugarTable("pre_courseplan", "排课计划表")]
    public partial class PreCourseplan  : DEntityDataTenant<long>
    {
        /// <summary>
        /// 名称
        /// </summary>           
        [SugarColumn(Length = 50, IsNullable = true)]
        public string Name { get; set; }

        /// <summary>
        /// 分店Id
        /// </summary>           
        public long Branch_Id { get; set; }

        /// <summary>
        /// 首次发布
        /// </summary>           
        public int FirstRelease { get; set; }

        /// <summary>
        /// 开始日期
        /// </summary>           
        public DateTime StartDate { get; set; }

        /// <summary>
        /// 结束日期
        /// </summary>           
        public DateTime EndDate { get; set; }

        /// <summary>
        /// 是否永久
        /// </summary>           
        public int IsForever { get; set; }

        /// <summary>
        /// 状态
        /// </summary>           
        public int Status { get; set; }
    }
}