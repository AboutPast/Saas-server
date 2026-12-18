using Magic.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Magic.Application.Service.BusManagement.Dto
{
    public class BusRoute
    {
        /// <summary>
        /// 路线名称
        /// </summary>           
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
        public string Remark { get; set; }

        /// <summary>
        /// 状态
        /// </summary>           
        public int? Status { get; set; }
    }
    public class AddBusRoutesInput : BusRoute
    {

    }

    public class DeleteBusRoutesInput
    {
        /// <summary>
        /// 大巴路线Id
        /// </summary>
        public long Id { get; set; }
    }

    public class GetBusRoutesInput : PageInputBase
    {
        /// <summary>
        /// 路线名称
        /// </summary>           
        public string RouteName { get; set; }

        /// <summary>
        /// 接送类型
        /// </summary>           
        public int? BusType { get; set; }

        /// <summary>
        /// 状态
        /// </summary>           
        public int? Status { get; set; }
    }

    public class BusRoutesDetailInput : DeleteBusRoutesInput
    {

    }

    public class BusRoutesDetailOutput : BusRoute
    {
        /// <summary>
        /// 大巴路线id
        /// </summary>
        [Required]
        public long Id { get; set; }
    }

    public class UpdateBusRoutesInput : BusRoutesDetailOutput
    {

    }
    public class AddBusStopsInput : DeleteBusRoutesInput
    {
        public List<BusStop> BusStops { get; set; }
    }

    public class BusStop
    {
        /// <summary>
        /// 大巴路线Id
        /// </summary>           
        public long Routes_Id { get; set; }

        /// <summary>
        /// 停靠时间
        /// </summary>           
        public DateTime StopTime { get; set; }

        /// <summary>
        /// 停靠地点
        /// </summary>           
        public string Stop { get; set; }
    }

    public class DeleteBusStopsInput
    {
        /// <summary>
        /// 大巴停靠点Id
        /// </summary>
        public long Id { get; set; }
    }

    public class BusStopsDetailInput : PageInputBase
    {
        /// <summary>
        /// 大巴路线Id
        /// </summary>
        [Required]
        public long Id { get; set; }
    }

    public class UpdateBusStopsInput : DeleteBusStopsInput
    {

        /// <summary>
        /// 停靠时间
        /// </summary>           
        public DateTime StopTime { get; set; }

        /// <summary>
        /// 停靠地点
        /// </summary>           
        public string Stop { get; set; }
    }
}
