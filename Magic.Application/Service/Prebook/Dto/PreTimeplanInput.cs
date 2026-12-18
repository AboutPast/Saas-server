using Magic.Core;
using System;
using System.Collections.Generic;

namespace Magic.Application.Service.PreBook.Dto
{
    public class PreTimeplan
    {
        /// <summary>
        /// 时间段名称
        /// </summary>           
        public string Name { get; set; }

        /// <summary>
        /// 状态
        /// </summary>           
        public int? Status { get; set; }
    }

    public class AddPreTimeplanInput : PreTimeplan
    {
        public List<CourseSetting> CourseSettings { get; set; }
    }

    public class CourseSetting
    {

        /// <summary>
        /// 时间段开始时间
        /// </summary>           
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 时间段结束时间
        /// </summary>           
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 状态
        /// </summary>           
        public int? CourseStatus { get; set; }

        /// <summary>
        /// 人数
        /// </summary>           
        public int Number { get; set; }

        /// <summary>
        /// 课程
        /// </summary>           
        public List<Precourse> PreCourses { get; set; }
    }

    public class Precourse
    {
        public long Id { get; set; }

        /// <summary>
        /// 课程编号
        /// </summary>
        public int Code { get; set; }

        /// <summary>
        /// 课程编码
        /// </summary>
        public string DictCode { get; set; }
    }

    public class DeletePreTimeplanInput
    {
        /// <summary>
        /// 时间段id
        /// </summary>
        public long Id { get; set; }
    }

    public class DeleteCourseSettingsInput
    {
        /// <summary>
        /// 课程设计表id
        /// </summary>
        public long Id { get; set; }
    }

    public class GetPreTimeplanInput : PageInputBase
    {

    }

    public class PreTimeplanDetailInput
    {
        /// <summary>
        /// 预约时间表id
        /// </summary>
        public long Id { get; set; }
    }

    public class UpdateCourseSettings : CourseSetting
    {
        /// <summary>
        /// 课程设计表id
        /// </summary>
        public long Id { get; set; }
    }

    public class PreTimeplanDetailOutput : PreTimeplan
    {
        /// <summary>
        /// 预约时间表id
        /// </summary>
        public long Id { get; set; }

        public List<UpdateCourseSettings> CourseSettings { get; set; }
    }

    public class UpdatePreTimeplanInput : PreTimeplan
    {
        /// <summary>
        /// 课程设计表id
        /// </summary>
        public long Id { get; set; }

        public List<UpdateCourseSettings> CourseSettings { get; set; }
    }

    public class UpdateTimeplanStatusInput
    {
        /// <summary>
        /// 时段表id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 状态 0为未启用
        /// </summary>
        public int Status { get; set; }
    }
}