using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Furion.FriendlyException;
using Furion.LinqBuilder;
using Magic.Application.Entity;
using Magic.Application.Entity.BusManagement;
using Magic.Application.Entity.Student;
using Magic.Application.Enum;
using Magic.Application.Service.BusManagement;
using Magic.Application.Service.BusManagement.Dto;
using Magic.Application.Service.ShiftManagement.Dto;
using Magic.Core;
using Magic.Core.Entity;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;

/// <summary>
/// 大巴预约管理
/// </summary>
[ApiDescriptionSettings("Application", Name = "BusAppointmentManagement")]
public class BusAppointmentService : IBusAppointmentService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<BusAppointmentRecords> _busAppointmentRecordsRep;
    private readonly SqlSugarRepository<BusSchedulingRecords> _busSchedulingRecordsRep;
    private readonly SqlSugarRepository<BusRules> _busRulesRep;
    private readonly SqlSugarRepository<BusRulesRepeatType> _busRulesRepeatTypeRep;

    public BusAppointmentService(SqlSugarRepository<BusAppointmentRecords> busAppointmentRecordsRep,
        SqlSugarRepository<BusSchedulingRecords> busSchedulingRecordsRep,
        SqlSugarRepository<BusRules> busRulesRep,
        SqlSugarRepository<BusRulesRepeatType> busRulesRepeatTypeRep)
    {
        _busAppointmentRecordsRep = busAppointmentRecordsRep;
        _busSchedulingRecordsRep = busSchedulingRecordsRep;
        _busRulesRep = busRulesRep;
        _busRulesRepeatTypeRep = busRulesRepeatTypeRep;
    }

    /// <summary>
    /// 添加预约
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/busAppointment/add")]
    public async Task AddBusAppointment(AddBusAppointmentInput input)
    {
        var busAppointment = input.Adapt<BusAppointmentRecords>();
        GetBusSurpusInput getBusSurpusInput = new()
        {
            Id = input.BusScheduling_Id,
            BusAppointmentDate = input.BusAppointmentDate,
        };
        var surpus = await GetBusSurpus(getBusSurpusInput);
        if (surpus.BusSurpus == 0) { throw Oops.Bah("车俩超载"); }
        var rules = await _busRulesRep.Where(u => u.Id == input.Rules_Id)
            .Select(u => new { u.CanAppointmentDate, u.RepeatType_Id, u.NoShowNumber }).FirstAsync();
        if (busAppointment.BusAppointmentDate > DateTime.Now.Date.AddDays(rules.CanAppointmentDate) || busAppointment.BusAppointmentDate < DateTime.Now.Date)
        {
            throw Oops.Bah("请选择规定的时间");
        }
        await _busAppointmentRecordsRep.InsertAsync(busAppointment);
    }

    /// <summary>
    /// 删除大巴预约
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/busAppointment/delete")]
    public async Task DeleteBusAppointment(DeleteBusAppointmentInput input)
    {
        var busAppointment = await _busAppointmentRecordsRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        await _busAppointmentRecordsRep.DeleteAsync(busAppointment);
    }

    /// <summary>
    /// 获取大巴预约表
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/busAppointment/get")]
    public async Task<dynamic> GetBusAppointment([FromQuery] GetBusAppointmentInput input)
    {
        var busAppointment = await _busAppointmentRecordsRep.Context
            .Queryable<BusAppointmentRecords, Student, BusSchedulingRecords, BusRoutes, BusStops, CarInfo, SysUser>(
            (ba, s, bs, br, b, c, su) => s.Id == ba.Student_Id && bs.Id == ba.BusScheduling_Id
            && br.Id == bs.Routes_Id && b.Id == ba.Stop_Id && c.Id == bs.Car_Id && su.Id == bs.Coach_Id)
            .WhereIF(!string.IsNullOrEmpty(input.Name), (ba, s, bs, br, b, c, su) => s.Name.Contains(input.Name))
            .WhereIF(input.BusType != null, (ba, s, bs, br, b, c, su) => br.BusType == input.BusType)
            .WhereIF(input.BusAppointmentDate != DateTime.MinValue, (ba, s, bs, br, b, c, su) => ba.BusAppointmentDate.Date == input.BusAppointmentDate.Date)
            .WhereIF(!string.IsNullOrEmpty(input.RouteName), (ba, s, bs, br, b, c, su) => br.RouteName.Contains(input.RouteName))
            .OrderByDescending((ba, s, bs, br, b, c, su) => ba.BusAppointmentDate.Date)
            .Select((ba, s, bs, br, b, c, su) => new
            {
                ba.Id,
                s.Name,
                s.Phone,
                br.RouteName,
                br.BusType,
                BusAppointmentDate = ba.BusAppointmentDate.ToString(CommonConst.DateFormat),
                StopTime = b.StopTime.ToString("HH:mm"),
                b.Stop,
                c.CarNumber,
                CoachName = su.Name,
                CoachPhone = su.Phone,
                ba.Status
            })
            .ToPagedListAsync(input.PageNo, input.PageSize);
        return busAppointment.XnPagedResult();
    }

    /// <summary>
    /// 根据id查询大巴预约
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/busAppointment/detail")]
    public async Task<dynamic> BusAppointmentDetail([FromQuery] BusAppointmentDetailInput input)
    {
        var busAppointment = await _busAppointmentRecordsRep.Context
             .Queryable<BusAppointmentRecords, Student, BusSchedulingRecords, BusRoutes, BusStops>(
             (ba, s, bs, br, b) => s.Id == ba.Student_Id && bs.Id == ba.BusScheduling_Id
             && br.Id == bs.Routes_Id && b.Id == ba.Stop_Id)
             .Where((ba, s, bs, br, b) => ba.Id == input.Id)
             .Select((ba, s, bs, br, b) => new
             {
                 ba.Id,
                 s.Name,
                 s.Phone,
                 BusSchedulig_Id = bs.Id,
                 BusRules_Id = bs.Rules_Id,
                 br.RouteName,
                 BusAppointmentDate = ba.BusAppointmentDate.ToString(CommonConst.DateFormat),
                 StopId = b.Id,
                 ba.Status
             })
             .ToArrayAsync();
        return busAppointment;
    }

    /// <summary>
    /// 修改大巴预约记录
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/busAppointment/update")]
    public async Task UpdateBusAppointment(UpdateBusAppointmentInput input)
    {
        var busAppointment = input.Adapt<BusAppointmentRecords>();
        await _busAppointmentRecordsRep.AsUpdateable(busAppointment)
            .UpdateColumns(u => new
            {
                u.BusScheduling_Id,
                u.BusAppointmentDate,
                u.Stop_Id,
                u.Status,
                u.UpdatedTime,
                u.UpdatedUserId,
                u.UpdatedUserName
            })
            .Where(u => u.Id == input.Id)
            .ExecuteCommandAsync();
    }

    /// <summary>
    /// 修改大巴预约状态
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/busAppointment/updateStatus")]
    public async Task UpdateBusAppointmentStatus(UpdateBusAppointmentStatusInput input)
    {
        var busAppointment = input.Adapt<BusAppointmentRecords>();
        if (input.Status == (int)PickupEnum.NoShow) { busAppointment.IsLimited = 1; }
        await _busAppointmentRecordsRep.AsUpdateable(busAppointment)
            .UpdateColumns(u => new
            {
                u.Status,
                u.IsLimited,
                u.UpdatedTime,
                u.UpdatedUserId,
                u.UpdatedUserName
            })
            .Where(u => u.Id == input.Id).ExecuteCommandAsync();

    }

    /// <summary>
    /// 根据排班id查询剩余座位
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/busAppointment/getBusSurpus")]
    public async Task<BusSurpusOutput> GetBusSurpus([FromQuery] GetBusSurpusInput input)
    {
        var busSurpus = await _busSchedulingRecordsRep.Context
             .Queryable<BusSchedulingRecords, CarInfo>(
             (bs, c) => c.Id == bs.Car_Id)
             .Where((bs, c) => bs.Id == input.Id)
             .Select((bs, c) => new BusSurpusOutput
             {
                 BusSurpus = c.SeatNumber - SqlFunc.Subqueryable<BusAppointmentRecords>()
                 .Where(u => u.Status == (int)PickupEnum.Booking && u.BusScheduling_Id == bs.Id && u.BusAppointmentDate.Date == input.BusAppointmentDate.Date)
                 .Count() - 1,
             })
             .FirstAsync();
        return busSurpus;
    }

    /// <summary>
    /// 根据日期查询排班
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/busAppointment/queryList")]
    public async Task<object> QueryBusSchedulingList([FromQuery] QueryBusSchedulingListInput input)
    {
        var status = 1;//启用
        var isForever = 0;
        var week = input.BusAppointmentDate.ToString("ddd", CultureInfo.CreateSpecificCulture("en-US"));
        var busSchedulings = await _busSchedulingRecordsRep.Where(bs => bs.Status == status).ToListAsync();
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
        List<BusScheduling> busSchedulingslist = new List<BusScheduling>();
        foreach (var busSchedulingRecord in busSchedulingRecords)
        {
            var busscheduling = await _busSchedulingRecordsRep.Context.Queryable<BusSchedulingRecords, BusRoutes>((bs, br) => br.Id == bs.Routes_Id)
                .Where((bs, br) => bs.Id == busSchedulingRecord.Id)
                .Select((bs, br) => new BusScheduling
                {
                    Id = bs.Id,
                    RouteName = br.RouteName,
                })
                .FirstAsync();
            if(busscheduling is null) continue;
            busSchedulingslist.Add(busscheduling);
        }
        return busSchedulingslist;
    }
}
