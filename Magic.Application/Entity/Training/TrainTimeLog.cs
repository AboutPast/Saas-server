namespace Magic.Application.Entity.Student
{
    /// <summary>
    /// 学员训练时长增减记录
    /// </summary>
    [SugarTable(TableName = "train_time_log")]
    [SugarIndex("IX_StudentId_Iat_StartTime",
new[] { nameof(StudentId), nameof(Iat), nameof(StartTime) },
new[] { OrderByType.Asc, OrderByType.Asc, OrderByType.Asc })]
    [SugarIndex("IX_CreatedUserName_TrainTime_Id",
    nameof(CreatedUserName), OrderByType.Asc,
    nameof(TrainTime), OrderByType.Asc,
    nameof(Id), OrderByType.Desc)]
    public class TrainTimeLog : DEntityDataTenant<long>
    {
        /// <summary>
        /// 学生ID
        /// </summary>
        public long StudentId { get; set; }

        /// <summary>
        /// 设备ID
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public long? DeviceId { get; set; }

        /// <summary>
        /// 开始训练时间
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 结束训练时间
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 本次训练总时间
        /// </summary>
        [SugarColumn(IsNullable = true)]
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
        /// jwt签发时间
        /// </summary>
        public int Iat { get; set; }
    }
}