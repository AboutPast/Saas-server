using Furion;
using Furion.DependencyInjection;
using Furion.LinqBuilder;
using IP2Region.Net.Abstractions;
using IP2Region.Net.XDB;
using Microsoft.Extensions.Logging;
using QQWry;
using System;
using System.IO;

namespace Magic.Core;

/// <summary>
/// IP 转省市（ip2region → qqwry 兜底）
/// </summary>
public class IpLocationService : ISingleton, IDisposable
{
    private readonly ISearcher _ip2Searcher;
    private readonly QQWryIpSearch _qqwry;
    private readonly ILogger<IpLocationService> _logger;

    public IpLocationService(ILogger<IpLocationService> logger)
    {
        _logger = logger;
        var basePath = App.HostEnvironment.ContentRootPath;
        // ===== ip2region ===== https://github.com/lionsoul2014/ip2region/tree/master/data
        var ip2DbPath = Path.Combine(basePath, "wwwroot", "data", "ip2region_v4.xdb");
        _ip2Searcher = new Searcher(CachePolicy.VectorIndex, ip2DbPath);
        // ===== qqwry ===== https://github.com/metowolf/qqwry.dat
        var qqwryPath = Path.Combine(basePath, "wwwroot", "data", "qqwry.dat");
        _qqwry = new QQWryIpSearch(new QQWryOptions(qqwryPath));
    }

    public (string Province, string City) Locate(string ip)
    {
        if (!System.Net.IPAddress.TryParse(ip, out _))
            return (string.Empty, string.Empty);

        if (ip == "127.0.0.1")
        {
            return ("广东省", "广州市");
        }

        // 1️⃣ 先试 ip2region
        var result = TryIp2Region(ip);
        if (!string.IsNullOrEmpty(result.Province))
            return result;

        // 2️⃣ ip2region 失败 → qqwry 兜底
        result = TryQQWry(ip);

        if (result.City.IsNullOrEmpty())
        {
            if (ip.StartsWith("39.144.215."))
            {
                return ("青海省", "西宁市");
            }

            _logger.LogWarning("未找到ip {0} {1}", ip, result.Province);
        }

        return result;
    }

    #region ip2region

    private (string Province, string City) TryIp2Region(string ip)
    {
        try
        {
            var result = _ip2Searcher.Search(ip);
            if (string.IsNullOrWhiteSpace(result))
                return (string.Empty, string.Empty);

            var parts = result.Split('|');
            if (parts.Length < 5)
                return (string.Empty, string.Empty);

            if (parts[0] != "中国")
                return (string.Empty, string.Empty);

            var province = parts[1]; // 省
            var city = parts[2];     // 市

            if (city == "0")
            {
                city = string.Empty;
                if (province == "0")
                    province = string.Empty;
            }

            return (province, city);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "ip2region查询失败IP={Ip}", ip);
            return (string.Empty, string.Empty);
        }
    }

    #endregion

    #region qqwry

    private (string Province, string City) TryQQWry(string ip)
    {
        try
        {
            var record = _qqwry.GetIpLocation(ip);
            if (string.IsNullOrWhiteSpace(record.Country))
                return (string.Empty, string.Empty);

            // qqwry 格式：省 市（如：广东 广州）
            var parts = record.Country.Trim().Split('–', StringSplitOptions.RemoveEmptyEntries);

            if (parts[0] != "中国" || parts.Length < 3)
                return (string.Empty, string.Empty);
            return (parts[1], parts[2]);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "qqwry 查询失败，IP={Ip}", ip);
            return (string.Empty, string.Empty);
        }
    }

    #endregion

    public void Dispose()
    {
        _ip2Searcher?.Dispose();
        _qqwry?.Dispose();
    }
}