using Magic.Application.Enum;
using Magic.Core;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime;
using System.Threading.Tasks;

namespace Magic.Application.Service.ShiftManagement.Dto
{
    public class ShiftAppointmentRecordInput : PageInputBase
    {

        /// <summary>
        /// 预约日期
        /// </summary>
        public DateTime StartAppointmentDate { get; set; }
        /// <summary>
        /// 预约日期
        /// </summary>
        public DateTime EndAppointmentDate { get; set; }

        /// <summary>
        /// 学生姓名/身份证号/电话
        /// </summary>
        public string QueryStudent { get; set; }

        /// <summary>
        /// 教练姓名/身份证号/电话
        /// </summary>
        public string QueryCoach { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int? Status { get; set; }
    }

    public class AddShiftAppointmentRecordInput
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
        /// 班车时间id
        /// </summary>           
        public long ShiftTime_Id { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }
    }

    public class DeleteShiftAppointmentRecordInput
    {
        /// <summary>
        /// 预约表id
        /// </summary>
        public long Id { get; set; }
    }

    public class GetRecordOutput
    {
        /// <summary>
        /// 预约表id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 学生id
        /// </summary>
        public long Student_Id { get; set; }

        /// <summary>
        /// 排班表id
        /// </summary>
        public long? Record_Id { get; set; }

        /// <summary>
        /// 学生姓名
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 学生身份证号
        /// </summary>
        public string CardId { get; set; }

        /// <summary>
        /// 学生电话
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// 预约日期
        /// </summary>
        public string AppointmentDate { get; set; }

        /// <summary>
        /// 预约时间
        /// </summary>
        public string AppointmentTime { get; set; }

        /// <summary>
        /// 班车车牌
        /// </summary>
        public string CarNumber { get; set; }

        /// <summary>
        /// 教练名字
        /// </summary>
        public string CoachName { get; set; }

        /// <summary>
        /// 教练电话
        /// </summary>
        public string CoachPhone { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 接送地址
        /// </summary>
        public string PickupLocation { get; set; }

        /// <summary>
        /// 时间id
        /// </summary>
        public long ShiftTime_Id { get;set; }

        /// <summary>
        /// 接送类型
        /// </summary>
        public int TransferType { get; set; }
    }

    public class ShiftAppointmentRecordDetailInput
    {
        /// <summary>
        /// 学生d
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 排班表id
        /// </summary>
        public long Records_Id { get; set; }
    }

    public class QueryWeekPlan
    {
        /// <summary>
        /// 星期名
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 规则Id
        /// </summary>
        public long Rules_Id { get; set; }

        /// <summary>
        /// 预约时间
        /// </summary>
        public List<QueryShiftTime> ShiftTimes { get; set; }
    }

    public class QueryShiftTime
    {
        /// <summary>
        /// 班车时间id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 班车时间
        /// </summary>
        public string StartTime { get; set; }
    }

    public class QueryRecordInput  
    {
        /// <summary>
        /// 预约日期
        /// </summary>
        [Required]
        public DateTime AppointmentDate { get; set; }

        /// <summary>
        /// 预约类型
        /// </summary>
        public int? TransferType { get; set; }

        /// <summary>
        /// 上车街镇Id
        /// </summary>        
        [Required]
        public long StreetTown_Id { get; set; }
    }

    public class ShiftQueryStudentInput
    {
        /// <summary>
        /// 学生编号
        /// </summary>
        public string StudentNum { get; set; }

        /// <summary>
        /// 名字
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 身份证
        /// </summary>
        public string CardId { get; set; }

        /// <summary>
        /// 电话
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// 是否接送
        /// </summary>
        public TransferEnum? IsTransfer { get; set; }
    }

    public class ShiftQueryStudentAddressInput
    {
        public long Id { get; set; }
    }
    
    public class ShiftQueryStudentAddressoutput
    {
        public long StreetTown_Id { get; set; }
        public long Site_Id { get; set; }
        public string PickupLocation { get; set; }
    }

    public class UpdateStatusInput
    {

        /// <summary>
        /// 预约表id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 状态 0表示已取消，1表示已预约
        /// </summary>
        public int Status { get; set; }
    }

    public class ShiftAppointmentRecordDetailOutput
    {

        /// <summary>
        /// 预约表id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 预约日期
        /// </summary>
        public string ShiftDate { get; set; }

        /// <summary>
        /// 排班id
        /// </summary>
        public long Records_Id { get; set; }

        /// <summary>
        /// 时间id
        /// </summary>
        public long ShiftTime_Id { get; set; }

        /// <summary>
        /// 上车地点
        /// </summary>
        public string BoardingLocation { get; set; }

        /// <summary>
        /// 状态 0表示已取消，1表示已预约
        /// </summary>
        public int Status { get; set; }
    }

    public class GetShifRulesInput
    {
        /// <summary>
        /// 预约类型
        /// </summary>
        [Required]
        public int TransferType { get; set; }

        /// <summary>
        /// 上车街镇Id
        /// </summary>        
        [Required]
        public long StreetTown_Id { get; set; }

    }
}
