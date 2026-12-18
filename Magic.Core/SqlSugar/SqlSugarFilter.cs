using FreeRedis;
using Furion;

namespace Magic.Core.SqlSugar
{
    public class SqlSugarFilter
    {
        /// <summary>
        /// 删除用户机构缓存
        /// </summary>
        /// <param name="userId"></param>
        public static void DeleteUserOrgCache(long userId)
        {
            var cache = App.GetService<IRedisClient>();

            // 删除用户机构集合缓存,删除最大数据权限缓存,删除用户机构（数据范围）缓存——过滤器
            cache.DelAsync(CommonConst.CacheAllDataScope(userId), CommonConst.CacheMaxDataScopeType(userId), CommonConst.CacheUsersDataScope(userId));
        }
    }
}