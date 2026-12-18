using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Furion.FriendlyException;
using Magic.Application.Entity.BusManagement;
using Magic.Application.Service.BusManagement;
using Magic.Application.Service.BusManagement.Dto;
using Magic.Core;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

/// <summary>
/// 大巴路线管理
/// </summary>
[ApiDescriptionSettings("Application", Name = "BusManagement")]
public class BusRoutesService : IBusRoutesService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<BusRoutes> _busRoutesRep;
    private readonly SqlSugarRepository<BusStops> _busStopsRep;
    private readonly SqlSugarRepository<BusSchedulingRecords> _busSchedulingRecordsRep;

    public BusRoutesService(SqlSugarRepository<BusRoutes> busRoutesRep,
        SqlSugarRepository<BusStops> busStopsRep,
        SqlSugarRepository<BusSchedulingRecords> busSchedulingRecordsRep)
    {
        _busRoutesRep = busRoutesRep;
        _busStopsRep = busStopsRep;
        _busSchedulingRecordsRep = busSchedulingRecordsRep;
    }

    /// <summary>
    /// 添加大巴路线
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/busRoutes/add")]
    public async Task AddBusRoutes(AddBusRoutesInput input)
    {
        var IsExist = await _busRoutesRep.AnyAsync(u => u.RouteName == input.RouteName);
        if (IsExist) throw Oops.Bah(ErrorCode.A0002);
        var busRoutes = input.Adapt<BusRoutes>();
        await _busRoutesRep.InsertAsync(busRoutes);
    }

    /// <summary>
    /// 删除大巴路线
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/busRoutes/delete")]
    public async Task DeleteBusRoutes(DeleteBusRoutesInput input)
    {
        var IsExist = await _busSchedulingRecordsRep.AnyAsync(u => u.Routes_Id == input.Id);
        if (IsExist) throw Oops.Bah("此路线已安排车俩，禁止删除！");
        var busRoutes = await _busRoutesRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        var busStops = await _busStopsRep.Where(u => u.Routes_Id == input.Id).ToListAsync();
        if (busRoutes != null)
        {
            busRoutes.IsDeleted = true;
            await _busRoutesRep.AsUpdateable(busRoutes).Where(u => u.Id == input.Id).ExecuteCommandAsync();
        }
        if (busStops != null)
        {
            List<BusStops> busStopList = new();
            foreach (var item in busStops)
            {
                item.IsDeleted = true;
                busStopList.Add(item);
            }
            await _busStopsRep.UpdateAsync(busStopList);
        }
    }

    /// <summary>
    /// 获取大巴路线
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/busRoutes/get")]
    public async Task<dynamic> GetBusRoutes([FromQuery] GetBusRoutesInput input)
    {
        var busRoutes = await _busRoutesRep.Queryable
            .WhereIF(!string.IsNullOrEmpty(input.RouteName), br => br.RouteName.Contains(input.RouteName))
            .WhereIF(input.BusType != null, br => br.BusType == input.BusType)
            .WhereIF(input.Status != null, br => br.Status == input.Status)
            .Select(br => new
            {
                br.Id,
                br.RouteName,
                br.BusType,
                br.StartTime,
                br.EndTime,
                br.Remark,
                br.Status,
            })
            .ToPagedListAsync(input.PageNo, input.PageSize);
        return busRoutes.XnPagedResult();

    }

    /// <summary>
    /// 根据班车路线Id查询班车路线
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/busRoutes/detail")]
    public async Task<dynamic> BusRoutesDetail([FromQuery] BusRoutesDetailInput input)
    {
        var busRoutes = await _busRoutesRep.FirstOrDefaultAsync(br => br.Id == input.Id);
        var output = busRoutes.Adapt<BusRoutesDetailOutput>();
        return output;
    }

    /// <summary>
    /// 更新大巴路线信息
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/busRoutes/update")]
    public async Task UpdateBusRoutes(UpdateBusRoutesInput input)
    {
        var updateBusRoutes = input.Adapt<BusRoutes>();
        var num = await _busRoutesRep.AsUpdateable(updateBusRoutes)
            .IgnoreColumns(ignoreAllNullColumns: true)
            .Where(u => u.Id == input.Id).ExecuteCommandAsync();
        if (num == 0) { throw Oops.Bah("更新失败！"); }
    }


    /// <summary>
    /// 增加大巴停靠地点与时间
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/busStops/add")]
    public async Task AddBusStops(AddBusStopsInput input)
    {
        List<BusStops> busStopList = new();
        foreach (var busStop in input.BusStops)
        {
            var busstop = busStop.Adapt<BusStops>();
            busstop.Routes_Id = input.Id;
            busStopList.Add(busstop);
        }
        await _busStopsRep.InsertAsync(busStopList);
    }

    /// <summary>
    /// 删除停靠点
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/busStops/delete")]
    public async Task DeleteBusStops(DeleteBusStopsInput input)
    {
        var busStop = await _busStopsRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        if (busStop != null)
        {
            busStop.IsDeleted = true;
            await _busStopsRep.AsUpdateable(busStop).Where(u => u.Id == input.Id).ExecuteCommandAsync();
        }
    }


    /// <summary>
    /// 根据班车路线id查询停靠点
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/busStops/detail")]
    public async Task<dynamic> BusStopsDetail([FromQuery] BusStopsDetailInput input)
    {
        var busStops = await _busStopsRep.Queryable
            .Where(bs => bs.Routes_Id == input.Id)
            .OrderBy(bs => bs.StopTime)
            .Select(bs => new
            {
                bs.Id,
                bs.Stop,
                StopTime = bs.StopTime.ToString("HH:mm:ss"),
            })
            .ToPagedListAsync(input.PageNo, input.PageSize);
        return busStops.XnPagedResult();
    }

    /// <summary>
    /// 更新停靠点信息
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/busStops/update")]
    public async Task UpdateBusStops(UpdateBusStopsInput input)
    {
        var updateBusStops = input.Adapt<BusStops>();
        await _busStopsRep.AsUpdateable(updateBusStops)
            .IgnoreColumns(ignoreAllNullColumns: true)
            .IgnoreColumns(u => u.Routes_Id)
            .Where(u => u.Id == input.Id).ExecuteCommandAsync();
    }
}
