using Magic.Core;
using System;
using System.ComponentModel.DataAnnotations;

namespace Magic.Application.Service.Student.Dto
{
    public class StudentCurPractiseItemInput : PageInputBase
    {
        public virtual long Id { get; set; }
        /// <summary>
        /// 学生Id
        /// </summary>
        public long StudentId { get; set; }
        /// <summary>
        /// 设备Id
        /// </summary>
        public string DeviceId { get; set; }
        /// <summary>
        /// 练习项目类型
        /// </summary>
        public string Practise { get; set; }
        /// <summary>
        /// 练习开始时间
        /// </summary>
        public DateTime PractiseStartTime { get; set; }
        /// <summary>
        /// 练习结束时间
        /// </summary>
        public DateTime PractiseEndTime { get; set; }
        /// <summary>
        /// 是否完成练习
        /// </summary>
        public int IsFinish { get; set; }
        ///// <summary>
        ///// 产品编号
        ///// </summary>
        //public string ProductNum { get; set; }
        ///// <summary>
        ///// 产品型号
        ///// </summary>
        //public string ProductType { get; set; }
    }
    public class AddStudentCurPractiseItemInput : StudentCurPractiseItemInput
    {

    }

    public class DeleteStudentCurPractiseItemInput
    {
        /// <summary>
        /// Id
        /// </summary>
        [Required(ErrorMessage = "Id不能为空")]
        public long Id { get; set; }
    }

    public class UpdateStudentCurPractiseItemInput : AddStudentCurPractiseItemInput
    {
        /// <summary>
        /// Id
        /// </summary>
        [Required(ErrorMessage = "Id不能为空")]
        public override long Id { get; set; }
    }

    public class QueryStudentCurPractiseItemInput : DeleteStudentCurPractiseItemInput
    {

    }
}
