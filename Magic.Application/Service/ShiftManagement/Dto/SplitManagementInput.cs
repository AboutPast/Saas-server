using Magic.Core;
using MiniExcelLibs.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Service.ShiftManagement.Dto
{
    public class GetAppointmentRecordInput : PageInputBase
    {
        /// <summary>
        /// 接送类型
        ///         /// 0表示接，1表示送
        /// </summary>           
        public int? TransferType { get; set; }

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
        public string Destination { get; set; }

        /// <summary>
        /// 上车街镇Id
        /// </summary>           
        public long? StreetTown_Id { get; set; }

        /// <summary>
        /// 上车站点Id
        /// </summary>           
        public long? Site_Id { get; set; }

    }

    public class ExportOutput
    {
        [ExcelColumnName("姓名")]
        public string Name { get; set; }

        [ExcelColumnName("手机号")]
        public string Phone { get; set; }

        [ExcelColumnName("接送类型")]
        public string TransferType { get; set; }

        [ExcelColumnName("预约日期")]
        public string AppointmentDate { get; set; }

        [ExcelColumnName("预约时间")]
        public string AppointmentTime { get; set; }

        [ExcelColumnName("目的地")]
        public string Destination { get; set; }

        [ExcelColumnName("街镇")]
        public string StreetTownName { get; set; }

        [ExcelColumnName("车站（居委）")]
        public string SiteName { get; set; }

        [ExcelColumnName("上车地点")]
        public string PickupLocation { get; set; }
    }

    public class GetSplitTimeInput
    {
        /// <summary>
        /// 预约日期
        /// </summary>    
        public DateTime AppointmentDate { get; set; }
    }

    public class GetSchedulingRecordsInput : PageInputBase
    {

        /// <summary>
        /// 教练名称
        /// </summary>           
        public string Name { get; set; }

        /// <summary>
        /// 车牌号码
        /// </summary>           
        public string CarNumber { get; set; }

        /// <summary>
        /// 预约日期
        /// </summary>    
        [Required]
        public DateTime AppointmentDate { get; set; }

        /// <summary>
        /// 预约时间
        /// </summary>   
        [Required]
        public DateTime AppointmentTime { get; set; }
    }

    public class SplitCarInput
    {
        /// <summary>
        /// 排班表id
        /// </summary>
        public long Records_Id { get; set; }

        /// <summary>
        /// 预约日期
        /// </summary>    
        //public DateTime AppointmentDate { get; set; }

        /// <summary>
        /// 预约时间
        /// </summary>   
        //public DateTime AppointmentTime { get; set; }

        public List<long> AppointmentId { get; set; }
    }

    public class Students
    {
        /// <summary>
        /// 预约表id
        /// </summary>
        public long Appointment_Id { get; set; }
    }

    public class AppointmentRecordsDetailInput
    {
        /// <summary>
        /// 排班表id
        /// </summary>
        public long Records_Id { get; set; }

        /// <summary>
        /// 预约日期
        /// </summary>           
        public DateTime AppointmentDate { get; set; }

        /// <summary>
        /// 预约时间
        /// </summary>           
        public DateTime AppointmentTime { get; set; }
    }

    public class CancelSplitInput
    {
        public List<long> AppointmentId { get; set; }
    }
}