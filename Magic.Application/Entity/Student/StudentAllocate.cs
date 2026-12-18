using System;
using SqlSugar;
using System.ComponentModel;
namespace Magic.Application.Entity
{
    /// <summary>
    /// 学员分教练记录
    /// </summary>
    [SugarTable("studentallocate")]
    [Description("学员分教练记录")]
    public class StudentAllocate  : DEntityDataTenant<long>
    {
        /// <summary>
        /// 科目类型
        /// </summary>
        public Subject Subject { get; set; }
        /// <summary>
        /// 学生Id
        /// </summary>
        public long StudentId { get; set; }
        /// <summary>
        /// 分配教练员工ID
        /// </summary>
        public long CoachId { get; set; }
        /// <summary>
        /// 分配类型：1实车，0模拟机
        /// </summary>
        public int DeviceType { get; set; }
        /// <summary>
        /// 首次上车时间
        /// </summary>
        public DateTime StartTime { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        [SugarColumn(Length = 100, IsNullable = true)]
        public string Remark { get; set; }
    }
}