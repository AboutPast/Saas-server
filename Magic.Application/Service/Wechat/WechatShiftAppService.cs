using FreeRedis;
using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Furion.FriendlyException;
using Magic.Application.Entity.ShiftManagement;
using Magic.Application.Enum;
using Magic.Application.Service.FacialAccess.Dto;
using Magic.Application.Service.Wechat;
using Magic.Application.Service.Wechat.Dto;
using Magic.Core;
using Magic.Core.Service;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Extensions = Magic.Core.Extensions;

/// <summary>
/// 教练车预约管理
/// </summary>
[ApiDescriptionSettings("MiniProgram", Name = "WechatShiftAppintment")]
[AllowAnonymous]
public class WechatShiftAppService : IWechatShiftAppService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<ShiftAppointmentRecords> _shiftAppointmentRecordsRep;
    private readonly SqlSugarRepository<ShiftManagement> _shiftManagementRep;
    private readonly SqlSugarRepository<ShiftAppointmentRules> _shiftAppointmentRulesRep;
    private readonly SqlSugarRepository<CancellationAppointment> _cancellationAppointmentRep;
    private readonly SqlSugarRepository<ShiftManagementStreetTown> _shiftManagementStreetTownRep;
    private readonly SqlSugarRepository<ShiftTime> _shiftTimeRep;
    private readonly IRedisClient _redisClient;

    public WechatShiftAppService(SqlSugarRepository<ShiftAppointmentRecords> shiftAppointmentRecordsRep,
        SqlSugarRepository<ShiftManagement> shiftManagementRep,
        SqlSugarRepository<ShiftAppointmentRules> shiftAppointmentRulesRep,
        SqlSugarRepository<CancellationAppointment> cancellationAppointmentRep,
        SqlSugarRepository<ShiftManagementStreetTown> shiftManagementStreetTownRep,
        SqlSugarRepository<ShiftTime> shiftTimeRep,
        IRedisClient redisClient)
    {
        _shiftAppointmentRecordsRep = shiftAppointmentRecordsRep;
        _shiftManagementRep = shiftManagementRep;
        _shiftAppointmentRulesRep = shiftAppointmentRulesRep;
        _cancellationAppointmentRep = cancellationAppointmentRep;
        _shiftManagementStreetTownRep = shiftManagementStreetTownRep;
        _shiftTimeRep = shiftTimeRep;
        _redisClient = redisClient;
    }

    /// <summary>
    /// 根据日期获取排班信息
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("wechatQueryShiftRecord")]
    public async Task<List<QueryShiftRecordsOutPut>> QueryShiftRecords([FromQuery] QueryShiftRecordsInput input)
    {
        var key = CommonConst.CacheShiftRecordsKey(input.StartTime, input.StreetTown_Id, input.ShiftType);
        var ShiftRecords = await _redisClient.GetAsync<List<QueryShiftRecordsOutPut>>(key);
        if (ShiftRecords == null)
        {
            if (input.StartTime == DateTime.MinValue) { throw Oops.Bah("请选择预约时间"); }
            var shiftmanagement = await _shiftManagementStreetTownRep.Where(u => u.StreetTown_Id == input.StreetTown_Id && u.ShiftType == input.ShiftType && u.IsDeleted == false).FirstAsync();
            var week = input.StartTime.ToString("ddd");
            if (shiftmanagement == null) throw Oops.Bah("该地点没有安排班次");
            ShiftRecords = await _shiftManagementRep.Context.Queryable<ShiftManagement, ShiftWeekPlan, ShiftTime>
                ((sm, sw, st) => sm.Id == shiftmanagement.Management_Id)
                .Where((sm, sw, st) => sw.Management_Id == sm.Id && sw.Name == week && st.WeekPlan_Id == sw.Id)
                .Where((sm, sw, st) => sw.WeekPlanStatus == 1)
                .Select((sm, sw, st) => new QueryShiftRecordsOutPut
                {
                    Id = st.Id,
                    Rules_Id = sm.Rules_Id,
                    StartTime = st.StartTime.ToString("HH:mm"),
                    CanAppointmentTime = st.CanAppointmentTime,
                })
                .ClearFilter()
                .ToListAsync();
            await _redisClient.SetAsync(key, ShiftRecords, Extensions.GetCurDay(input.StartTime).lastTime.Subtract(DateTime.Now));
        }
        return ShiftRecords;
    }

    /// <summary>
    /// 添加接送预约
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("wechatAddShiftRecords")]
    public async Task WechatAddShiftRecords(WechatAddShiftRecordsInput input)
    {
        var isExist = await _shiftAppointmentRecordsRep
            .Where(u => u.Status == (int)PickupEnum.Booking || u.Status == (int)PickupEnum.Finish)
            .AnyAsync(u => u.Student_Id == input.Student_Id && u.AppointmentTime.ToString("HH:mm") == input.AppointmentTime.ToString("HH:mm")
            && u.AppointmentDate.Date == input.AppointmentDate.Date);
        if (isExist) throw Oops.Bah("您已预约过该时段");
        if (input.StreetTown_Id == 0 || input.Site_Id == 0)
        {
            throw Oops.Bah("请填写完整数据");
        }
        // 根据规则判断是否可以预约
        //var CanAppointmentTime = await _shiftTimeRep.Where(u => u.Id == input.ShiftTime_Id).Select(u => u.CanAppointmentTime).FirstAsync();
        var ShiftRecords = await QueryShiftRecords(new QueryShiftRecordsInput
        {
            StartTime = input.AppointmentDate,
            StreetTown_Id = input.StreetTown_Id,
            ShiftType = input.TransferType
        });
        var ShiftTime = ShiftRecords.FirstOrDefault(u => u.Id == input.ShiftTime_Id && u.StartTime == input.AppointmentTime.ToString("HH:mm")) ?? throw Oops.Bah("数据错误，请刷新重试");
        var rulesLimit = await RulesLimited(input.StreetTown_Id, input.TransferType, input.Student_Id);
        if (input.AppointmentDate > DateTime.Now.Date.AddDays(rulesLimit.CanAppointmentDate) || input.AppointmentDate < DateTime.Now.Date)
        {
            throw Oops.Bah($"请选择预约{rulesLimit.CanAppointmentDate}天内的车辆");
        }
        var shiftDateTime = Convert.ToDateTime(input.AppointmentDate.Date).Add(input.AppointmentTime.TimeOfDay);
        if (shiftDateTime < DateTime.Now.AddHours(ShiftTime.CanAppointmentTime))
        {
            throw Oops.Bah("请提前" + ShiftTime.CanAppointmentTime + "小时预约");
        }
        if (rulesLimit.Limits.Count > 0 && rulesLimit.Limits.Count >= rulesLimit.NoShowNumber)
        {
            if (rulesLimit.Limits[0].AppointmentDate.AddDays(rulesLimit.DisabledNumber) >= input.AppointmentDate.Date)
            {
                throw Oops.Bah($"您爽约次数已超过{rulesLimit.NoShowNumber}次，请您于{rulesLimit.Limits[0].AppointmentDate.AddDays(rulesLimit.DisabledNumber).ToLongDateString()}后再预约！");
            }
        }

        var shiftAppointmentRecord = input.Adapt<ShiftAppointmentRecords>();
        shiftAppointmentRecord.Id = Yitter.IdGenerator.YitIdHelper.NextId();//id生成
        await _shiftAppointmentRecordsRep.InsertAsync(shiftAppointmentRecord);
    }

    /// <summary>
    /// 获取预约、取消规则和禁止预约时间
    /// </summary>
    /// <returns></returns>
    [HttpGet("wechatGetShiftRules")]
    public async Task<dynamic> WechatGetShiftRules([FromQuery] WechatGetShiftRulesInput input)
    {
        var rulesLimit = await RulesLimited(input.StreetTown_Id, input.ShiftType, input.Student_Id);
        //if (rulesLimit == null) throw Oops.Bah("所在地区无班次安排");
        var output = rulesLimit.Adapt<RulesOutput>();
        if (rulesLimit.Limits.Count > 0 && rulesLimit.Limits.Count >= rulesLimit.NoShowNumber)
        {
            if (rulesLimit.Limits[0].AppointmentDate.AddDays(rulesLimit.DisabledNumber) < DateTime.Now.Date)
            {
                foreach (var item in rulesLimit.Limits)
                {
                    await _shiftAppointmentRecordsRep.AsUpdateable(new ShiftAppointmentRecords() { IsLimited = 0 })
                        .UpdateColumns(u => new
                        {
                            u.IsLimited,
                            u.UpdatedTime,
                            u.UpdatedUserId,
                            u.UpdatedUserName
                        })
                        .Where(u => u.Id == item.Id).ExecuteCommandAsync();
                }
            }
            else if (rulesLimit.DisabledNumber != 0)
            {
                output.DisabledDateStart = rulesLimit.Limits[0].AppointmentDate.ToString(CommonConst.DateFormat);
                output.DisabledDateEnd = rulesLimit.Limits[0].AppointmentDate.AddDays(rulesLimit.DisabledNumber).ToString(CommonConst.DateFormat);
            }
        }
        return output;
    }

    /// <summary>
    /// 取消教练车接送预约
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("wechatUpdateShiftStatus")]
    public async Task WechatUpdateShiftStatus(WechatUpdateShiftStatusInput input)
    {
        var isExist = await _shiftAppointmentRecordsRep
            .AnyAsync(u => u.Id == input.Id && u.Status == (int)PickupEnum.Booking);
        if (!isExist) throw Oops.Bah("禁止修改");
        var shiftAppointment = await _shiftAppointmentRecordsRep.Where(u => u.Id == input.Id).FirstAsync();
        var shiftRule = await _shiftAppointmentRulesRep.Where(u => u.Id == shiftAppointment.Rules_Id).FirstAsync();
        var shiftDateTime = Convert.ToDateTime(shiftAppointment.AppointmentDate.Date).Add(shiftAppointment.AppointmentTime.TimeOfDay);
        if (shiftDateTime < DateTime.Now.AddHours(shiftRule.CancelAppointmentTime))
        {
            throw Oops.Bah("请提前" + shiftRule.CancelAppointmentTime + "小时取消预约");
        }
        var shiftappointment = input.Adapt<ShiftAppointmentRecords>();
        shiftappointment.Status = 0;
        var cancellation = new CancellationAppointment()
        {
            AppointmentId = input.Id,
            Cause = input.Cause
        };
        await _cancellationAppointmentRep.InsertAsync(cancellation);
        await _shiftAppointmentRecordsRep.AsUpdateable(shiftappointment)
           .UpdateColumns(u => u.Status)
           .Where(u => u.Id == input.Id)
           .ExecuteCommandAsync();
    }

    /// <summary>
    /// 教练车签到
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("wechatShiftSignin")]
    public async Task WechatShiftSignin([FromQuery] WechatShiftSigninInput input)
    {
        var Record = await _shiftAppointmentRecordsRep
            .FirstOrDefaultAsync(u => u.Id == input.Id);
        if (Record.Status != (int)PickupEnum.Booking) throw Oops.Bah("禁止修改");
        if (Record.AppointmentDate.Date != DateTime.Now.Date) throw Oops.Bah($"请于{Record.AppointmentDate.ToLongDateString()}签到");
        if (Record.Records_Id == 0) throw Oops.Bah("未分车，请勿签到");
        var status = (int)PickupEnum.Finish;
        var num = await _shiftAppointmentRecordsRep.AsUpdateable(new ShiftAppointmentRecords() { Status = status })
            .UpdateColumns(u => u.Status)
            .Where(u => u.Id == input.Id)
            .ExecuteCommandAsync();
        if (num == 0) throw Oops.Bah("签到失败");
    }






    /// <summary>
    /// 规则查询和爽约查询
    /// </summary>
    /// <param name="StreetTown_Id"></param>
    /// <param name="ShiftType"></param>
    /// <param name="Student_Id"></param>
    /// <returns></returns>
    private async Task<RulesLimitOutput> RulesLimited(long StreetTown_Id, int ShiftType, long Student_Id)
    {
        var shiftmanagement = await _shiftManagementStreetTownRep.Context.Queryable<ShiftManagementStreetTown>()
            .Where(u => u.StreetTown_Id == StreetTown_Id && u.ShiftType == ShiftType && u.IsDeleted == false)
            .FirstAsync();
        if (shiftmanagement == null) throw Oops.Bah("所在地区无班次安排");
        var shiftAppointmentRules = await _shiftAppointmentRulesRep.Context
            .Queryable<ShiftAppointmentRules, ShiftManagement>((sa, sm) => sa.Id == sm.Rules_Id)
            .Where((sa, sm) => sm.Id == shiftmanagement.Management_Id && sm.Status == 1)
            .Where((sa, sm) => sm.IsDeleted == false)
            .Select((sa, sm) => new
            {
                sa.CanAppointmentTime,
                sa.CancelAppointmentTime,
                sa.CanAppointmentDate,
                sa.NoShowNumber,
                sa.DisabledNumber
            })
            .ClearFilter()
            .FirstAsync();
        if (shiftAppointmentRules == null) throw Oops.Bah("无预约规则");
        var Limited = await _shiftAppointmentRecordsRep.Context.Queryable<ShiftAppointmentRecords>()
            .Where(u => u.Status == (int)PickupEnum.NoShow && u.Student_Id == Student_Id && u.IsLimited == 1)
            .OrderByDescending(u => u.AppointmentDate)
            .Select(u => new Limit
            {
                Id = u.Id,
                AppointmentDate = u.AppointmentDate
            })
            .ClearFilter()
            .ToListAsync();
        var output = shiftAppointmentRules.Adapt<RulesLimitOutput>();
        output.Limits = Limited;
        return output;
    }
}
