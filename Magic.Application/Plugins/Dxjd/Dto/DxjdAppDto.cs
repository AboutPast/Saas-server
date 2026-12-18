using System.ComponentModel.DataAnnotations;

namespace Magic.Application.Plugins.Dxjd.Dto;

/// <summary>
/// 模拟器获取登录码/url输入
/// </summary>
public class GetSimulatorQrCodeInput
{
    /// <summary>
    /// 设备号（设备的唯一编码）
    /// </summary>
    public string Client { get; set; }

    /// <summary>
    /// 租户id
    /// </summary>
    [Range(1, long.MaxValue)]
    public long TenantId { get; set; }

    /// <summary>
    /// 门店id
    /// </summary>
    [Range(1, long.MaxValue)]
    public long OrgId { get; set; }

    /// <summary>
    /// 设备id（设备的唯一id）
    /// </summary>
    [Range(1, long.MaxValue)]
    public long DeviceId { get; set; }
}

/// <summary>
/// 模拟器获取登录码/url输出
/// </summary>
public class GetSimulatorQrCodeOutput
{
    /// <summary>
    /// 二维码地址
    /// </summary>
    public string URL { get; set; }

    /// <summary>
    /// 唯一验证码
    /// </summary>
    public string VerificationCode { get; set; }

    /// <summary>
    /// 过期时间戳（毫秒级）
    /// </summary>
    public long ExpireTime { get; set; }
}

/// <summary>
/// 模拟器获取登录码/url输出
/// </summary>
public class GetDeviceQrCodeOutput : GetSimulatorQrCodeOutput
{
    /// <summary>
    /// 1大象Pro二维码 2链接(需转成二维码)
    /// </summary>
    public int Type { get; set; }
}