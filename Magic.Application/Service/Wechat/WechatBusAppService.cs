using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Furion.FriendlyException;
using Magic.Application.Entity;
using Magic.Application.Entity.BusManagement;
using Magic.Application.Enum;
using Magic.Application.Service.BusManagement.Dto;
using Magic.Application.Service.Wechat;
using Magic.Application.Service.Wechat.Dto;
using Magic.Core;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

/// <summary>
/// 大巴预约
/// </summary>
[ApiDescriptionSettings("MiniProgram", Name = "WechatBusAppintment")]
[AllowAnonymous]
public class WechatBusAppService : IWechatBusAppService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<BusAppointmentRecords> _busAppointmentRecordsRep;
    private readonly SqlSugarRepository<BusSchedulingRecords> _busSchedulingRecordsRep;
    private readonly SqlSugarRepository<BusRules> _busRulesRep;
    private readonly SqlSugarRepository<BusRulesRepeatType> _busRulesRepeatTypeRep;
    private readonly SqlSugarRepository<BusRoutes> _busRoutesRep;
    private readonly SqlSugarRepository<BusStops> _busStopsRep;
    private readonly SqlSugarRepository<CarInfo> _carInfoRep;
    private readonly SqlSugarRepository<CancellationAppointment> _cancellationAppointmentRep;

    public WechatBusAppService(SqlSugarRepository<BusAppointmentRecords> busAppointmentRecordsRep,
        SqlSugarRepository<BusSchedulingRecords> busSchedulingRecordsRep,
        SqlSugarRepository<BusRules> busRulesRep,
        SqlSugarRepository<BusRulesRepeatType> busRulesRepeatTypeRep,
        SqlSugarRepository<BusRoutes> busRoutesRep,
        SqlSugarRepository<BusStops> busStopsRep,
        SqlSugarRepository<CarInfo> carInfoRep,
        SqlSugarRepository<CancellationAppointment> cancellationAppointmentRep)
    {
        _busAppointmentRecordsRep = busAppointmentRecordsRep;
        _busSchedulingRecordsRep = busSchedulingRecordsRep;
        _busRulesRep = busRulesRep;
        _busRulesRepeatTypeRep = busRulesRepeatTypeRep;
        _busRoutesRep = busRoutesRep;
        _busStopsRep = busStopsRep;
        _carInfoRep = carInfoRep;
        _cancellationAppointmentRep = cancellationAppointmentRep;
    }

    /// <summary>
    /// 根据日期获取大巴排班
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("wechatGetBus")]
    public async Task<dynamic> WechatGetBus([FromQuery] WechatGetBusInput input)
    {
        var status = 1;//启用
        var isForever = 0;
        var week = input.BusAppointmentDate.ToString("ddd", CultureInfo.CreateSpecificCulture("en-US"));
        var busSchedulings = await _busSchedulingRecordsRep.Where(bs => bs.Status == status && bs.IsDeleted == false).ToListAsync();
        List<BusSchedulingRecords> busSchedulingRecords = new List<BusSchedulingRecords>();
        foreach (var busScheduling in busSchedulings)
        {
            var busRules = await _busRulesRep.FirstOrDefaultAsync(u => u.Id == busScheduling.Rules_Id);
            if (busRules.Status == 0 || busRules == null) { continue; }
            if (input.BusAppointmentDate.Date > DateTime.Now.Date.AddDays(busRules.CanAppointmentDate) || input.BusAppointmentDate.Date < DateTime.Now.Date)
            {
                continue;
            }
            if (busRules.IsForever == isForever)
            {
                if (input.BusAppointmentDate.Date == busRules.StartDate.Date)
                {
                    busSchedulingRecords.Add(busScheduling);
                    continue;
                }
                else
                {
                    continue;
                }
            }
            var repeatType = await _busRulesRepeatTypeRep.FirstOrDefaultAsync(u => u.Id == busRules.RepeatType_Id);
            if (repeatType.GetType().GetProperty(week).GetValue(repeatType).ParseToInt() == status)
            {
                busSchedulingRecords.Add(busScheduling);
            }
        }
        List<WechatGetBusOutput> wechatGetBusOutputs = new List<WechatGetBusOutput>();
        foreach (var busSchedulingRecord in busSchedulingRecords)
        {
            var busRoutes = await _busRoutesRep.Context.Queryable<BusRoutes>()
               .Where(u => u.Id == busSchedulingRecord.Routes_Id)
               .Select(u => new
               {
                   u.Id,
                   u.BusType,
                   u.StartTime,
                   u.EndTime,
                   u.RouteName
               })
               .ClearFilter()
               .FirstAsync();
            int busStopsNumber = await _busStopsRep.Where(u => u.Routes_Id == busSchedulingRecord.Routes_Id).CountAsync();
            var carInfo = await _carInfoRep.Context.Queryable<CarInfo>()
                .Where(u => u.Id == busSchedulingRecord.Car_Id)
                .Select(u => new
                {
                    u.CarNumber,
                    SeatNumber = u.SeatNumber - SqlFunc.Subqueryable<BusAppointmentRecords>()
                    .Where(u => u.BusScheduling_Id == busSchedulingRecord.Id && u.Status == (int)PickupEnum.Booking)
                    .Count() - 1, //去除司机
                })
                .ClearFilter()
                .FirstAsync();
            if (busRoutes != null && carInfo != null)
            {
                WechatGetBusOutput wechatGetBusOutput = new WechatGetBusOutput()
                {
                    BusScheduling_Id = busSchedulingRecord.Id,
                    Rules_Id = busSchedulingRecord.Rules_Id,
                    Routes_Id = busRoutes.Id,
                    BusType = busRoutes.BusType,
                    BusRoutesName = busRoutes.RouteName,
                    BusStopsNumber = busStopsNumber,
                    CarNubmer = carInfo.CarNumber,
                    SeatNumber = carInfo.SeatNumber,
                    StartTime = busRoutes.StartTime,
                    EndTime = busRoutes.EndTime,
                    IsOverdue = false
                };

                if (input.BusAppointmentDate.Date == DateTime.Now.Date)
                {
                    if (busRoutes.EndTime.TimeOfDay < DateTime.Now.TimeOfDay) { wechatGetBusOutput.IsOverdue = true; }
                }
                wechatGetBusOutputs.Add(wechatGetBusOutput);
            }
        }
        return wechatGetBusOutputs.OrderBy(u => u.StartTime);
    }

    /// <summary>
    /// 根据路线id查询站点
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("wechatQueryBusStops")]
    public async Task<dynamic> WechatQueryBusStops([FromQuery] WechatQueryBusStopsInput input)
    {
        var busStops = await _busStopsRep.Context.Queryable<BusStops>()
            .Where(u => u.Routes_Id == input.Id)
            .OrderBy(u => u.StopTime)
            .Select(u => new
            {
                u.Id,
                StopTime = u.StopTime.ToString("HH:mm"),
                u.Stop
            })
            .ClearFilter()
            .ToListAsync();
        return busStops;
    }

    /// <summary>
    /// 根据规则id查询大巴规则
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("wechatQueryBusRules")]
    public async Task<dynamic> WechatQueryBusRules([FromQuery] WechatQueryBusRulesInput input)
    {
        var rulesLimit = await RulesLimited(input.Id, input.Student_Id);
        var output = rulesLimit.Adapt<WechatQueryBusRulesOutput>();
        if (rulesLimit.Limits.Count > 0 && rulesLimit.Limits.Count >= rulesLimit.NoShowNumber)
        {
            if (rulesLimit.Limits[0].AppointmentDate.AddDays(rulesLimit.DisabledNumber) < DateTime.Now.Date)
            {
                foreach (var item in rulesLimit.Limits)
                {
                    await _busAppointmentRecordsRep.AsUpdateable(new BusAppointmentRecords() { IsLimited = 0 })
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
        var repeatType = await _busRulesRepeatTypeRep.FirstOrDefaultAsync(u => u.Id == rulesLimit.RepeatType_Id);
        output.BusRulesRepeatType = repeatType;
        return output;
    }

    /// <summary>
    /// 添加预约
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("wechataddBusAppointment")]
    public async Task WechatAddBusAppointment(WechatAddBusAppointmentInput input)
    {
        if (input.BusScheduling_Id == 0 || input.Rules_Id == 0 || input.Stop_Id == 0) throw Oops.Bah("请填写完数据");
        var isExist = await _busAppointmentRecordsRep
            .Where(u => u.Status == (int)PickupEnum.Booking || u.Status == (int)PickupEnum.Finish)
          .AnyAsync(u => u.Student_Id == input.Student_Id && u.BusAppointmentDate.Date == input.BusAppointmentDate.Date && u.BusScheduling_Id == input.BusScheduling_Id);
        if (isExist) throw Oops.Bah("您已预约过该时段");
        //查询预约人数
        var status = 1;
        var busAppointment = input.Adapt<BusAppointmentRecords>();
        busAppointment.Status = status;
        var busSurpus = await _busSchedulingRecordsRep.Context
             .Queryable<BusSchedulingRecords, CarInfo>(
             (bs, c) => c.Id == bs.Car_Id)
             .Where((bs, c) => bs.Id == input.BusScheduling_Id)
             .Select((bs, c) => new BusSurpusOutput
             {
                 BusSurpus = c.SeatNumber - SqlFunc.Subqueryable<BusAppointmentRecords>()
                 .Where(u => u.Status == status && u.BusScheduling_Id == bs.Id && u.BusAppointmentDate.Date == input.BusAppointmentDate.Date)
                 .Count() - 1,
             })
             .ClearFilter()
             .FirstAsync();
        if (busSurpus.BusSurpus == 0) { throw Oops.Bah("车俩超载"); }
        //根据规则判断是否可以预约
        var rulesLimit = await RulesLimited(input.Rules_Id, input.Student_Id);
        if (busAppointment.BusAppointmentDate.Date > DateTime.Now.Date.AddDays(rulesLimit.CanAppointmentDate) || busAppointment.BusAppointmentDate.Date < DateTime.Now.Date)
        {
            throw Oops.Bah($"请选择预约{rulesLimit.CanAppointmentDate}天内的车辆");
        }
        var stopTime = await _busStopsRep.Context.Queryable<BusStops>().Where(u => u.Id == input.Stop_Id).Select(u => new { u.StopTime }).ClearFilter().FirstAsync();
        var busDateTime = Convert.ToDateTime(busAppointment.BusAppointmentDate.Date).Add(stopTime.StopTime.TimeOfDay);
        if (busDateTime < DateTime.Now.AddMinutes(rulesLimit.CanAppointmentTime))
        {
            throw Oops.Bah("请提前" + rulesLimit.CanAppointmentTime + "分钟预约");
        }
        if (rulesLimit.Limits.Count > 0 && rulesLimit.Limits.Count >= rulesLimit.NoShowNumber)
        {
            if (rulesLimit.Limits[0].AppointmentDate.AddDays(rulesLimit.DisabledNumber) >= busAppointment.BusAppointmentDate.Date)
            {
                throw Oops.Bah($"您爽约次数已超过{rulesLimit.NoShowNumber}次，请您于{rulesLimit.Limits[0].AppointmentDate.AddDays(rulesLimit.DisabledNumber).ToLongDateString()}后再预约");
            }
        }
        await _busAppointmentRecordsRep.InsertAsync(busAppointment);
    }

    /// <summary>
    /// 取消大巴接送预约
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("wechatUpdateBusStatus")]
    public async Task WechatUpdateBusStatus(WechatUpdateBusStatusInput input)
    {
        var isExist = await _busAppointmentRecordsRep
            .AnyAsync(u => u.Id == input.Id && u.Status == (int)PickupEnum.Booking);
        if (!isExist) throw Oops.Bah("禁止修改");
        var busAppointment = await _busAppointmentRecordsRep.Context.Queryable<BusAppointmentRecords>().Where(u => u.Id == input.Id).FirstAsync();
        var busStop = await _busStopsRep.Context.Queryable<BusStops>().Where(u => u.Id == busAppointment.Stop_Id).ClearFilter().FirstAsync();
        var busScheduling = await _busSchedulingRecordsRep.Where(u => u.Id == busAppointment.BusScheduling_Id).FirstAsync();
        var busRule = await _busRulesRep.Where(u => u.Id == busScheduling.Rules_Id).FirstAsync();
        var busDateTime = Convert.ToDateTime(busAppointment.BusAppointmentDate.Date).Add(busStop.StopTime.TimeOfDay);
        if (busDateTime < DateTime.Now.AddMinutes(busRule.CancelAppointmentTime))
        {
            throw Oops.Bah("请提前" + busRule.CancelAppointmentTime + "分钟取消预约");
        }
        var busappointment = input.Adapt<BusAppointmentRecords>();
        busappointment.Status = 0;
        var cancellation = new CancellationAppointment()
        {
            AppointmentId = input.Id,
            Cause = input.Cause
        };
        await _cancellationAppointmentRep.InsertAsync(cancellation);
        await _busAppointmentRecordsRep.AsUpdateable(busappointment)
           .UpdateColumns(u => u.Status)
           .Where(u => u.Id == input.Id)
           .ExecuteCommandAsync();
    }

    /// <summary>
    /// 大巴签到
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("wechatBusSignin")]
    public async Task WechatBusSignin([FromQuery] WechatBusSigninInput input)
    {
        var Record = await _busAppointmentRecordsRep
            .FirstOrDefaultAsync(u => u.Id == input.Id);
        if (Record.Status != (int)PickupEnum.Booking) throw Oops.Bah("禁止修改");
        if (Record.BusAppointmentDate.Date != DateTime.Now.Date) throw Oops.Bah($"请于{Record.BusAppointmentDate.ToLongDateString()}签到");
        var status = (int)PickupEnum.Finish;
        BusAppointmentRecords busAppointment = new BusAppointmentRecords()
        {
            Status = status,
        };
        await _busAppointmentRecordsRep.AsUpdateable(busAppointment)
            .UpdateColumns(u => new
            {
                u.Status,
            })
            .Where(u => u.Id == input.Id)
            .ExecuteCommandAsync();
    }


    /// <summary>
    /// 规则查询和爽约查询
    /// </summary>
    /// <param name="Id"></param>
    /// <param name="Student_Id"></param>
    /// <returns></returns>
    private async Task<RulesLimitOutput> RulesLimited(long Id, long Student_Id)
    {
        var busRules = await _busRulesRep.Where(u => u.Id == Id)
            .Select(u => new
            {
                u.RepeatType_Id,
                u.CanAppointmentDate,
                u.CanAppointmentTime,
                u.CancelAppointmentTime,
                u.NoShowNumber,
                u.DisabledNumber
            }).FirstAsync();
        var Limited = await _busAppointmentRecordsRep.Where(u => u.Status == (int)PickupEnum.NoShow && u.Student_Id == Student_Id && u.IsLimited == 1)
            .OrderByDescending(u => u.BusAppointmentDate)
            .Select(u => new Limit
            {
                Id = u.Id,
                AppointmentDate = u.BusAppointmentDate
            })
            .ToListAsync();
        var output = busRules.Adapt<RulesLimitOutput>();
        output.Limits = Limited;
        return output;
    }
}

