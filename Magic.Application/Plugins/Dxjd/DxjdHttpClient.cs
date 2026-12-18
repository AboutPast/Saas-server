using Furion.LinqBuilder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Net.Http;

namespace Magic.Application.Plugins.Dxjd;

/// <summary>
/// 大象驾到HTTP客户端
/// </summary>
public class DxjdHttpClient : IDxjdHttpClient, ITransient
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<DxjdHttpClient> _logger;

    /// <summary>
    /// 大象驾到HttpClient名称
    /// </summary>
    private string _httpClientName;

    // 大象驾到API基础地址
    private string _accessKeyId;

    /// <summary>
    /// 大象驾到HttpClient名称
    /// </summary>
    private string _webName;
    //private readonly string _secretKey;

    public DxjdHttpClient(IHttpClientFactory httpClientFactory, ILogger<DxjdHttpClient> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    /// <summary>
    /// 初始化数据
    /// </summary>
    /// <param name="accessKeyId"></param>
    /// <param name="httpClientName"></param>
    /// <param name="webName"></param>
    public void Config(string accessKeyId, string httpClientName, string webName)
    {
        _accessKeyId = accessKeyId;
        _httpClientName = httpClientName;
        _webName = webName;
    }

    /// <summary>
    /// POST请求
    /// </summary>
    public async Task<XnRestfulResult<T>> PostAsync<T>(string url, object body = null)
    {
        var content = await PostAsync(url, body);

        if (content.IsNullOrEmpty())
        {
            return new XnRestfulResult<T>();
        }

        return JsonConvert.DeserializeObject<XnRestfulResult<T>>(content);
    }

    /// <summary>
    /// POST请求（返回原始字符串）
    /// </summary>
    public async Task<string> PostAsync(string url, object body = null)
    {
        body ??= new { };
        var json = JsonConvert.SerializeObject(body);

        try
        {
            using var httpClient = _httpClientFactory.CreateClient(_httpClientName);
            httpClient.GenerateDxjdHeaders(body, _accessKeyId);
            var httpContent = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await httpClient.PostAsync(url, httpContent);
            var ret = await response.Content.ReadAsStringAsync();
            _logger.LogInformation("{0}:{1} {2} {3}", _webName, url, json, ret);
            return ret;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "{0}Post:{1} {2}", _webName, url, json);
            return null;
        }
    }

    /// <summary>
    /// GET请求
    /// </summary>
    public async Task<XnRestfulResult<T>> GetAsync<T>(string url, object queryParams = null)
    {
        var content = await GetAsync(url, queryParams);

        if (content.IsNullOrEmpty())
        {
            return new XnRestfulResult<T>();
        }

        return JsonConvert.DeserializeObject<XnRestfulResult<T>>(content);
    }

    /// <summary>
    /// GET请求（返回原始字符串）
    /// </summary>
    public async Task<string> GetAsync(string url, object queryParams = null)
    {
        try
        {
            using HttpClient httpClient = _httpClientFactory.CreateClient(_httpClientName);
            httpClient.GenerateDxjdHeaders(queryParams, _accessKeyId);
            var response = await httpClient.GetAsync(url);
            var ret = await response.Content.ReadAsStringAsync();
            _logger.LogInformation("{0}Get:{1} {2}", _webName, url, ret);
            return ret;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "{0}Get:{1}", _webName, url);
            return null;
        }
    }

    /// <summary>
    /// 注册HttpClient到DI容器
    /// </summary>
    public static void ConfigureHttpClient(IServiceCollection services)
    {
        services.AddHttpClient(CommonConst.DxjdFundsHttpClientName, client =>
        {
            client.BaseAddress = new Uri(App.Configuration["DxjdFunds:Host"]);
            client.Timeout = TimeSpan.FromSeconds(5);
        });

        services.AddHttpClient(CommonConst.DxjdJiShiHttpClientName, client =>
        {
            client.BaseAddress = new Uri(App.Configuration["DxjdJiShi:Host"]);
            client.Timeout = TimeSpan.FromSeconds(10);//拉取国交学员较慢
        });

        services.AddHttpClient(CommonConst.DxjdAppHttpClientName, client =>
        {
            client.BaseAddress = new Uri(App.Configuration["DxjdApp:Host"]);
            client.Timeout = TimeSpan.FromSeconds(5);
        });
    }
}

/// <summary>
/// 大象驾到HTTP客户端接口
/// </summary>
public interface IDxjdHttpClient
{
    Task<XnRestfulResult<T>> PostAsync<T>(string url, object body = null);
    Task<string> PostAsync(string url, object body = null);
    Task<XnRestfulResult<T>> GetAsync<T>(string url, object queryParams = null);
    Task<string> GetAsync(string url, object queryParams = null);
    /// <summary>
    /// 初始化数据
    /// </summary>
    /// <param name="accessKeyId"></param>
    /// <param name="httpClientName"></param>
    /// <param name="webName"></param>
    void Config(string accessKeyId, string httpClientName, string webName);
}
