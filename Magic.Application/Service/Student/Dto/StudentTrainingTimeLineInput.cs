using Magic.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Service.Student.Dto
{
    public class StudentTrainingTimeLineInput : PageInputBase
    {
        /// <summary>
        /// 学生姓名
        /// </summary>
        public virtual string Name { get; set; }
        public virtual long Id { get; set; }
        /// <summary>
        /// 学生ID
        /// </summary>
        public virtual long StudentId { get; set; }
        /// <summary>
        /// 项目所属大类
        /// </summary>
        public virtual string ProjectCategory { get; set; }
        /// <summary>
        /// 项目名称
        /// </summary>
        public virtual string ProjectName { get; set; }
        /// <summary>
        /// 是否通过
        /// </summary>
        public virtual bool IsPass { get; set; }
        /// <summary>
        /// 开始通关时间
        /// </summary>
        public virtual DateTime StartTime { get; set; }
        /// <summary>
        /// 结束通关时间
        /// </summary>
        public virtual DateTime EndTime { get; set; }
        /// <summary>
        /// 学员通关行驶总里程
        /// </summary>
        public virtual decimal CarTotalMileage { get; set; }

    }
    public class QueryStudentTrainingTimeLineInput
    {

    }

    public class AddStudentTrainingTimeLineInput : StudentTrainingTimeLineInput
    {
        /// <summary>
        /// 值
        /// </summary>
        [Required(ErrorMessage = "studentid")]
        public override long StudentId { get; set; }
    }

    public class DeleteStudentTrainingTimeLineInput
    {
        /// <summary>
        /// Id
        /// </summary>
        [Required(ErrorMessage = "Id不能为空")]
        public long Id { get; set; }
    }

    public class UpdateStudentTrainingTimeLineInput : AddStudentTrainingTimeLineInput
    {
        /// <summary>
        /// Id
        /// </summary>
        [Required(ErrorMessage = "Id不能为空")]
        public override long Id { get; set; }
    }
}
