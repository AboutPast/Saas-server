using FreeRedis;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Magic.Core;

public static class RedisClientExtensions
{
    /// <summary>
    /// 批量删除前缀是指定值的redis缓存
    /// </summary>
    /// <param name="redis"></param>
    /// <param name="prefix">需要删除的缓存前缀</param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    public static async Task<long> DeleteKeysByPrefixAsync(
        this IRedisClient redis,
        string prefix,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(prefix))
            throw new ArgumentException("前缀不能为空", nameof(prefix));

        long deletedCount = 0;
        long cursor = 0;
        const int batchSize = 500;
        prefix = CommonConst.CachePrefix + prefix; //直接加上统一缓存前缀，提高编码效率

        do
        {
            cancellationToken.ThrowIfCancellationRequested();
            var result = await redis.ScanAsync(cursor, $"{prefix}*", batchSize, null);
            cursor = result.cursor;
            var keys = result.items;
            
            if (keys != null && keys.Length > 0)
            {
                await redis.DelAsync(keys.Select(o => o.Replace(CommonConst.CachePrefix, string.Empty)).ToArray());
                deletedCount += keys.Length;
            }
        } while (cursor != 0);

        return deletedCount;
    }

    //public static long DeleteKeysByPrefix(this IRedisClient redis, string prefix)
    //{
    //    return DeleteKeysByPrefixAsync(redis, prefix).ConfigureAwait(false).GetAwaiter().GetResult();
    //}
}