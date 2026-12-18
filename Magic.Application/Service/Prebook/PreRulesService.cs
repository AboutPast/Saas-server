using FreeRedis;
using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Furion.FriendlyException;
using Magic.Application.Entity.Prebook;
using Magic.Application.Service.Prebook;
using Magic.Application.Service.Prebook.Dto;
using Magic.Application.Service.ShiftManagement.Dto;
using Magic.Core;
using Magic.Core.Service;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using System.Collections.Generic;
using System.Threading.Tasks;

/// <summary>
/// 预约学车规则管理
/// </summary>
[ApiDescriptionSettings("Application", Name = "PrebookRules")]
public class PreRulesService : IPreRulesService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<PreRules> _preRulesRep;
    private readonly IRedisClient _redisClient;

    public PreRulesService(SqlSugarRepository<PreRules> preRulesRep,
        IRedisClient redisClient)
    {
        _preRulesRep = preRulesRep;
        _redisClient = redisClient;
    }

    /// <summary>
    /// 添加预约练车规则
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/preRules/add")]
    public async Task AddPreRules(AddPreRulesInput input)
    {
        var preRules = input.Adapt<PreRules>();
        await _preRulesRep.InsertAsync(preRules);
    }

    /// <summary>
    /// 获取预约练车规则
    /// </summary>
    /// <returns></returns>
    [HttpGet("/preRules/get")]
    public async Task<GetPreRulesOutput> GetPreRules()
    {
        var preRules = _redisClient.Get<GetPreRulesOutput>("preRules");
        if (preRules == null)
        {
            preRules = await _preRulesRep.Context.Queryable<PreRules>().Select<GetPreRulesOutput>().FirstAsync();
            _redisClient.Set("preRules", preRules, CommonConst.CacheDay30);
        }
        return preRules;
    }

    /// <summary>
    /// 修改预约练车规则
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/preRules/update")]
    public async Task UpdatePreRules(UpdatePreRulesInput input)
    {
        var preRule = input.Adapt<PreRules>();
        if (input.Id != null)
        {
            await _preRulesRep.AsUpdateable(preRule).Where(u => u.Id == preRule.Id)
                .IgnoreColumns(ignoreAllNullColumns: true)
                .ExecuteCommandAsync();
        }
        else
        {
            await _preRulesRep.InsertAsync(preRule);
        }
        _redisClient.Del("preRules");
        await _redisClient.DeleteKeysByPrefixAsync("PreCourseplan:PreCourseplan_");
        await _redisClient.DeleteKeysByPrefixAsync("StudentPreRules:StudentPreRules_");
    }
}
