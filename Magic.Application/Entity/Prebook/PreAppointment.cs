using SqlSugar;
using System;

namespace Magic.Application.Entity.Prebook
{
    ///<summary>
    ///练车预约记录表
    ///</summary>
    [SugarTable("pre_appointment", "练车预约记录表")]
    public partial class PreAppointment  : DEntityDataTenant<long>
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

        /// <summary>
        /// 状态
        /// </summary>           
        public int Status { get; set; }

        /// <summary>
        /// 是否限制
        /// </summary>           
        public int IsLimited { get; set; }

    }
}
