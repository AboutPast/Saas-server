using Magic.Application.Service.Prebook.Dto;
using Magic.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Service.Wechat.Dto
{
    public class AddWechatPracticeInput
    {
        /// <summary>
        /// 学生id
        /// </summary>           
        public long Student_Id { get; set; }

        /// <summary>
        /// 时间计划id
        /// </summary>
        public long TimePlanId { get; set; }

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

        /// <summary>
        /// 练车地点
        /// </summary>           
        public string TrainingLocation { get; set; }
    }

    public class InspectionCourseEnrollmentInput: AddWechatPracticeInput
    {
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime StartTime { get; set; }
    }

    public class GetWPreCourseplanInput
    {
        /// <summary>
        /// 课程计划id
        /// </summary>
        public long CourseplanId { get; set; }
    }

    public class GetWPreCourseplanOutput
    {
        public string StartDate { get; set; }
        public string EndDate { get; set; }
    }

    public class GetWCourseTimeInput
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

    public class GetWechatBranchNameOutput
    {
        public long CourseplanId { get; set; }
        public long BranchId { get; set; }
        public string Name { get; set; }
    }

    public class GetWeChatCourseInput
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

    public class GetLessonInput : GetCourseTimeInput
    {

    }

    public class GetLessonOutput
    {
        public long PreTimePlanId { get; set; }
        public List<CoursesList> Courses { get; set; }
    }
    public class CoursesList
    {
        public string Value { get; set; }
        public string Code { get; set; }
    }
    public class GetlessonTimeInput
    {
        public int Code { get; set; }

        public long TimePlanId { get; set; }

        public DateTime AppointmentDate { get; set; }

        public bool IsEndDate { get; set; }
    }

    public class GetlessonTimeOutput
    {
        public string StartTime { get; set; }
        public string EndTime {  get; set; }
        public long CourseSettingsId {  get; set; }
        public long CourseId {  get; set; }
        public int Remainder {  get; set; }
        public bool IsEnable { get; set; } = true;
    }

    public class WechatGetPreRulesInput
    {
        /// <summary>
        /// 学生id
        /// </summary>        
        [Required]
        public long Student_Id { get; set; }
    }

    public class WechatUpdatePreStatusInput
    {
        /// <summary>
        /// 预约表id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 取消原因
        /// </summary>
        public string Cause { get; set; }
    }

    public class WechatDetailInput
    {
        /// <summary>
        /// 预约表id
        /// </summary>
        public long Id { get; set; }
    }

    public class WechatPracticeDetail
    {
        public string TrainingLocation { get; set; }
        public string AppointmentDate { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string Phone { get; set; }
        public string Name { get; set; }
        public string Branch { get; set; }
        public string Course { get; set; }
        public float CancelAppointmentTime { get; set; }
    }

    public class WechatCancelPractice : WechatPracticeDetail
    {
        /// <summary>
        /// 取消原因
        /// </summary>
        public string Cause { get; set; }
    }

    public class WechatPracticeRecordInput : PageInputBase
    {
        /// <summary>
        /// 练车预约状态 0已取消 1已预约
        /// </summary>
        [Required]
        public int? Status { get; set; }

        /// <summary>
        /// 学生id
        /// </summary>
        [Required]
        public long Id { get; set; }
    }


}
