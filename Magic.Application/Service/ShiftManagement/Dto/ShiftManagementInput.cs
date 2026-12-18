using Magic.Application.Entity.ShiftManagement;
using Magic.Core;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace Magic.Application.Service.ShiftManagement.Dto
{
    public class ShiftManagementInput : PageInputBase
    {
        /// <summary>
        /// 班次名称
        /// </summary>
        public string ShiftName { get; set; }

        /// <summary>
        /// 状态 0为未启用
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 班次类型
        /// </summary>   
        public int ShiftType { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedTime { get; set; }


    }

    public class GetShiftTimeInput
    {
        /// <summary>
        /// 班次管理Id
        /// </summary>
        public long Management_Id { get; set; }
    }

    public class Rules
    {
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
        /// 可预约天数
        /// </summary>           
        public int DayAppointmentNumber { get; set; }
    }

    public class AddshiftmanagementInput : Rules
    {

        /// <summary>
        /// 班次名称
        /// </summary>   
        public string ShiftName { get; set; }

        /// <summary>
        /// 班次类型
        /// </summary>   
        public int ShiftType { get; set; }

        /// <summary>
        /// 状态 0为未启用
        /// </summary>
        public int Status { get; set; }

        public List<ManagementStreetTown> ManagementStreetTowns { get; set; }

        public List<WeekPlan> WeekPlans { get; set; }
    }

    public class ManagementStreetTown
    {
        /// <summary>
        /// 街镇id
        /// </summary>
        public long StreetTown_Id { get; set;}
    }

    public class WeekPlan
    {
        /// <summary>
        /// 星期名
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 状态 0为未启用
        /// </summary>
        public int WeekPlanStatus { get; set; }

        /// <summary>
        /// 班次时间
        /// </summary>
        public List<StartTimeList> StartTimes { get; set; }
    }

    public class StartTimeList
    {
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 提前预约时间
        /// </summary>           
        public float CanAppointmentTime { get; set; }
    }

    public class DeleteshiftmanagementInput
    {
        /// <summary>
        /// 排班管理id
        /// </summary>
        public long Id { get; set; }
    }

    public class ShiftManagementDetailInput
    {
        /// <summary>
        /// 排班管理id
        /// </summary>
        public long Id { get; set; }
    }

    public class StartTimeOutput
    {
        /// <summary>
        /// 排班时间id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 班车时间
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 提前预约时间
        /// </summary>           
        public float CanAppointmentTime { get; set; }
    }

    public class WeekPlanOutput
    {
        /// <summary>
        /// 排班星期id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 星期名
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 状态 0为未启用
        /// </summary>
        public int WeekPlanStatus { get; set; }

        public List<StartTimeOutput> StartTimes { get; set; }
    }

    public class ShiftManagementDetailOutput : Rules
    {
        /// <summary>
        /// 排班管理id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 班次名称
        /// </summary>   
        public string ShiftName { get; set; }

        /// <summary>
        /// 班次类型
        /// </summary>   
        public int ShiftType { get; set; }

        /// <summary>
        /// 状态 0为未启用
        /// </summary>
        public int? Status { get; set; }

        public List<ManagementStreetTownOutput> ManagementStreetTowns { get; set; }

        public List<WeekPlanOutput> WeekPlans { get; set; }
    }

    public class ManagementStreetTownOutput : ManagementStreetTown
    {
        /// <summary>
        /// 街镇名
        /// </summary>
        public string Name { get; set; }
    }

    public class UpdateShiftManagementInput : Rules
    {
        /// <summary>
        /// 排班管理id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 班次名称
        /// </summary>   
        public string ShiftName { get; set; }

        /// <summary>
        /// 班次类型
        /// </summary>   
        public int ShiftType { get; set; }

        /// <summary>
        /// 状态 0为未启用
        /// </summary>
        public int? Status { get; set; }

        public List<ManagementStreetTown> ManagementStreetTowns { get; set; }

        public List<WeekPlanOutput> WeekPlans { get; set; }

    }

    public class UpdateShiftTimeInput
    {
        public long Management_Id { get; set; }

        public List<StartTimeList> StartTimes { get; set; }
    }

    public class DeleteShiftTimeInput
    {
        /// <summary>
        /// 排班管理id
        /// </summary>
        public long Id { get; set; }

    }

    public class Time
    {
        public DateTime StartTime { get; set; }
    }

    public class UpdateShiftManagementStatusInput
    {

        /// <summary>
        /// 班次管理Id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 班次类型
        /// </summary>   
        public int ShiftType { get; set; }

        /// <summary>
        /// 状态 0为未启用
        /// </summary>
        public int? Status { get; set; }
    }

    public class GetNotScheduledStreetTownInput
    {
        /// <summary>
        /// 班次类型
        /// </summary>   
        [Required]
        public int ShiftType { get; set; }
    }
}

