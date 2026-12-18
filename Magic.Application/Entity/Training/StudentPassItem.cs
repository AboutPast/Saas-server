using System.Linq.Dynamic.Core.Tokenizer;

namespace Magic.Application.Entity.Student
{
    /// <summary>
    /// 学员大模拟器训练明细记录
    /// </summary>
    [SugarTable(TableName = "studentpassitem")]
    [SugarIndex("IX_StudentId", nameof(StudentId), OrderByType.Asc)]
    [SugarIndex("IX_ProjectCategory", nameof(ProjectCategory), OrderByType.Asc)]
    [SugarIndex("IX_ProjectName", nameof(ProjectName), OrderByType.Asc)]
    [SugarIndex("IX_IsDeleted", nameof(IsDeleted), OrderByType.Asc)]
    [SugarIndex("IX_IsPass", nameof(IsPass), OrderByType.Asc)]
    public class StudentPassItem : DEntityDataTenant<long>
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
        /// 项目所属大类
        /// </summary>
        [SugarColumn(Length = 20, IsNullable = true)]
        public string ProjectCategory { get; set; }
        /// <summary>
        /// 项目名称
        /// </summary>
        [SugarColumn(Length = 20, IsNullable = true)]
        public string ProjectName { get; set; }
        /// <summary>
        /// 开始通关时间
        /// </summary>
        public DateTime StartTime { get; set; }
        /// <summary>
        /// 结束通关时间
        /// </summary>
        public DateTime EndTime { get; set; }
        ///// <summary>
        ///// 学员通关行驶总里程
        ///// </summary>
        //[SugarColumn(ColumnDataType = "decimal(10,2)")]
        //public decimal CarTotalMileage { get; set; }
        /// <summary>
        /// 学员在那个场景里通过的项目
        /// </summary>
        [SugarColumn(Length = 100, IsNullable = true)]
        public string SceneName { get; set; }
        /// <summary>
        /// 训练总时间
        /// </summary>
        public TimeSpan TrainTime { get; set; }
        ///// <summary>
        ///// 产品编号
        ///// </summary>
        //[SugarColumn(Length = 40, IsNullable = true)]
        //public string ProductNum { get; set; }
        ///// <summary>
        ///// 产品型号
        ///// </summary>
        //[SugarColumn(Length = 40, IsNullable = true)]
        //public string ProductType { get; set; }
        /// <summary>
        /// 分数
        /// </summary>
        public int Score { get; set; }
        ///// <summary>
        ///// 设备类型 0模拟机 1实车
        ///// </summary>
        //public int DeviceType { get; set; }
        /// <summary>
        /// 是否通过
        /// </summary>
        public bool IsPass { get; set; }

        /// <summary>
        /// 扣分明细
        /// </summary>
        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string DeduceList { get; set; }
    }
}