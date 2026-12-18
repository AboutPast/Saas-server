using System;
using System.ComponentModel.DataAnnotations;
using Magic.Application.Entity.Student;

namespace Magic.Application.Service.Training.Dto
{
    /// <summary>
    /// 获取训练时长记录列表输入
    /// </summary>
    public class GetTrainTimeLogInput : PageInputBase
    {
        /// <summary>
        /// 开始创建时间
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 结束创建时间
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 学员ID/姓名/手机
        /// </summary>
        public string StudentName { get; set; }

        /// <summary>
        /// 说明
        /// </summary>
        public string Remark { get; set; }
    }

    public class GetTrainTimeLogOutput : TrainTimeLog
    {
        /// <summary>
        /// 设备名称
        /// </summary>
        public string DeviceName { get; set; }
    }

    public class GetTrainTimeLogStatsInput
    {
        /// <summary>
        /// 开始创建时间
        /// </summary>
        public DateTime? BeginDate { get; set; }

        /// <summary>
        /// 结束创建时间
        /// </summary>
        public DateTime? EndDate { get; set; }

        ///// <summary>
        ///// 学员ID/姓名/手机
        ///// </summary>
        //public string StudentName { get; set; }

        /// <summary>
        /// 说明
        /// </summary>
        [Required]
        public string Remark { get; set; }

        /// <summary>
        /// 需要汇总的驾校
        /// </summary>
        public List<long> TenantIds { get; set; }
    }

    public class GetTrainTimeLogStatsOutput
    {
        /// <summary>
        /// 开始创建时间
        /// </summary>
        public string Date { get; set; }

        /// <summary>
        /// 结束创建时间
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 驾校ID
        /// </summary>
        public long TenantId { get; set; }
    }

    /// <summary>
    /// 获取租户库存增加记录输入
    /// </summary>
    public class GetTrainInventoryLogInput : PageInputBase
    {
        /// <summary>
        /// 租户ID
        /// </summary>
        public long TenantId { get; set; }
    }

    /// <summary>
    /// 添加训练时长记录输入
    /// </summary>
    public class AddTrainTimeLogInput
    {
        ///// <summary>
        ///// 学生ID
        ///// </summary>
        //public long StudentId { get; set; }

        /// <summary>
        /// 开始训练时间
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 结束训练时间
        /// </summary>
        public DateTime EndTime { get; set; }

        ///// <summary>
        ///// 本次训练总时间
        ///// </summary>
        //public TimeSpan? TrainTime { get; set; }

        ///// <summary>
        ///// 时长增减值
        ///// </summary>
        //public int AddMinute { get; set; }

        ///// <summary>
        ///// 模拟训练剩余时长-分钟
        ///// </summary>
        //public int TrainLeftMinute { get; set; }

        ///// <summary>
        ///// 说明
        ///// </summary>
        //public string Remark { get; set; }
    }

    /// <summary>
    /// 更新训练时长记录输入
    /// </summary>
    public class UpdateTrainTimeLogInput
    {
        /// <summary>
        /// 记录ID
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 学生ID
        /// </summary>
        public long StudentId { get; set; }

        /// <summary>
        /// 开始训练时间
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 结束训练时间
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 本次训练总时间
        /// </summary>
        public TimeSpan? TrainTime { get; set; }

        /// <summary>
        /// 时长增减值
        /// </summary>
        public int AddMinute { get; set; }

        /// <summary>
        /// 模拟训练剩余时长-分钟
        /// </summary>
        public int TrainLeftMinute { get; set; }

        /// <summary>
        /// 说明
        /// </summary>
        public string Remark { get; set; }
    }

    /// <summary>
    /// 赠送时长
    /// </summary>
    public class AddTrainFreeInput
    {
        /// <summary>
        /// 学生ID
        /// </summary>
        public long StudentId { get; set; }

        /// <summary>
        /// 时长增减值
        /// </summary>
        public int AddMinute { get; set; }
    }

    /// <summary>
    /// 删除训练时长记录输入
    /// </summary>
    public class DeleteTrainTimeLogInput
    {
        /// <summary>
        /// 记录ID
        /// </summary>
        public long Id { get; set; }
    }

    /// <summary>
    /// 训练时长记录详情输入
    /// </summary>
    public class TrainTimeLogDetailInput
    {
        /// <summary>
        /// 记录ID
        /// </summary>
        public long Id { get; set; }
    }

    /// <summary>
    /// 训练时长记录输出
    /// </summary>
    public class TrainTimeLogOutput
    {
        /// <summary>
        /// 记录ID
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 学生ID
        /// </summary>
        public long StudentId { get; set; }

        /// <summary>
        /// 开始训练时间
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 结束训练时间
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 本次训练总时间
        /// </summary>
        public TimeSpan? TrainTime { get; set; }

        /// <summary>
        /// 时长增减值
        /// </summary>
        public int AddMinute { get; set; }

        /// <summary>
        /// 模拟训练剩余时长-分钟
        /// </summary>
        public int TrainLeftMinute { get; set; }

        /// <summary>
        /// 说明
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime? UpdatedTime { get; set; }
    }

    /// <summary>
    /// 开始训练输入
    /// </summary>
    public class BeginTrainInput
    {
        /// <summary>
        /// 学员是否需要计时
        /// </summary>
        public bool JiShi { get; set; }

        /// <summary>
        /// 2:科目二 3:科目三
        /// </summary>
        public int Type { get; set; } = 3;
    }
}
