using Magic.Application.Entity.Prebook;
using Magic.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Service.Prebook.Dto
{
    public class AddPlanInput
    {

        /// <summary>
        /// 名称
        /// </summary>           
        public string Name { get; set; }

        /// <summary>
        /// 分店Id
        /// </summary>           
        public long Branch_Id { get; set; }

        /// <summary>
        /// 首次发布
        /// </summary>           
        public int FirstRelease { get; set; }

        /// <summary>
        /// 开始日期
        /// </summary>           
        public DateTime StartDate { get; set; }

        /// <summary>
        /// 结束日期
        /// </summary>           
        public DateTime EndDate { get; set; }

        /// <summary>
        /// 是否永久
        /// </summary>           
        public int IsForever { get; set; }

        /// <summary>
        /// 状态
        /// </summary>           
        public int Status { get; set; }

        public List<Courseplanlot> Courseplanlot { get; set; }
    }

    public class Courseplanlot
    {

        /// <summary>
        /// 状态
        /// </summary>           
        public int? Status { get; set; }

        /// <summary>
        /// 星期
        /// </summary>           
        public string Week { get; set; }

        /// <summary>
        /// 时间段Id
        /// </summary>           
        public long PreTimePlanId { get; set; }
    }

    public class DeletePlanInput
    {
        /// <summary>
        /// 排课计划id
        /// </summary>
        public long Id { get; set; }
    }

    public class GetPlanInput : PageInputBase
    {
        /// <summary>
        /// 名称
        /// </summary>           
        public string Name { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }
    }

    public class PreCoursePlanDetailInput
    {
        /// <summary>
        /// 计划id
        /// </summary>
        public long Id { get; set; }
    }

    public class CourseplanlotOut
    {
        public long Id { get; set; }

        public long PreTimePlanId { get; set; }

        /// <summary>
        /// 状态
        /// </summary>           
        public int? Status { get; set; }

        /// <summary>
        /// 星期
        /// </summary>           
        public string Week { get; set; }

        public List<Course> Courses { get; set; }
    }

    public class QueryPreCoursesettingsInput
    {
        /// <summary>
        /// 预约时间表id
        /// </summary>
        public long Id { get; set; }
    }

    public class Course
    {

        /// <summary>
        /// 课程开始时间
        /// </summary>
        public string StartTime { get; set; }

        /// <summary>
        /// 课程结束时间
        /// </summary>
        public string EndTime { get; set; }

        /// <summary>
        /// 可预约人数
        /// </summary>
        public int Number { get; set; }

        /// <summary>
        /// 课程编码
        /// </summary>
        public int Code { get; set; }

    }

    public class PreCoursePlanDetailOutput
    {
        /// <summary>
        /// 计划的id
        /// </summary>
        public long CoursePlan_Id { get; set; }

        /// <summary>
        /// 名称
        /// </summary>           
        public string Name { get; set; }

        /// <summary>
        /// 首次发布
        /// </summary>           
        public int FirstRelease { get; set; }

        /// <summary>
        /// 开始日期
        /// </summary>           
        public DateTime StartDate { get; set; }

        /// <summary>
        /// 结束日期
        /// </summary>           
        public DateTime EndDate { get; set; }

        /// <summary>
        /// 分店Id
        /// </summary>           
        public long Branch_Id { get; set; }

        /// <summary>
        /// 是否永久
        /// </summary>           
        public int IsForever { get; set; }

        /// <summary>
        /// 状态
        /// </summary>           
        public int Status { get; set; }

        public List<CourseplanlotOut> Courseplanlot { get; set; }

    }

    public class UdateCourseplanlot : Courseplanlot
    {
        public long Id { get; set; }
    }

    public class UpdateCoursePlan
    {
        public long Id { get; set; }
        /// <summary>
        /// 名称
        /// </summary>           
        public string Name { get; set; }

        /// <summary>
        /// 首次发布
        /// </summary>           
        public int FirstRelease { get; set; }

        /// <summary>
        /// 开始日期
        /// </summary>           
        public DateTime StartDate { get; set; }

        /// <summary>
        /// 结束日期
        /// </summary>           
        public DateTime EndDate { get; set; }

        /// <summary>
        /// 分店Id
        /// </summary>           
        public long Branch_Id { get; set; }

        /// <summary>
        /// 是否永久
        /// </summary>           
        public int IsForever { get; set; }

        /// <summary>
        /// 状态
        /// </summary>           
        public int Status { get; set; }

        public List<UdateCourseplanlot> Courseplanlot { get; set; }
    }
}
