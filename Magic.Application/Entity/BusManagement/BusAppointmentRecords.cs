namespace Magic.Application.Entity.BusManagement
{
    ///<summary>
    ///大巴预约表
    ///</summary>
    [SugarTable("bus_appointment_records", "大巴预约表")]
    [SugarIndex("IX_StudentId", nameof(Student_Id), OrderByType.Asc)]
    public partial class BusAppointmentRecords : DEntityDataTenant<long>
    {
        /// <summary>
        /// 学生id
        /// </summary>           
        public long Student_Id { get; set; }

        /// <summary>
        /// 大巴排班id
        /// </summary>           
        public long BusScheduling_Id { get; set; }

        /// <summary>
        /// 预约日期
        /// </summary>           
        public DateTime BusAppointmentDate { get; set; }

        /// <summary>
        /// 停靠点Id
        /// </summary>           
        public long Stop_Id { get; set; }

        /// <summary>
        /// 状态
        /// </summary>           
        public int Status { get; set; }

        /// <summary>
        /// 是否限约
        /// </summary>           
        public int IsLimited { get; set; }

    }
}
