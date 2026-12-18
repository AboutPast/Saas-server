using FreeRedis;
using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Magic.Core.Service;

/// <summary>
/// 系统缓存服务
/// </summary>
[ApiDescriptionSettings(Name = "Cache", Order = 100)]
public class SysCacheService : ISysCacheService, IDynamicApiController, ISingleton
{
    private readonly IRedisClient _cache;

    public SysCacheService(IRedisClient redisClient)
    {
        _cache = redisClient;
    }

    ///// <summary>
    ///// 添加仅本人数据过滤缓存
    ///// </summary>
    ///// <param name="userId"></param>
    ///// <param name="orgFilter"></param>
    ///// <returns></returns>
    //[NonAction]
    //public async Task SetSelfDataScope(long userId, ConcurrentDictionary<Type, long> orgFilter)
    //{
    //    // 配置本人数据过滤缓存
    //    var cacheKey = CommonConst.CACHE_KEY_DATASCOPE + $"{userId}";
    //    await _cache.SetAsync(cacheKey, orgFilter, CommonConst.CacheDay30);
    //}

    ///// <summary>
    ///// 获取本人数据过滤缓存
    ///// </summary>
    ///// <param name="userId"></param>
    ///// <returns></returns>
    //[NonAction]
    //public async Task<ConcurrentDictionary<Type, long>> GetDataScope(long userId)
    //{
    //    // 配置本人数据过滤缓存
    //    var cacheKey = CommonConst.CACHE_KEY_DATASCOPE + $"{userId}";
    //    return await _cache.GetAsync<ConcurrentDictionary<Type, long>>(cacheKey);
    //}

    ///// <summary>
    ///// 添加过滤缓存
    ///// </summary>
    ///// <param name="userId"></param>
    ///// <param name="orgFilter"></param>
    ///// <returns></returns>
    //[NonAction]
    //public async Task SetOrgList(long userId, object orgFilter)
    //{
    //    // 配置用户机构集合缓存
    //    var cacheKey = CommonConst.CacheOrgListKey(userId);
    //    await _cache.SetAsync(cacheKey, orgFilter, CommonConst.CacheDay30);
    //}

    ///// <summary>
    ///// 获取过滤缓存
    ///// </summary>
    ///// <param name="userId"></param>
    ///// <returns></returns>
    //[NonAction]
    //public async Task<ConcurrentDictionary<Type, List<long>>> GetOrgList(long userId)
    //{
    //    // 配置用户机构集合缓存
    //    var cacheKey = CommonConst.CacheOrgListKey(userId);
    //    return await _cache.GetAsync<ConcurrentDictionary<Type, List<long>>>(cacheKey);
    //}

    /// <summary>
    /// 获取用户角色
    /// </summary>
    /// <param name="userId"></param>
    /// <returns></returns>
    [NonAction]
    public async Task<int> GetDataScopeType(long userId)
    {
        var cacheKey = CommonConst.CacheMaxDataScopeType(userId);
        return await _cache.GetAsync<int>(cacheKey);
    }

    /// <summary>
    /// 缓存用户角色
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="dataScopeType"></param>
    /// <returns></returns>
    [NonAction]
    public async Task SetDataScopeType(long userId, int dataScopeType)
    {
        var cacheKey = CommonConst.CacheMaxDataScopeType(userId);
        await _cache.SetAsync(cacheKey, dataScopeType, CommonConst.CacheDay30);
    }

    /// <summary>
    /// 获取数据范围缓存（机构Id集合）
    /// </summary>
    /// <param name="userId"></param>
    /// <returns></returns>
    [NonAction]
    public async Task<List<long>> GetUserAllDataScope(long userId)
    {
        var cacheKey = CommonConst.CacheAllDataScope(userId);
        return await _cache.GetAsync<List<long>>(cacheKey);
    }
    /// <summary>
    /// 获取数据范围缓存（用户Id集合）
    /// </summary>
    /// <param name="userId"></param>
    /// <returns></returns>
    [NonAction]
    public async Task<List<long>> GetUsersDataScope(long userId)
    {
        var cacheKey = CommonConst.CacheUsersDataScope(userId);
        return await _cache.GetAsync<List<long>>(cacheKey);
    }

    /// <summary>
    /// 设置用户拥有权限的所有门店ID
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="dataScopes"></param>
    /// <returns></returns>
    [NonAction]
    public async Task SetUserAllDataScope(long userId, List<long> dataScopes)
    {
        var cacheKey = CommonConst.CacheAllDataScope(userId);
        await _cache.SetAsync(cacheKey, dataScopes, CommonConst.CacheDay30);
    }

    /// <summary>
    /// 缓存数据范围（用户Id集合）
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="dataScopes"></param>
    /// <returns></returns>
    [NonAction]
    public async Task SetUsersDataScope(long userId, List<long> dataScopes)
    {
        var cacheKey = CommonConst.CacheUsersDataScope(userId);
        await _cache.SetAsync(cacheKey, dataScopes, CommonConst.CacheDay30);
    }
    /// <summary>
    /// 获取菜单缓存
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="appCode"></param>
    /// <returns></returns>
    public async Task<List<AntDesignTreeNode>> GetMenu(long userId, string appCode)
    {
        var cacheKey = CommonConst.CacheMenuKey(userId, appCode);
        return await _cache.GetAsync<List<AntDesignTreeNode>>(cacheKey);
    }

    /// <summary>
    /// 缓存菜单
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="appCode"></param>
    /// <param name="menus"></param>
    /// <returns></returns>
    [NonAction]
    public async Task SetMenu(long userId, string appCode, List<AntDesignTreeNode> menus)
    {
        if (menus.Count > 0)
        {
            var cacheKey = CommonConst.CacheMenuKey(userId, appCode);
            await _cache.SetAsync(cacheKey, menus, CommonConst.CacheDay30);
        }
    }

    /// <summary>
    /// 获取权限缓存（按钮）
    /// </summary>
    /// <param name="userId"></param>
    /// <returns></returns>
    public async Task<List<string>> GetPermission(long userId)
    {
        var cacheKey = CommonConst.CachePermissionKey(userId);
        return await _cache.GetAsync<List<string>>(cacheKey);
    }

    /// <summary>
    /// 缓存权限
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="permissions"></param>
    /// <returns></returns>
    [NonAction]
    public async Task SetPermission(long userId, List<string> permissions)
    {
        var cacheKey = CommonConst.CachePermissionKey(userId);
        await _cache.SetAsync(cacheKey, permissions, CommonConst.CacheDay30);
    }

    /// <summary>
    /// 获取所有按钮权限
    /// </summary>
    /// <returns></returns>
    public async Task<List<string>> GetAllPermission()
    {
        return await _cache.GetAsync<List<string>>(CommonConst.CacheAllPermission);
    }

    /// <summary>
    /// 设置所有按钮权限
    /// </summary>
    /// <param name="permissions"></param>
    /// <returns></returns>
    public async Task SetAllPermission(List<string> permissions)
    {
        await _cache.SetAsync(CommonConst.CacheAllPermission, permissions, CommonConst.CacheDay30);
    }
}