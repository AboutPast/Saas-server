namespace Magic.Application.Entity.BusManagement
{
    ///<summary>
    ///大巴规则表
    ///</summary>
    [SugarTable("bus_rules", "大巴规则表")]
    public partial class BusRules  : DEntityDataTenant<long>
    {
        /// <summary>
        /// 名称
        /// </summary>           
        [SugarColumn(Length = 20)]
        public string Name { get; set; }

        /// <summary>
        /// 规则启用日期
        /// </summary>           
        public DateTime StartDate { get; set; }

        /// <summary>
        /// 是否永久
        /// </summary>           
        public int IsForever { get; set; }

        /// <summary>
        /// 重复类型Id
        /// </summary>           
        public long RepeatType_Id { get; set; }

        /// <summary>
        /// 提前预约时间
        /// </summary>           
        public float CanAppointmentTime { get; set; }

        /// <summary>
        /// 取消预约时间
        /// </summary>           
        public float CancelAppointmentTime { get; set; }

        /// <summary>
        /// 爽约次数
        /// </summary>           
        public int NoShowNumber { get; set; }

        /// <summary>
        /// 禁用天数
        /// </summary>           
        public int DisabledNumber { get; set; }

        /// <summary>
        /// 可预约天数
        /// </summary>           
        public int CanAppointmentDate { get; set; }

        /// <summary>
        /// 当天预约次数
        /// </summary>           
        public int DayAppointmentNumber { get; set; }

        /// <summary>
        /// 状态
        /// </summary>           
        public int Status { get; set; }
    }
}