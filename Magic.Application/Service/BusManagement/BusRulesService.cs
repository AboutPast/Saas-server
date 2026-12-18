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
using System.Threading.Tasks;

/// <summary>
/// 大巴规则管理
/// </summary>
[ApiDescriptionSettings("Application", Name = "BusRulesManagement")]
public class BusRulesService : IBusRulesService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<BusRules> _busRulesRep;
    private readonly SqlSugarRepository<BusRulesRepeatType> _busRulesRepeatTypeRep;
    private readonly SqlSugarRepository<BusSchedulingRecords> _busSchedulingRecordsRep;

    public BusRulesService(SqlSugarRepository<BusRules> busRulesRep,
        SqlSugarRepository<BusRulesRepeatType> busRulesRepeatTypeRep,
        SqlSugarRepository<BusSchedulingRecords> busSchedulingRecordsRep)
    {
        _busRulesRep = busRulesRep;
        _busRulesRepeatTypeRep = busRulesRepeatTypeRep;
        _busSchedulingRecordsRep = busSchedulingRecordsRep;
    }

    /// <summary>
    /// 添加大巴规则
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/busRules/add")]
    public async Task AddBusRules(AddBusRulesInput input)
    {
        var IsExsit = await _busRulesRep.AnyAsync(u => u.Name == input.Name);
        if (IsExsit) { throw Oops.Bah(ErrorCode.A0002); }
        var repeatType = input.RepeatTypes.Adapt<BusRulesRepeatType>();
        repeatType.Id = Yitter.IdGenerator.YitIdHelper.NextId();
        var busRules = input.Adapt<BusRules>();
        busRules.RepeatType_Id = repeatType.Id;
        await _busRulesRepeatTypeRep.InsertAsync(repeatType);
        await _busRulesRep.InsertAsync(busRules);
    }

    /// <summary>
    /// 删除大巴规则
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/busRules/delete")]
    public async Task DeleteBusRules(DeleteBusRulesInput input)
    {
        var count = await _busSchedulingRecordsRep.Where(u => u.Rules_Id == input.Id).CountAsync();
        if (count > 0) { throw Oops.Bah("有排班使用此规则，禁止删除！"); }
        var busRules = await _busRulesRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        if(busRules != null) 
        { 
            busRules.IsDeleted = true;
            await _busRulesRep.AsUpdateable(busRules).Where(u=>u.Id == input.Id).ExecuteCommandAsync();
        }
    }

    /// <summary>
    /// 获取预约大巴规则
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/busRules/get")]
    public async Task<dynamic> GetBusRules([FromQuery] GetBusRulesInput input)
    {
        var busRules = await _busRulesRep.Context
            .Queryable<BusRules, BusRulesRepeatType>((b, br) => br.Id == b.RepeatType_Id)
            .WhereIF(!string.IsNullOrEmpty(input.Name), (b, br) => b.Name.Contains(input.Name))
            .WhereIF(input.StartDate != DateTime.MinValue, (b, br) => b.StartDate == input.StartDate)
            //.Where((b, br) => b.IsDeleted == false)
            .Select((b, br) => new
            {
                b.Id,
                b.Name,
                StartDate = b.StartDate.ToString(CommonConst.DateFormat),
                b.IsForever,
                br.RepeatTypeName,
                b.CanAppointmentDate,
                b.CanAppointmentTime,
                b.CancelAppointmentTime,
                b.NoShowNumber,
                b.DayAppointmentNumber,
                b.DisabledNumber,
                b.Status,
            })
            .ToPagedListAsync(input.PageNo, input.PageSize);
        return busRules.XnPagedResult();
    }

    /// <summary>
    /// 根据id查询大巴规则
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/busRules/detail")]
    public async Task<dynamic> BusRulesDetail(BusRulesDetailInput input)
    {
        var busRules = await _busRulesRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        var repeatType = await _busRulesRepeatTypeRep.FirstOrDefaultAsync(u => u.Id == busRules.RepeatType_Id);
        var output = new BusRulesDetailOutput()
        {
            BusRules = busRules.Adapt<BusRulesDetail>(),
            RepeatType = repeatType,
        };
        return output;
    }

    /// <summary>
    /// 修改大巴规则
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/busRules/update")]
    public async Task UpdateBusRules(UpdateBusRulesInput input)
    {
        var busRule = input.BusRule.Adapt<BusRules>();
        var num = await _busRulesRep.AsUpdateable(busRule)
            .IgnoreColumns(ignoreAllNullColumns: true)
            .IgnoreColumns(u=>u.RepeatType_Id)
            .Where(u => u.Id == input.BusRule.Id)
            .ExecuteCommandAsync();
        var num2 = await _busRulesRepeatTypeRep.AsUpdateable(input.RepeatType)
            .IgnoreColumns(ignoreAllNullColumns: true)
            .Where(u => u.Id == input.RepeatType.Id)
            .ExecuteCommandAsync();
        if (num + num2 == 0) { throw Oops.Bah("更新失败！"); }
    }
}
