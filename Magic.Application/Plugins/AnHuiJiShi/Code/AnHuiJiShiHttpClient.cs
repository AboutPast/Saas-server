using Furion.LinqBuilder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Net.Http;

namespace Magic.Application.Plugins.AnHuiJiShi;

/// <summary>
/// 安徽模拟机HTTP客户端
/// </summary>
public class AnHuiJiShiHttpClient : ITransient
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<AnHuiJiShiHttpClient> _logger;

    /// <summary>
    /// 安徽模拟机对接接口HttpClient名称
    /// </summary>
    private const string _httpClientName = "AnHuiJiShi";

    /// <summary>
    /// 安徽模拟机对接接口HttpClient名称
    /// </summary>
    private const string _webName = "安庆计时";

    public AnHuiJiShiHttpClient(IHttpClientFactory httpClientFactory, ILogger<AnHuiJiShiHttpClient> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    /// <summary>
    /// POST请求
    /// </summary>
    public async Task<AnHuiJiShiResult<T>> PostAsync<T>(string url, object body = null)
    {
        var content = await PostAsync(url, body);

        if (content.IsNullOrEmpty())
        {
            return new AnHuiJiShiResult<T>();
        }

        return JsonConvert.DeserializeObject<AnHuiJiShiResult<T>>(content);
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
    public async Task<AnHuiJiShiResult<T>> GetAsync<T>(string url)
    {
        var content = await GetAsync(url);

        if (content.IsNullOrEmpty())
        {
            return new AnHuiJiShiResult<T>();
        }

        return JsonConvert.DeserializeObject<AnHuiJiShiResult<T>>(content);
    }

    /// <summary>
    /// GET请求（返回原始字符串）
    /// </summary>
    public async Task<string> GetAsync(string url)
    {
        try
        {
            using HttpClient httpClient = _httpClientFactory.CreateClient(_httpClientName);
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
    /// POST表单上传（MultipartFormData，用于文件上传）
    /// </summary>
    public async Task<AnHuiJiShiResult<T>> PostFormAsync<T>(string url, MultipartFormDataContent content)
    {
        var result = await PostFormAsync(url, content);

        if (result.IsNullOrEmpty())
        {
            return new AnHuiJiShiResult<T>();
        }

        return JsonConvert.DeserializeObject<AnHuiJiShiResult<T>>(result);
    }

    /// <summary>
    /// POST表单上传（返回原始字符串）
    /// </summary>
    public async Task<string> PostFormAsync(string url, MultipartFormDataContent content)
    {
        try
        {
            using var httpClient = _httpClientFactory.CreateClient(_httpClientName);
            var response = await httpClient.PostAsync(url, content);
            var ret = await response.Content.ReadAsStringAsync();
            _logger.LogInformation("{0}PostForm:{1} {2}", _webName, url, ret);
            return ret;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "{0}PostForm:{1}", _webName, url);
            return null;
        }
    }

    /// <summary>
    /// 注册HttpClient到DI容器
    /// </summary>
    public static void ConfigureHttpClient(IServiceCollection services)
    {
        services.AddHttpClient(_httpClientName, client =>
        {
            client.BaseAddress = new Uri(App.Configuration["AnHuiJiShi:Host"]);
            client.Timeout = TimeSpan.FromSeconds(5);
        });
    }
}

/// <summary>
/// 安徽计时返回格式
/// </summary>
/// <typeparam name="T"></typeparam>
[SuppressSniffer]
public class AnHuiJiShiResult<T>
{
    /// <summary>
    /// 状态码
    /// </summary>
    public int errorcode { get; set; }

    /// <summary>
    /// 错误信息
    /// </summary>
    public string message { get; set; }

    /// <summary>
    /// 数据
    /// </summary>
    public T data { get; set; }
}