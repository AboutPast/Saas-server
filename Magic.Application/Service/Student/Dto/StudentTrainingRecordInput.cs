using Magic.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Service.Student.Dto
{
    public class StudentTrainingRecordInput:PageInputBase
    {
        /// <summary>
        /// Id
        /// </summary>
        public virtual long Id { get; set; }
        /// <summary>
        /// TimelineId
        /// </summary>
        public long TimelineId { get; set; }
        /// <summary>
        /// 项目所属大类
        /// </summary>
        public string ProjectCategory { get; set; }
        /// <summary>
        /// 项目名称
        /// </summary>
        public string ProjectName { get; set; }

        /// <summary>
        /// 用户动作
        /// </summary>
        public string UserAction { get; set; }
        /// <summary>
        /// 项目检查提示
        /// </summary>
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
        /// 备注
        /// </summary>
        public string Remark { get; set; }
    }
    public class QueryStudentTrainingRecordListInput
    {

    }

    public class AddStudentTrainingRecordInput : StudentTrainingRecordInput
    {
    }

    public class DeleteStudentTrainingRecordInput
    {
        /// <summary>
        /// Id
        /// </summary>
        [Required(ErrorMessage = "Id不能为空")]
        public long Id { get; set; }
    }

    public class UpdateStudentTrainingRecordInput : AddStudentTrainingRecordInput
    {
        /// <summary>
        /// Id
        /// </summary>
        [Required(ErrorMessage = "Id不能为空")]
        public override long Id { get; set; }
    }

    public class QueryStudentTrainingRecordInput : DeleteStudentTrainingRecordInput
    {

    }
}
