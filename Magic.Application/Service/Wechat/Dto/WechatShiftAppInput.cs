using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Service.Wechat.Dto
{
    public class WechatGetShiftRulesInput
    {
        /// <summary>
        /// 班次类型
        /// 0代表接，1代表送
        /// </summary>
        [Required]
        public int ShiftType { get; set; }

        /// <summary>
        /// 学生id
        /// </summary>        
        [Required]
        public long Student_Id { get; set; }

        /// <summary>
        /// 上车街镇Id
        /// </summary>  
        [Required]
        public long StreetTown_Id { get; set; }
    }

    public class QueryShiftRecordsInput
    {
        /// <summary>
        ///开始日期
        /// </summary>
        [Required]
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 上车街镇Id
        /// </summary>  
        [Required]
        public long StreetTown_Id { get; set; }

        /// <summary>
        /// 班次类型
        /// </summary>
        [Required]
        public int ShiftType { get; set; }
    }

    public class QueryShiftRecordsOutPut
    {
        /// <summary>
        /// id
        /// </summary>
        public long Id {  get; set; }
        /// <summary>
        /// 规则id
        /// </summary>
        public long Rules_Id { get; set; }
        /// <summary>
        /// 预约时间
        /// </summary>
        public string StartTime { get; set; }
        /// <summary>
        /// 取消时间
        /// </summary>
        public float CanAppointmentTime { get; set; }
    }

    public class ShiftTimesSur
    {
        public long Id { get; set; }
        public string StartTime { get; set; }
        public int Surpus { get; set; }
    }

    public class QueryWechatShiftRecordOutput
    {
        /// <summary>
        /// 排班表id
        /// </summary>
        public long Records_Id { get; set; }

        /// <summary>
        /// 预约表id
        /// </summary>
        public string AppointmentDate { get; set; }

        /// <summary>
        /// 排班时间列表
        /// </summary>
        public List<ShiftTimesSur> ShiftTime { get; set; }

        /// <summary>
        /// 上车地点
        /// </summary>
        public string BoardingLocation { get; set; }
    }

    public class WechatAddShiftRecordsInput
    {

        /// <summary>
        /// 学生id
        /// </summary>
        public long Student_Id { get; set; }

        /// <summary>
        /// 规则id
        /// </summary>           
        public long Rules_Id { get; set; }

        /// <summary>
        /// 预约日期
        /// </summary>
        public DateTime AppointmentDate { get; set; }

        /// <summary>
        /// 预约时间
        /// </summary>
        public DateTime AppointmentTime { get; set; }

        /// <summary>
        /// 上车街镇Id
        /// </summary>           
        public long StreetTown_Id { get; set; }

        /// <summary>
        /// 上车站点Id
        /// </summary>           
        public long Site_Id { get; set; }

        /// <summary>
        /// 班车时间id
        /// </summary>           
        public long ShiftTime_Id { get; set; }

        /// <summary>
        /// 接送类型
        /// </summary>           
        public int TransferType { get; set; }

        /// <summary>
        /// 目的地
        /// </summary>           
        public string Destination { get; set; }

        /// <summary>
        /// 上车地点
        /// </summary>           
        public string PickupLocation { get; set; } = "";

        /// <summary>
        /// 状态 0取消 1预约
        /// </summary>
        public int Status { get; set; }
    }

    public class WechatUpdateShiftStatusInput
    {
        /// <summary>
        /// 预约表id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 取消原因
        /// </summary>
        public string Cause { get; set; }
    }

    public class WechatShiftSigninInput
    {
        /// <summary>
        /// 练车预约表id
        /// </summary>
        [Required]
        public long Id { get; set; }
    }
}
