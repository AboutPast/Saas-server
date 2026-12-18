using FreeRedis;
using Furion;
using Furion.DependencyInjection;
using Magic.Core.SqlSugar;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace Magic.Core.Service;

public class CommonService : ICommonService, IScoped
{
    private readonly IRedisClient _redisClient;
    public CommonService(IRedisClient redisClient)
    {
        _redisClient = redisClient;
    }

    /// <summary>
    /// 获取库表信息
    /// </summary>
    /// <param name="IsCache"></param>
    /// <returns></returns>
    public async Task<IEnumerable<EntityInfo>> GetEntityInfos(bool IsCache = true)
    {
        List<EntityInfo> entityInfos = IsCache ? (await _redisClient.GetAsync<List<EntityInfo>>(CommonConst.CacheEntityInfo) ?? new List<EntityInfo>()) : new List<EntityInfo>();
        if (entityInfos != null && entityInfos.Any())
        {
            return entityInfos;
        }

        var type = typeof(SugarTable);

        foreach (var c in App.EffectiveTypes)
        {
            if (type.IsDefined(type, false) == false)
            {
                continue;
            }

            var sugarAttribute = c.GetCustomAttributes(type, true)?.FirstOrDefault();
            var des = c.GetCustomAttributes(typeof(DescriptionAttribute), true);
            var description = "";
            if (des.Length > 0)
            {
                description = ((DescriptionAttribute)des[0]).Description;
            }
            entityInfos.Add(new EntityInfo()
            {
                EntityName = c.Name,
                DbTableName = sugarAttribute == null ? c.Name : ((SugarTable)sugarAttribute).TableName,
                TableDescription = description
            });
        }
        
        await _redisClient.SetAsync(CommonConst.CacheEntityInfo, entityInfos, CommonConst.CacheDay30);
        return entityInfos;
    }
}
