using MiniExcelLibs.Attributes;
using SqlSugar;
using System;
using System.Linq;
using System.Text;

namespace Magic.Application.Entity.Prebook
{
    ///<summary>
    ///排课详情表
    ///</summary>
    [SugarTable("pre_courseplanlot", "排课详情表")]
    public partial class PreCourseplanlot
    {
        /// <summary>
        /// Id
        /// </summary>           
        [SugarColumn(IsPrimaryKey = true)]
        public long Id { get; set; }

        /// <summary>
        /// 排课计划Id
        /// </summary>           
        public long CoursePlanId { get; set; }

        /// <summary>
        /// 状态
        /// </summary>           
        public int Status { get; set; }

        /// <summary>
        /// 星期
        /// </summary>           
        [SugarColumn(Length = 20, IsNullable = true)]
        public string Week { get; set; }

        /// <summary>
        /// 时间段Id
        /// </summary>           
        public long PreTimePlanId { get; set; }

        /// <summary>
        /// 软删除
        /// </summary>
        [SugarColumn(ColumnDescription = "软删除")]
        [ExcelIgnore]
        public virtual bool IsDeleted { get; set; } = false;
    }
}