using Magic.Core;
using System;

namespace Magic.Application.Service.Prebook.Dto
{
    public class AddPreAppointmentInput
    {
        /// <summary>
        /// 学生id
        /// </summary>           
        public long Student_Id { get; set; }

        /// <summary>
        /// 排课计划Id
        /// </summary>           
        public long CoursePlan_Id { get; set; }

        /// <summary>
        /// 预约日期
        /// </summary>           
        public DateTime AppointmentDate { get; set; }

        /// <summary>
        /// 课程设置id
        /// </summary>           
        public long CourseSettings_Id { get; set; }

        /// <summary>
        /// 课程Id
        /// </summary>           
        public long Course_Id { get; set; }

    }

    public class DeletePreAppointmentInput
    {
        /// <summary>
        /// 练车预约表id
        /// </summary>
        public long Id { get; set; }
    }

    public class GetPreAppointmentInput : PageInputBase
    {
        /// <summary>
        /// 姓名
        /// </summary>           
        public string Name { get; set; }

        /// <summary>
        /// 分店Id
        /// </summary>           
        public long? Branch_Id { get; set; }

        /// <summary>
        /// 预约日期
        /// </summary>           
        public DateTime StartAppointmentDate { get; set; }

        /// <summary>
        /// 预约日期
        /// </summary>           
        public DateTime EndAppointmentDate { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int? Status { get; set; }

        /// <summary>
        /// 课程编号
        /// </summary>
        public int? Code { get; set; }
    }

    public class PreAppointmentDetailInput : DeletePreAppointmentInput
    {

    }

    public class UpdatePreAppointmentInput : AddPreAppointmentInput
    {
        /// <summary>
        /// 练车预约表id
        /// </summary>
        public long Id { get; set; }
    }

    public class GetPreCourseplanInfoInput
    {
        /// <summary>
        /// 课程计划id
        /// </summary>
        public long CourseplanId { get; set; }
    }

    public class GetCourseTimeInput
    {
        /// <summary>
        /// 课程计划id
        /// </summary>
        public long CourseplanId { get; set; }

        /// <summary>
        /// 预约日期
        /// </summary>           
        public DateTime AppointmentDate { get; set; }
    }

    public class GetCourseInput
    {
        /// <summary>
        /// 预约日期
        /// </summary>           
        public DateTime AppointmentDate { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 时间计划id
        /// </summary>
        public long TimePlanId { get; set; }
    }

    public class ExportPreAppointmentInput : GetPreAppointmentInput
    {
        /*        /// <summary>
                /// 状态
                ///                 ///                 /// </summary>           
                public int? Status { get; set; }*/
    }
}
