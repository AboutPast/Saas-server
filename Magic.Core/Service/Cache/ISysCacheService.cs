using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Magic.Core.Service;

public interface ISysCacheService
{
    //Task SetOrgList(long userId, object orgFilter);
    //Task<ConcurrentDictionary<Type, List<long>>> GetOrgList(long userId);
    Task<int> GetDataScopeType(long userId);
    Task SetDataScopeType(long userId, int dataScopeType);
    Task<List<long>> GetUserAllDataScope(long userId);
    Task<List<long>> GetUsersDataScope(long userId);
    Task<List<AntDesignTreeNode>> GetMenu(long userId, string appCode);
    Task<List<string>> GetPermission(long userId);
    Task SetUserAllDataScope(long userId, List<long> dataScopes);
    Task SetUsersDataScope(long userId, List<long> dataScopes);
    Task SetMenu(long userId, string appCode, List<AntDesignTreeNode> menus);
    Task SetPermission(long userId, List<string> permissions);
    Task<List<string>> GetAllPermission();

    Task SetAllPermission(List<string> permissions);
}
