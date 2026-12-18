using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Entity.Student
{
    [SugarTable("studenttrainingrecord")]
    public class StudentTrainingRecord  : DEntityDataTenant<long>
    {
        /// <summary>
        /// TimelineId
        /// </summary>
        public long TimelineId { get; set; }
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
        /// 用户动作
        /// </summary>
        [SugarColumn(Length = 45, IsNullable = true)]
        public string UserAction { get; set; }
        /// <summary>
        /// 项目检查提示
        /// </summary>
        [SugarColumn(Length = 100, IsNullable = true)]
        public string ProjectCheckItem { get; set; }
        /// <summary>
        /// 项目分数
        /// </summary>
        public int ProjectScore { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public bool IsPass { get; set; }
        /// <summary>
        /// 当前分数
        /// </summary>
        public int CurScore { get; set; }
        /// <summary>
        /// 产品编号
        /// </summary>
        [SugarColumn(Length = 40, IsNullable = true)]
        public string ProductNum { get; set; }
        /// <summary>
        /// 产品型号
        /// </summary>
        [SugarColumn(Length = 40, IsNullable = true)]
        public string ProductType { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        [SugarColumn(Length = 100, IsNullable = true)]
        public string Remark { get; set; }
    }
}