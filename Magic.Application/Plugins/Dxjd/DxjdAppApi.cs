using Magic.Application.Plugins.Dxjd.Dto;
using Microsoft.AspNetCore.Authorization;

namespace Magic.Application.Plugins.Dxjd;

/// <summary>
/// 大象驾到APP接口
/// </summary>
[ApiDescriptionSettings("Application", Name = "DxjdApp")]
public class DxjdAppApi : IDynamicApiController, ISingleton
{
    private readonly IDxjdHttpClient _dxjdHttpClient;

    public DxjdAppApi(IDxjdHttpClient dxjdHttpClient)
    {
        _dxjdHttpClient = dxjdHttpClient;
        _dxjdHttpClient.Config(App.Configuration["DxjdApp:AccessKeyId"], CommonConst.DxjdAppHttpClientName, "大象驾到APP");
    }

    /// <summary>
    /// 模拟器获取登录码/url
    /// </summary>
    /// <param name="input">请求参数</param>
    /// <returns>登录码信息</returns>
    [HttpPost("/Dxjd/app/getSimulatorQrCode")]
    [AllowAnonymous]
    public async Task<XnRestfulResult<GetSimulatorQrCodeOutput>> GetSimulatorQrCode([FromBody] GetSimulatorQrCodeInput input)
    {
        var result = await _dxjdHttpClient.PostAsync<GetSimulatorQrCodeOutput>("/api/Simulator/Get/QR/Code", input);
        return result;
    }
}