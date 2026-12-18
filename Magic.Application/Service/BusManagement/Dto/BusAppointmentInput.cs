using Magic.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Magic.Application.Service.BusManagement.Dto
{
    public class AddBusAppointmentInput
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
        /// 大巴规则id
        /// </summary>           
        public long Rules_Id { get; set; }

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
    }

    public class DeleteBusAppointmentInput
    {
        /// <summary>
        /// 大巴预约Id
        /// </summary>
        public long Id { get; set; }
    }

    public class GetBusAppointmentInput : PageInputBase
    {
        /// <summary>
        /// 名称
        /// </summary>           
        public string Name { get; set; }

        /// <summary>
        /// 接送类型
        /// </summary>           
        public int? BusType { get; set; }

        /// <summary>
        /// 预约日期
        /// </summary>           
        public DateTime BusAppointmentDate { get; set; }

        /// <summary>
        /// 路线名称
        /// </summary>           
        public string RouteName { get; set; }
    }

    public class BusAppointmentDetailInput : DeleteBusAppointmentInput
    {

    }

    public class UpdateBusAppointmentInput : AddBusAppointmentInput
    {
        /// <summary>
        /// 大巴预约Id
        /// </summary>
        public long Id { get; set; }
    }

    public class UpdateBusAppointmentStatusInput
    {
        /// <summary>
        /// 大巴预约Id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 状态
        /// </summary>           
        public int Status { get; set; }
    }

    public class GetBusSurpusInput
    {
        /// <summary>
        /// 大巴排班Id
        /// </summary>
        [Required]
        public long Id { get; set; }

        /// <summary>
        /// 预约日期
        /// </summary>     
        [Required]
        public DateTime BusAppointmentDate { get; set; }
    }

    public class BusSurpusOutput
    {
        public int BusSurpus { get; set; }
    }

    public class QueryBusSchedulingListInput
    {
        /// <summary>
        /// 预约日期
        /// </summary>   
        [Required]
        public DateTime BusAppointmentDate { get; set; }
    }

    public class QueryBusSchedulingListOutput
    {
        public List<BusScheduling> BusSchedulings { get; set; }
    }

    public class BusScheduling
    {
        /// <summary>
        /// 大巴排班Id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 路线名称
        /// </summary>           
        public string RouteName { get; set; }
    }

}
