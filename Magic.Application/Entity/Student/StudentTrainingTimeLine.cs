using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Entity.Student
{
    /// <summary>
    /// 记录学员通过的记录
    /// </summary>
    [SugarTable("studenttrainingtimeline")]
    public class StudentTrainingTimeLine : DEntityDataTenant<long>
    {
        /// <summary>
        /// 学生ID
        /// </summary>
        public long StudentId { get; set; }
        /// <summary>
        /// 项目所属大类
        /// </summary>
        [SugarColumn(Length = 10, IsNullable = true)]
        public string ProjectCategory { get; set; }
        /// <summary>
        /// 项目名称
        /// </summary>
        [SugarColumn(Length = 45, IsNullable = true)]
        public string ProjectName { get; set; }
        /// <summary>
        /// 是否通过
        /// </summary>
        public bool IsPass { get; set; }
        /// <summary>
        /// 开始通关时间
        /// </summary>
        public DateTime StartTime { get; set; }
        /// <summary>
        /// 结束通关时间
        /// </summary>
        public DateTime EndTime { get; set; }
        /// <summary>
        /// 学员通关行驶总里程
        /// </summary>
        [SugarColumn(ColumnDataType = "decimal(10,2)")]
        public decimal CarTotalMileage { get; set; }
        /// <summary>
        /// 产品编号
        /// </summary>
        [SugarColumn(Length = 40, IsNullable = true)]
        public string ProductNum { get; set; }
        /// <summary>
        /// 产品型号
        /// </summary>
        [SugarColumn(Length = 30, IsNullable = true)]
        public string ProductType { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        [SugarColumn(Length = 100, IsNullable = true)]
        public string Remark { get; set; }
    }
}