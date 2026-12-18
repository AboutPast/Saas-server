using SqlSugar;
using System;

namespace Magic.Application.Entity.ShiftManagement
{
    ///<summary>
    ///预约记录表
    ///</summary>
    [SugarTable("shift_appointment_record", "预约记录表")]
    public  class ShiftAppointmentRecords  : DEntityDataTenant<long>
    {
        /// <summary>
        /// 排班记录表id
        /// </summary>           
        public long Records_Id { get; set; }

        /// <summary>
        /// 规则id
        /// </summary>           
        public long Rules_Id { get; set; }

        /// <summary>
        /// 学生id
        /// </summary>           
        public long Student_Id { get; set; }

        /// <summary>
        /// 接送类型
        /// </summary>           
        public int TransferType { get; set; }

        /// <summary>
        /// 预约日期
        /// </summary>           
        public DateTime AppointmentDate { get; set; }

        /// <summary>
        /// 预约时间
        /// </summary>           
        public DateTime AppointmentTime { get; set; }

        /// <summary>
        /// 目的地
        /// </summary>           
        [SugarColumn(Length = 50, IsNullable = true)]
        public string Destination { get; set; }

        /// <summary>
        /// 上车街镇Id
        /// </summary>           
        public long StreetTown_Id { get; set; }

        /// <summary>
        /// 上车站点Id
        /// </summary>           
        public long Site_Id { get; set; }

        /// <summary>
        /// 上车地点
        /// </summary>           
        [SugarColumn(ColumnDataType = "text", IsNullable = true)]
        public string PickupLocation { get; set; }

        /// <summary>
        /// 班车时间id
        /// </summary>           
        public long ShiftTime_Id { get; set; }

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