namespace Magic.Application.Entity.Student
{
    [SugarTable("studentcurpractiseitem")]
    public class StudentCurPractiseItem : DEntityDataTenant<long>
    {
        /// <summary>
        /// 学生Id
        /// </summary>
        public long StudentId { get; set; }
        /// <summary>
        /// 设备Id
        /// </summary>
        [SugarColumn(Length = 36, IsNullable = true)]
        public string DeviceId { get; set; }
        /// <summary>
        /// 练习项目类型
        /// </summary>
        [SugarColumn(Length = 45, IsNullable = true)]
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
        /// <summary>
        /// 产品编号
        /// </summary>
        [SugarColumn(Length = 30, IsNullable = true)]
        public string ProductNum { get; set; }
        /// <summary>
        /// 产品型号
        /// </summary>
        [SugarColumn(Length = 30, IsNullable = true)]
        public string ProductType { get; set; }
    }
}