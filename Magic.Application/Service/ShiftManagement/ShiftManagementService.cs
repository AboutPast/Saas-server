using FreeRedis;
using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Furion.FriendlyException;
using Magic.Application.Entity.Prebook;
using Magic.Application.Entity.ShiftManagement;
using Magic.Application.Service.PreBook.Dto;
using Magic.Application.Service.ShiftManagement;
using Magic.Application.Service.ShiftManagement.Dto;
using Magic.Core;
using Magic.Core.Service;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

/// <summary>
/// 班次管理
/// </summary>
[ApiDescriptionSettings("Application", Name = "ShiftManagement")]
public class ShiftManagementService : IShiftManagementService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<ShiftManagement> _shiftManagementRep;
    private readonly SqlSugarRepository<ShiftTime> _shiftTimeRep;
    private readonly SqlSugarRepository<ShiftWeekPlan> _shiftWeekPlanRep;
    private readonly SqlSugarRepository<ShiftAppointmentRules> _shiftAppointmentRulesRep;
    private readonly SqlSugarRepository<ShiftManagementStreetTown> _shiftManagementStreetTownRep;
    private readonly SqlSugarRepository<ShiftStreetTown> _shiftStreetTownRep;
    private readonly IRedisClient _redisClient;

    public ShiftManagementService(SqlSugarRepository<ShiftManagement> shiftManagementRep,
        SqlSugarRepository<ShiftTime> shiftTimeRep,
        SqlSugarRepository<ShiftWeekPlan> shiftWeekPlanRep,
        SqlSugarRepository<ShiftAppointmentRules> shiftAppointmentRulesRep,
        SqlSugarRepository<ShiftManagementStreetTown> shiftManagementStreetTownRep,
        SqlSugarRepository<ShiftStreetTown> shiftStreetTownRep,
        IRedisClient redisClient)
    {
        _shiftManagementRep = shiftManagementRep;
        _shiftTimeRep = shiftTimeRep;
        _shiftWeekPlanRep = shiftWeekPlanRep;
        _shiftAppointmentRulesRep = shiftAppointmentRulesRep;
        _shiftManagementStreetTownRep = shiftManagementStreetTownRep;
        _shiftStreetTownRep = shiftStreetTownRep;
        _redisClient = redisClient;
    }

    /// <summary>
    /// 获取班次管理表
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/shiftManagement/get")]
    public async Task<dynamic> GetShiftManagement([FromQuery] ShiftManagementInput input)
    {
        var list = await _shiftManagementRep.Context.Queryable<ShiftManagement>()
            .WhereIF(!string.IsNullOrEmpty(input.ShiftName),
            sm => sm.ShiftName.Contains(input.ShiftName))
            .Where(sm => sm.ShiftType == input.ShiftType)
            .Where(u => u.IsDeleted == false)
            .Select(sm => new
            {
                sm.Id,
                sm.ShiftName,
                ManagementStreetTowns = SqlFunc.Subqueryable<ShiftManagementStreetTown>().Where(u => u.Management_Id == sm.Id).ToList(u => u.StreetTown_Id),
                sm.Status,
                sm.CreatedTime,
                sm.CreatedUserName,
            })
            .ToPagedListAsync(input.PageNo, input.PageSize);
        return list.XnPagedResult();
    }

    /// <summary>
    /// 添加班次
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/shiftManagement/add")]
    public async Task AddShiftManagement(AddshiftmanagementInput input)
    {
        var shiftManagement = input.Adapt<ShiftManagement>();
        shiftManagement.Id = Yitter.IdGenerator.YitIdHelper.NextId();//id生成
        var isExist = await _shiftManagementRep.AnyAsync(u => u.ShiftName == shiftManagement.ShiftName && u.IsDeleted == false);
        if (isExist) throw Oops.Bah(ErrorCode.A0002);
        //判断唯一启用
        //if (shiftManagement.Status == 1) { await Sole(input.ShiftType); }
        await AddShiftStreetTown(input.ShiftType, input.ManagementStreetTowns, shiftManagement.Id);
        await AddWeekPlan(input, shiftManagement);
        //添加规则
        var appointmentRules = input.Adapt<ShiftAppointmentRules>();
        appointmentRules.Id = Yitter.IdGenerator.YitIdHelper.NextId();
        await _shiftAppointmentRulesRep.InsertAsync(appointmentRules);
        shiftManagement.Rules_Id = appointmentRules.Id;
        //添加班次
        await _shiftManagementRep.InsertAsync(shiftManagement);
    }

    /// <summary>
    /// 添加班次使用地点
    /// </summary>
    /// <param name="ShiftType"></param>
    /// <param name="ManagementStreetTowns"></param>
    /// <param name="shiftManagementId"></param>
    /// <returns></returns>
    private async Task AddShiftStreetTown(int ShiftType, List<ManagementStreetTown> ManagementStreetTowns, long shiftManagementId)
    {
        var shiftManagementStreetTown = await _shiftManagementStreetTownRep.Where(u => u.ShiftType == ShiftType && u.IsDeleted == false).ToListAsync();
        List<ShiftManagementStreetTown> insertShiftManagementStreetTowns = new List<ShiftManagementStreetTown>();
        foreach (var managementStreetTown in ManagementStreetTowns)
        {
            var isexist = shiftManagementStreetTown.Any(u => u.StreetTown_Id == managementStreetTown.StreetTown_Id);
            if (isexist) throw Oops.Bah("使用班次地点重复！");
            var managementstreetTown = managementStreetTown.Adapt<ShiftManagementStreetTown>();
            managementstreetTown.Management_Id = shiftManagementId;
            managementstreetTown.ShiftType = ShiftType;
            insertShiftManagementStreetTowns.Add(managementstreetTown);
        }
        await _shiftManagementStreetTownRep.InsertAsync(insertShiftManagementStreetTowns);
    }

    /// <summary>
    /// 添加星期排班计划
    /// </summary>
    /// <param name="input"></param>
    /// <param name="shiftManagement"></param>
    /// <returns></returns>
    private async Task AddWeekPlan(AddshiftmanagementInput input, ShiftManagement shiftManagement)
    {
        List<ShiftWeekPlan> shiftWeekPlansList = new List<ShiftWeekPlan>();
        List<ShiftTime> shiftTimeList = new List<ShiftTime>();
        foreach (var item in input.WeekPlans)
        {
            var weekPlan = new WeekPlan()
            {
                Name = item.Name,
                WeekPlanStatus = item.WeekPlanStatus,
            };
            var add = weekPlan.Adapt<ShiftWeekPlan>();
            add.Id = Yitter.IdGenerator.YitIdHelper.NextId();
            add.Management_Id = shiftManagement.Id;
            foreach (var time in item.StartTimes)
            {
                var shiftTime = new ShiftTime()
                {
                    WeekPlan_Id = add.Id,
                    StartTime = time.StartTime,
                    CanAppointmentTime = time.CanAppointmentTime,
                };
                shiftTimeList.Add(shiftTime);
            }
            shiftWeekPlansList.Add(add);
        }
        await _shiftTimeRep.InsertAsync(shiftTimeList);
        await _shiftWeekPlanRep.InsertAsync(shiftWeekPlansList);

    }

    /// <summary>
    /// 删除班次
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/shiftManagement/delete")]
    public async Task DeleteShiftManagement(DeleteshiftmanagementInput input)
    {
        var shiftManagement = await _shiftManagementRep
            .FirstOrDefaultAsync(u => u.Id == input.Id);
        var shiftAppointmentRules = await _shiftAppointmentRulesRep
            .FirstOrDefaultAsync(u => u.Id == shiftManagement.Rules_Id);
        var managementstreetTown = await _shiftManagementStreetTownRep.Where(u => u.Management_Id == shiftManagement.Id).ToListAsync();
        if (managementstreetTown != null && managementstreetTown.Count != 0)
        {
            foreach (var item in managementstreetTown)
            {
                item.IsDeleted = true;
                await _shiftManagementStreetTownRep.AsUpdateable(item).Where(u => u.Id == item.Id).ExecuteCommandAsync();
            }
        }
        if (shiftAppointmentRules != null)
        {
            shiftAppointmentRules.IsDeleted = true;
            await _shiftAppointmentRulesRep.AsUpdateable(shiftAppointmentRules).Where(u => u.Id == shiftManagement.Rules_Id).ExecuteCommandAsync();
        }
        if (shiftManagement != null)
        {
            shiftManagement.IsDeleted = true;
            await _shiftManagementRep.AsUpdateable(shiftManagement).Where(u => u.Id == input.Id).ExecuteCommandAsync();
        }
        else
        {
            throw Oops.Bah("删除失败");
        }

        //删除缓存
        await _redisClient.DeleteKeysByPrefixAsync(CommonConst.CacheShiftRecordsPrefix);
    }

    /// <summary>
    /// 根据id查询班次详细信息
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/shiftManagement/detail")]
    public async Task<dynamic> ShiftManagementDetail([FromQuery] ShiftManagementDetailInput input)
    {
        var shiftManagement = await _shiftManagementRep.FirstOrDefaultAsync(sm => sm.Id == input.Id);
        List<WeekPlanOutput> weekPlansOutput = await GetWeekPlan(input);
        var shiftAppointmentRules = await _shiftAppointmentRulesRep
            .FirstOrDefaultAsync(u => u.Id == shiftManagement.Rules_Id);
        var managementStreetTowns = await _shiftManagementStreetTownRep.Context.Queryable<ShiftManagementStreetTown, ShiftStreetTown>((sm, ss) => ss.Id == sm.StreetTown_Id)
            .Where((sm, ss) => sm.Management_Id == input.Id).Select((sm, ss) => new ManagementStreetTownOutput
            {
                Name = ss.Name,
                StreetTown_Id = ss.Id,
            }).ToListAsync();
        var output = new ShiftManagementDetailOutput()
        {
            Id = input.Id,
            ShiftName = shiftManagement.ShiftName,
            ShiftType = shiftManagement.ShiftType,
            Status = shiftManagement.Status,
            CanAppointmentDate = shiftAppointmentRules.CanAppointmentDate,
            CanAppointmentTime = shiftAppointmentRules.CanAppointmentTime,
            CancelAppointmentTime = shiftAppointmentRules.CancelAppointmentTime,
            DayAppointmentNumber = shiftAppointmentRules.DayAppointmentNumber,
            NoShowNumber = shiftAppointmentRules.NoShowNumber,
            DisabledNumber = shiftAppointmentRules.DisabledNumber,
            WeekPlans = weekPlansOutput,
            ManagementStreetTowns = managementStreetTowns
        };
        return output;
    }

    /// <summary>
    /// 获取星期排班计划
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    private async Task<List<WeekPlanOutput>> GetWeekPlan(ShiftManagementDetailInput input)
    {
        var weekPlans = await _shiftWeekPlanRep
            .Where(u => u.Management_Id == input.Id)
            .ToListAsync();
        List<WeekPlanOutput> weekPlansOutput = new();
        foreach (var weekPlan in weekPlans)
        {
            WeekPlanOutput weekPlanOutput = weekPlan.Adapt<WeekPlanOutput>();
            weekPlanOutput.Id = weekPlan.Id;
            var startTimes = await _shiftTimeRep
                .Where(u => u.WeekPlan_Id == weekPlan.Id)
                .ToListAsync();
            List<StartTimeOutput> startTimeOutputs = new();
            foreach (var startTime in startTimes)
            {
                startTimeOutputs.Add(startTime.Adapt<StartTimeOutput>());
            }
            weekPlanOutput.StartTimes = startTimeOutputs;
            weekPlansOutput.Add(weekPlanOutput);
        }

        return weekPlansOutput;
    }

    /// <summary>
    /// 更新排班信息 新增时间时间的id设为0
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/shiftManagement/update")]
    public async Task UpdateShiftManagement(UpdateShiftManagementInput input)
    {
        var shiftManagement = input.Adapt<ShiftManagement>();
        //if (shiftManagement.Status == 1) { await Sole(input.ShiftType); }
        await _shiftManagementRep.AsUpdateable(shiftManagement)
            .UpdateColumns(u => new
            {
                u.ShiftName,
                u.Status,
                u.UpdatedTime,
                u.UpdatedUserId,
                u.UpdatedUserName
            })
            .Where(u => u.Id == input.Id).ExecuteCommandAsync();

        List<ShiftWeekPlan> shiftWeekPlanList = new();
        List<WeekPlanOutput> weekPlansOutput = new();
        foreach (var weekPlan in input.WeekPlans)
        {
            var shiftWeekPlan = weekPlan.Adapt<ShiftWeekPlan>();
            shiftWeekPlan.Management_Id = shiftManagement.Id;
            shiftWeekPlanList.Add(shiftWeekPlan);
            weekPlansOutput.Add(weekPlan);
        }

        await _shiftWeekPlanRep.UpdateAsync(shiftWeekPlanList);
        await UpdateWeekPlan(weekPlansOutput);
        await UpdateShiftManagementStreetTown(input, shiftManagement);
        await UpdateShiftManagementRules(input);
        //删除缓存
        await _redisClient.DeleteKeysByPrefixAsync(CommonConst.CacheShiftRecordsPrefix);
    }

    /// <summary>
    /// 修改规则
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    private async Task UpdateShiftManagementRules(UpdateShiftManagementInput input)
    {
        var rulesId = await _shiftManagementRep.Where(u => u.Id == input.Id).Select(u => u.Rules_Id).FirstAsync();
        var appointmentRules = input.Adapt<ShiftAppointmentRules>();
        await _shiftAppointmentRulesRep.AsUpdateable(appointmentRules)
            .IgnoreColumns(ignoreAllNullColumns: true)
            .Where(u => u.Id == rulesId)
            .ExecuteCommandAsync();
    }

    /// <summary>
    /// 修改应用街镇
    /// </summary>
    /// <param name="input"></param>
    /// <param name="shiftManagement"></param>
    /// <returns></returns>
    private async Task UpdateShiftManagementStreetTown(UpdateShiftManagementInput input, ShiftManagement shiftManagement)
    {
        List<ManagementStreetTown> insertStreetTown = new List<ManagementStreetTown>();
        var shiftManagementStreetTown = await _shiftManagementStreetTownRep
            .Where(u => u.Management_Id == input.Id)
            .ToListAsync();
        foreach (var item in input.ManagementStreetTowns)
        {
            if (shiftManagementStreetTown.Any(u => u.StreetTown_Id == item.StreetTown_Id))
            {
                shiftManagementStreetTown.Remove(shiftManagementStreetTown.First(u => u.StreetTown_Id == item.StreetTown_Id));
            }
            else
            {
                insertStreetTown.Add(item);
            }
        }

        if (insertStreetTown.Any()) await AddShiftStreetTown(input.ShiftType, insertStreetTown, shiftManagement.Id);

        if (shiftManagementStreetTown.Any())
        {
            List<ShiftManagementStreetTown> deleteStreetTown = new List<ShiftManagementStreetTown>();
            foreach (var item in shiftManagementStreetTown)
            {
                item.IsDeleted = true;
                deleteStreetTown.Add(item);
            }
            await _shiftManagementStreetTownRep.UpdateAsync(deleteStreetTown);
        }
    }

    /// <summary>
    /// 更新每天的计划
    /// </summary>
    /// <param name="weekPlan"></param>
    /// <returns></returns>
    private async Task UpdateWeekPlan(List<WeekPlanOutput> weekPlan)
    {
        List<ShiftTime> insertShiftTime = new();
        List<ShiftTime> updateShiftTime = new();

        foreach (var weekPlanItem in weekPlan)
        {
            foreach (var shiftTime in weekPlanItem.StartTimes)
            {
                if (shiftTime.Id != 0)
                {
                    var startTime = shiftTime.Adapt<ShiftTime>();
                    startTime.WeekPlan_Id = weekPlanItem.Id;
                    updateShiftTime.Add(startTime);
                }
                else
                {
                    var newshiftTime = new ShiftTime()
                    {
                        WeekPlan_Id = weekPlanItem.Id,
                        StartTime = shiftTime.StartTime,
                        CanAppointmentTime = shiftTime.CanAppointmentTime
                    };
                    insertShiftTime.Add(newshiftTime);
                }
            }
        }
        await _shiftTimeRep.UpdateAsync(updateShiftTime);
        await _shiftTimeRep.InsertAsync(insertShiftTime);
    }

    /// <summary>
    /// 删除排班时间
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/shiftTime/delete")]
    public async Task DeleteShiftTime(DeleteShiftTimeInput input)
    {
        var shiftTime = await _shiftTimeRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        await _shiftTimeRep.DeleteAsync(shiftTime);
        //删除缓存
        await _redisClient.DeleteKeysByPrefixAsync(CommonConst.CacheShiftRecordsPrefix);
    }

    /// <summary>
    /// 更新状态
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/shiftManagement/updateStatus")]
    public async Task UpdateShiftManagementStatus(UpdateShiftManagementStatusInput input)
    {
        //await Sole(input.ShiftType);
        var shiftManagement = input.Adapt<ShiftManagement>();
        await _shiftManagementRep.AsUpdateable(shiftManagement)
            .UpdateColumns(u => new
            {
                u.Status
            })
            .Where(u => u.Id == input.Id).ExecuteCommandAsync();
        //删除缓存
        await _redisClient.DeleteKeysByPrefixAsync(CommonConst.CacheShiftRecordsPrefix);

    }

    /// <summary>
    /// 获取未安排班次的地点
    /// </summary>
    /// <returns></returns>
    [HttpGet("/shiftManagement/getNotScheduledStreetTown")]
    public async Task<dynamic> GetNotScheduledStreetTown([FromQuery] GetNotScheduledStreetTownInput input)
    {
        var StreetTown = await _shiftStreetTownRep.Context.Queryable<ShiftStreetTown>()
            .Where(u => SqlFunc.Subqueryable<ShiftManagementStreetTown>()
            .Where(sm => sm.StreetTown_Id == u.Id && sm.ShiftType == input.ShiftType && sm.IsDeleted == false).NotAny())
            .Where(u => u.Status == 1)
            .Where(u => u.IsDeleted == false)
            .Select(u => new
            {
                u.Id,
                u.Name,
            })
            .ToListAsync();
        return StreetTown;
    }

    /// <summary>
    /// 设置接送班次各只有一个启用
    /// </summary>
    /// <param name="shiftType"></param>
    /// <returns></returns>
    private async Task Sole(int shiftType)
    {
        int shiftStatusCount = await _shiftManagementRep.Where(u => u.Status == 1 && u.ShiftType == shiftType).CountAsync();
        if (shiftStatusCount >= 1)
        {
            var shiftManagementStatus = await _shiftManagementRep.FirstOrDefaultAsync(u => u.Status == 1 && u.ShiftType == shiftType);
            shiftManagementStatus.Status = 0;
            await _shiftManagementRep.AsUpdateable(shiftManagementStatus)
                .UpdateColumns(u => new
                {
                    u.Status
                })
                .Where(u => u.Id == shiftManagementStatus.Id).ExecuteCommandAsync();
        }
    }
}

