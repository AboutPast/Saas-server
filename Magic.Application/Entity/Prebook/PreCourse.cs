using MiniExcelLibs.Attributes;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Entity.Prebook
{
    ///<summary>
    ///排课计划表
    ///</summary>
    [SugarTable("Pre_Course", "课程表")]
    public class PreCourse
    {
        /// <summary>
        /// Id
        /// </summary>           
        [SugarColumn(IsPrimaryKey = true)]
        public long Id { get; set; }

        /// <summary>
        /// 排课设计Id
        /// </summary>           
        public long CourseSettingsId { get; set; }

        /// <summary>
        /// 课程编号
        /// </summary>
        public int Code { get; set; }

        /// <summary>
        /// 课程编码
        /// </summary>
        [SugarColumn(Length = 20, IsNullable = true)]
        public string DictCode { get; set; }

        /// <summary>
        /// 软删除
        /// </summary>
        [SugarColumn(ColumnDescription = "软删除")]
        [ExcelIgnore]
        public virtual bool IsDeleted { get; set; } = false;
    }
}