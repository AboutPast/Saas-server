using Magic.Application.Entity;
using Magic.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Security.Policy;

namespace Magic.Application.Service.ShiftManagement.Dto
{
    public class ShiftSchedulingRecordsInput : PageInputBase
    {
        /// <summary>
        /// 车牌号
        /// </summary>
        public string CarNumber { get; set; }

        /// <summary>
        /// 名字
        /// </summary>
        public string Name { get; set; }
    }
    public class ShiftCarInfoInput
    {
        /// <summary>
        /// 车类型
        /// </summary>
        [Required]
        public string UseType { get; set; }
    }

    public class AddShiftSchedulingRecordsInput
    {

        /// <summary>
        /// 车俩Id
        /// </summary>
        public long Car_Id { get; set; }

        /// <summary>
        /// 教练id
        /// </summary>
        public long Coach_Id { get; set; }

    }

    public class DeleteShiftSchedulingRecordsInput
    {
        /// <summary>
        /// 排班id
        /// </summary>
        public long Id { get; set; }
    }
    public class ShiftSchedulingRecordsDetailInput
    {
        /// <summary>
        /// 排班id
        /// </summary>
        public long Id { get; set; }
    }

    public class Timelist
    {
        /// <summary>
        /// 班车时间
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 剩余座位
        /// </summary>
        public int Surplus { get; set; }
    }
    public class TimeSurpusInput
    {
        /// <summary>
        /// 排班id
        /// </summary>
        public long Id { get; set; }
        /// <summary>
        /// 排班管理id
        /// </summary>
        public long Management_Id { get; set; }
    }
    public class UpdateShiftSchedulingRecordsInput
    {
        /// <summary>
        /// 班次id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 车俩Id
        /// </summary>
        public long Car_Id { get; set; }

        /// <summary>
        /// 教练id
        /// </summary>
        public long Coach_Id { get; set; }  
    }
}
