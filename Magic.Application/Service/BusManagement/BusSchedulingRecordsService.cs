using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Furion.FriendlyException;
using Furion.TaskScheduler;
using Magic.Application.Entity;
using Magic.Application.Entity.BusManagement;
using Magic.Application.Service.BusManagement;
using Magic.Application.Service.BusManagement.Dto;
using Magic.Core;
using Magic.Core.Entity;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using System;
using System.Threading.Tasks;

/// <summary>
/// 大巴排班管理
/// </summary>
[ApiDescriptionSettings("Application", Name = "BusSchedulingManagement")]
public class BusSchedulingRecordsService : IBusSchedulingRecordsService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<BusSchedulingRecords> _busSchedulingRecordsRep;
    private readonly SqlSugarRepository<BusRoutes> _busRoutesRep;
    private readonly SqlSugarRepository<BusRules> _busRulesRep;

    public BusSchedulingRecordsService(SqlSugarRepository<BusSchedulingRecords> busSchedulingRecordsRep,
        SqlSugarRepository<BusRoutes> busRoutesRep,
        SqlSugarRepository<BusRules> busRulesRep)
    {
        _busSchedulingRecordsRep = busSchedulingRecordsRep;
        _busRoutesRep = busRoutesRep;
        _busRulesRep = busRulesRep;
    }

    /// <summary>
    /// 添加排班
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/busScheduling/add")]
    public async Task AddBusScheduling(AddBusSchedulingInput input)
    {
        var isExist = await _busSchedulingRecordsRep.AnyAsync(u=>u.Routes_Id == input.Routes_Id 
        && u.Rules_Id == input.Rules_Id && u.Car_Id == input.Car_Id && u.Coach_Id == input.Coach_Id);
        if (isExist) throw Oops.Bah(ErrorCode.A0002);
        var busScheduling = input.Adapt<BusSchedulingRecords>();
        await _busSchedulingRecordsRep.InsertAsync(busScheduling);
    }

    /// <summary>
    /// 删除排班
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/busScheduling/delete")]
    public async Task DeleteBusScheduling(DeleteBusSchedulingInput input)
    {
        var busScheduling = await _busSchedulingRecordsRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        if(busScheduling != null)
        {
            busScheduling.IsDeleted = true;
            await _busSchedulingRecordsRep.AsUpdateable(busScheduling).Where(u=>u.Id == input.Id).ExecuteCommandAsync();
        }
    }

    /// <summary>
    /// 获取排班列表
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/busScheduling/get")]
    public async Task<dynamic> GetBusScheduling([FromQuery] GetBusSchedulingInput input)
    {
        var busSchedulings = await _busSchedulingRecordsRep.Context
            .Queryable<BusSchedulingRecords, BusRoutes, SysUser, CarInfo>(
            (bs, br, s, c) => br.Id == bs.Routes_Id && s.Id == bs.Coach_Id && c.Id == bs.Car_Id)
            .LeftJoin<BusRules>((bs, br, s, c, b) => b.Id == bs.Rules_Id)
            .WhereIF(!string.IsNullOrEmpty(input.RulesName), (bs, br, s, c, b) => b.Name.Contains(input.RulesName))
            .WhereIF(!string.IsNullOrEmpty(input.CarNumber), (bs, br, s, c, b) => c.CarNumber.Contains(input.CarNumber))
            .WhereIF(!string.IsNullOrEmpty(input.RouteName), (bs, br, s, c, b) => br.RouteName.Contains(input.RouteName))
            .WhereIF(input.BusType != null, (bs, br, s, c, b) => br.BusType == input.BusType)
            .WhereIF(input.Status != null, (bs, br, s, c, b) => bs.Status == input.Status)
            //.Where((bs, br, s, c, b) => bs.IsDeleted == false)
            .Select((bs, br, s, c, b) => new
            {
                bs.Id,
                c.CarNumber,
                Route_Id = br.Id,
                br.RouteName,
                Rules_Id=b.Id,
                RulesName = b.Name,
                br.BusType,
                StartDate = b.StartDate.ToString(CommonConst.DateFormat),
                StartTime = br.StartTime.ToString("HH:mm:ss"),
                EndTime = br.EndTime.ToString("HH:mm:ss"),
                c.SeatNumber,
                CoachName = s.Name,
                CoachPhone = s.Phone,
                bs.Status,
                b.IsForever,
                RepeatType = SqlFunc.Subqueryable<BusRulesRepeatType>().Where(u => u.Id == b.RepeatType_Id).First(),
            })
            .ToPagedListAsync(input.PageNo, input.PageSize);
        return busSchedulings.XnPagedResult();

    }

    /// <summary>
    /// 根据id查询排班信息
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/busScheduling/detail")]
    public async Task<dynamic> BusSchedulingDetail(BusSchedulingDetailInput input)
    {
        var busScheduling = await _busSchedulingRecordsRep.Context
            .Queryable<BusSchedulingRecords, BusRoutes, BusRules, SysUser, CarInfo>(
            (bs, br, b, s, c) => br.Id == bs.Routes_Id && b.Id == bs.Rules_Id && s.Id == bs.Coach_Id && c.Id == bs.Car_Id)
            .Where((bs, br, b, s, c) => bs.Id == input.Id)
            .Select((bs, br, b, s, c) => new
            {
                bs.Id,
                Car_Id = c.Id,
                c.CarNumber,
                c.SeatNumber,
                Routes_Id = br.Id,
                br.RouteName,
                Rules_Id = b.Id,
                RulesName = b.Name,
                Coach_Id = s.Id,
                CoachName = s.Name,
                CoachPhone = s.Phone,
                bs.Status
            })
            .ToListAsync();
        return busScheduling;
    }

    /// <summary>
    /// 修改排班记录
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/busScheduling/update")]
    public async Task UpdateBusScheduling(UpdateBusSchedulingInput input)
    {
        var isExist = await _busSchedulingRecordsRep.AnyAsync(u => u.Routes_Id == input.Routes_Id
        && u.Rules_Id == input.Rules_Id && u.Car_Id == input.Car_Id && u.Coach_Id == input.Coach_Id && u.Status == input.Status);
        if (isExist) throw Oops.Bah(ErrorCode.A0002);
        var busScheduling = input.Adapt<BusSchedulingRecords>();
        var num = await _busSchedulingRecordsRep.AsUpdateable(busScheduling)
            .IgnoreColumns(ignoreAllNullColumns: true)
            .Where(u => u.Id == input.Id)
            .ExecuteCommandAsync();
        if (num == 0) throw Oops.Bah("更新失败！");
    }

    /// <summary>
    /// 获取大巴路线名称
    /// </summary>
    /// <returns></returns>
    [HttpGet("/busScheduling/getBusRoutesName")]
    public async Task<dynamic> GetBusRoutesName()
    {
        var status = 1;
        var list = await _busRoutesRep.Queryable
            .Where(b => b.Status == status)
            //.Where(b=>b.IsDeleted == false)
            .Select(b => new
            {
                b.Id,
                b.RouteName
            }).ToArrayAsync();
        return list;
    }

    /// <summary>
    /// 获取预约大巴规则名称
    /// </summary>
    /// <returns></returns>
    [HttpGet("/busScheduling/getBusRulesName")]
    public async Task<dynamic> GetBusRulesName()
    {
        var status = 1;
        var list = await _busRulesRep.Queryable
            .Where(b => b.Status == status)
            //.Where(b=>b.IsDeleted == false)
            .Select(b => new
            {
                b.Id,
                b.Name,
            }).ToArrayAsync();
        return list;
    }
}
