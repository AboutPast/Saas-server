using FreeRedis;
using Furion.LinqBuilder;
using Magic.Application.Plugins.Dxjd.Dto;
using Newtonsoft.Json.Linq;

namespace Magic.Application.Plugins.Dxjd;

/// <summary>
/// 大象驾到计时平台接口
/// </summary>
[ApiDescriptionSettings("Application", Name = "DxjdJiShi")]
public class DxjdJiShiApi : IDynamicApiController, ISingleton
{
    private readonly IDxjdHttpClient _dxjdHttpClient;

    public DxjdJiShiApi(IDxjdHttpClient dxjdHttpClient)
    {
        _dxjdHttpClient = dxjdHttpClient;
        _dxjdHttpClient.Config(App.Configuration["DxjdJiShi:AccessKeyId"], CommonConst.DxjdJiShiHttpClientName, "计时平台");
    }

    /// <summary>
    /// 校验计时权限
    /// </summary>
    /// <param name="input">查询参数</param>
    /// <returns>商户列表</returns>
    [HttpPost("/Dxjd/jishi/checkService")]
    public async Task<XnRestfulResult<CheckServiceOutput>> CheckService([FromBody] CheckServiceInput input)
    {
        var result = await _dxjdHttpClient.PostAsync<CheckServiceOutput>("/JiaXun/Student/Document/Check/Service", input);
        return result;
    }

    /// <summary>
    /// 获取计时规则
    /// </summary>
    /// <param name="input">查询参数</param>
    /// <returns>计时规则列表</returns>
    [HttpPost("/Dxjd/jishi/queryRuleData")]
    public async Task<XnRestfulResult<Dictionary<string, RuleData>>> QueryRuleData([FromBody] QueryRuleDataInput input)
    {
        var result = await _dxjdHttpClient.PostAsync<Dictionary<string, RuleData>>("/JiaXun/OwnSchool/Query/Rule/Data", input);
        return result;
    }

    /// <summary>
    /// [StudentApi] 获取广东签到/退二维码
    /// </summary>
    /// <param name="input">请求参数</param>
    /// <returns>二维码</returns>
    [HttpPost("/Dxjd/jishi/getGuangDongQrCode")]
    [StudentApi]
    public async Task<XnRestfulResult<GetGuangDongQrCodeOutput>> GetGuangDongQrCode([FromBody] GetGuangDongQrCodeInput input)
    {
        var result = await _dxjdHttpClient.PostAsync<GetGuangDongQrCodeOutput>("/JiaXun/Get/GuangDong/QrCode", input);
        return result;
    }

    /// <summary>
    /// [StudentApi] 查询广东签到/退码结果
    /// </summary>
    /// <param name="input">请求参数</param>
    /// <returns>签到/退码结果</returns>
    [HttpPost("/Dxjd/jishi/scanGuangDongResult")]
    [StudentApi]
    public async Task<XnRestfulResult<ScanGuangDongResultOutput>> ScanGuangDongResult([FromBody] ScanGuangDongResultInput input)
    {
        var result = await _dxjdHttpClient.PostAsync<ScanGuangDongResultOutput>("/JiaXun/Get/GuangDong/ScanResult", input);

        if (result.Success)
        {
            var loginUser = UserManager.GetLoginUser();
            var key = CommonConst.CacheJishiKey(loginUser);
            var redisClient = App.GetService<IRedisClient>();
            var jishi = await redisClient.GetAsync<UploadTrainRecordBuChuanInput>(key);

            if (jishi != null)
            {
                var callback = JSON.Deserialize<ScanGuangDongCallback>(result.Data.callback);

                if (callback.f == 1)
                {
                    jishi.SigninCode = result.Data.code;
                }
                else
                {
                    jishi.SignoutCode = result.Data.code;
                }

                await redisClient.SetAsync(key, jishi, CommonConst.CacheDay7);
            }
        }
        return result;
    }

    /// <summary>
    /// 上传计时培训数据
    /// </summary>
    /// <param name="input">培训数据</param>
    /// <returns>上传结果</returns>
    [HttpPost("/Dxjd/jishi/uploadTrainRecord")]
    public async Task<XnRestfulResult<UploadTrainRecordOutput>> UploadTrainRecord([FromBody] UploadTrainRecordInput input)
    {
        var result = await _dxjdHttpClient.PostAsync<UploadTrainRecordOutput>("/JiaXun/Train/Record/Upload", input);
        return result;
    }

    /// <summary>
    /// 学员档案信息拉取（国交平台）
    /// </summary>
    /// <remarks>仅限对接了国交平台且提供了学员查询接口的地区，如天津、山东、陕西、西安、滁州等地区</remarks>
    /// <param name="input">查询参数</param>
    /// <returns>学员档案信息</returns>
    [HttpPost("/Dxjd/jishi/pullGuoJiaoStudentDocument")]
    public async Task<XnRestfulResult<PullGuoJiaoStudentDocumentOutput>> PullGuoJiaoStudentDocument([FromBody] PullGuoJiaoStudentDocumentInput input)
    {
        var result = await _dxjdHttpClient.PostAsync<PullGuoJiaoStudentDocumentOutput>("/JiaXun/Student/Document/Pull/GuoJiao", input);
        return result;
    }

    /// <summary>
    /// 教学日志分页列表查询（模拟类型）
    /// </summary>
    /// <param name="input">查询参数（驾校ID、时间范围、分页）</param>
    /// <returns>教学日志分页列表</returns>
    [HttpPost("/Dxjd/jishi/teachingLogQueryList")]
    public async Task<XnRestfulResult<TeachingLogQueryListOutput>> TeachingLogQueryList([FromBody] TeachingLogQueryListInput input)
    {
        var result = await _dxjdHttpClient.PostAsync<TeachingLogQueryListOutput>("/JiaXun/Teaching/Log/Query/List", input);
        return result;
    }
}