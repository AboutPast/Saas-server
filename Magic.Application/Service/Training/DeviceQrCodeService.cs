using Magic.Application.Plugins.Dxjd;
using Magic.Application.Plugins.Dxjd.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;

/// <summary>
/// 设备二维码服务
/// </summary>
[ApiDescriptionSettings("Application", Name = "device")]
public class DeviceQrCodeService : IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<SysTenant> _tenantRep;
    private readonly SqlSugarRepository<AgentTenant> _agentTenantRep;
    private readonly DxjdAppApi _dxjdAppApi;
    private readonly ILogger<DeviceQrCodeService> _logger;

    public DeviceQrCodeService(SqlSugarRepository<SysTenant> tenantRep,
        SqlSugarRepository<AgentTenant> agentTenantRep,
            DxjdAppApi dxjdAppApi,
            ILogger<DeviceQrCodeService> logger)
    {
        _tenantRep = tenantRep;
        _logger = logger;
        _dxjdAppApi = dxjdAppApi;
        _agentTenantRep = agentTenantRep;
    }

    /// <summary>
    /// 获取模拟器二维码
    /// </summary>
    [HttpPost("/device/getQrCode")]
    [AllowAnonymous]
    public async Task<GetDeviceQrCodeOutput> GetQrCode(GetSimulatorQrCodeInput input)
    {
        var trainLoginType = await _tenantRep.Where(o => o.Id == input.TenantId)
            .Select(o => o.TrainLoginType).FirstAsync();

        switch (trainLoginType)
        {
            case 1:
                var result = await _dxjdAppApi.GetSimulatorQrCode(input);

                if (!result.Success)
                {
                    _logger.LogError("获取大象驾到二维码失败 {0} {1}", result.Message, JSON.Serialize(input));
                    throw Oops.Bah("获取大象驾到二维码失败 {0}", result.Message);
                }

                return new GetDeviceQrCodeOutput
                {
                    ExpireTime = result.Data.ExpireTime,
                    Type = 1,
                    URL = result.Data.URL,
                    VerificationCode = result.Data.VerificationCode
                };
            case 2:
                var expireTime = DateTimeOffset.UtcNow.AddMinutes(2).ToUnixTimeSeconds();
                var ids = CommonConst.JingHaoTenantIds;

                if (ids == null)
                {
                    ids = await _agentTenantRep.Where(o => o.UserId == 809175824576581).Select(o => o.TenantId).ToListAsync();
                }
                
                var host = ids.Contains(input.TenantId) ? CommonConst.JingHaoBgHost : CommonConst.BgHost;//景皓代理的驾校走特殊UI

                return new GetDeviceQrCodeOutput
                {
                    URL = $"{host}/h5/#/login-account?tenantId={input.TenantId}&deviceId={input.DeviceId}&orgId={input.OrgId}&expTime={expireTime}",
                    Type = 2,
                    ExpireTime = expireTime
                };
            case 3:
                var expTime = DateTimeOffset.UtcNow.AddMinutes(2).ToUnixTimeSeconds();

                return new GetDeviceQrCodeOutput
                {
                    URL = $"{CommonConst.BgHost}/h5/#/login-by-phone?tenantId={input.TenantId}&deviceId={input.DeviceId}&orgId={input.OrgId}&expTime={expTime}",
                    Type = 2,
                    ExpireTime = expTime
                };
            default:
                throw Oops.Bah("无法获取二维码");
        }
    }
}