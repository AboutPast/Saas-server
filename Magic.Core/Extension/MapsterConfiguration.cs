using FreeRedis;
using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Magic.Core;

/// <summary>
/// Mapster类型转换全局配置
/// </summary>
public static class MapsterConfiguration
{
    public static void RegisterMappings()
    {
        // string -> List<string>
        TypeAdapterConfig<string, List<string>>.NewConfig()
            .MapWith(str => ConvertStringToList(str));

        // List<string> -> string
        TypeAdapterConfig<List<string>, string>.NewConfig()
            .MapWith(list => ConvertListToString(list));
    }

    private static List<string> ConvertStringToList(string str)
    {
        if (string.IsNullOrWhiteSpace(str))
            return new List<string>();

        return str.Split(new[] { ',', '，' }, StringSplitOptions.RemoveEmptyEntries)
                  .Select(s => s.Trim())
                  .Where(s => !string.IsNullOrEmpty(s))
                  .ToList();
    }

    private static string ConvertListToString(List<string> list)
    {
        return list == null ? string.Empty : string.Join(",", list);
    }
}