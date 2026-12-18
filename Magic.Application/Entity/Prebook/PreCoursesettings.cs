using MiniExcelLibs.Attributes;
using SqlSugar;
using System;
using System.Linq;
using System.Text;

namespace Magic.Application.Entity.Prebook
{
    ///<summary>
    ///排课设计表
    ///</summary>
    [SugarTable("pre_coursesettings", "排课设计表")]
    public partial class PreCoursesettings
    {
        /// <summary>
        /// Id
        /// </summary>         
        [SugarColumn(IsPrimaryKey = true)]
        public long Id { get; set; }

        /// <summary>
        /// 时段Id
        /// </summary>           
        public long TimePlanId { get; set; }

        /// <summary>
        /// 时间段开始时间
        /// </summary>           
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 时间段结束时间
        /// </summary>           
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 状态
        /// </summary>           
        [SugarColumn(ColumnName = "Status")]
        public int CourseStatus { get; set; }

        /// <summary>
        /// 人数
        /// </summary>           
        public int Number { get; set; }

        /// <summary>
        /// 软删除
        /// </summary>
        [SugarColumn(ColumnDescription = "软删除")]
        [ExcelIgnore]
        public virtual bool IsDeleted { get; set; } = false;
    }
}
