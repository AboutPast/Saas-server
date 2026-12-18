namespace Magic.Application.Entity.BusManagement
{
    ///<summary>
    ///大巴路线表
    ///</summary>
    [SugarTable("bus_routes", "大巴路线表")]
    public partial class BusRoutes : DEntityDataTenant<long>
    {
        /// <summary>
        /// 路线名称
        /// </summary>           
        [SugarColumn(Length = 50, IsNullable = true)]
        public string RouteName { get; set; }

        /// <summary>
        /// 接送类型
        /// </summary>           
        public int BusType { get; set; }

        /// <summary>
        /// 时间段开始时间
        /// </summary>           
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 时间段结束时间
        /// </summary>           
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 备注
        /// </summary>           
        [SugarColumn(Length = 50, IsNullable = true)]
        public string Remark { get; set; }

        /// <summary>
        /// 状态
        /// </summary>           
        public int Status { get; set; }
    }
}