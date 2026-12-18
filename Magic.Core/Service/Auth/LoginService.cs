using Furion;
using Furion.DataEncryption;
using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Furion.FriendlyException;
using Magic.Core.Entity;
using Magic.Core.SqlSugar;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace Magic.Core.Service;

/// <summary>
/// 登录授权相关服务
/// </summary>
[ApiDescriptionSettings(Name = "Auth", Order = 160)]
[AllowAnonymous]
public class LoginService : ILoginService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<SysAllUser> _sysAllUserRep; // 所有用户表仓储
    private readonly SqlSugarRepository<SysTenant> _sysTenantRep;

    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IClickWordCaptcha _captchaHandle; // 验证码服务

    public LoginService(SqlSugarRepository<SysAllUser> sysAllUserRep, 
        SqlSugarRepository<SysTenant> sysTenantRep, 
        IHttpContextAccessor httpContextAccessor,
        IClickWordCaptcha captchaHandle)
    {
        _sysAllUserRep = sysAllUserRep;
        _sysTenantRep = sysTenantRep;
        _httpContextAccessor = httpContextAccessor;
        _captchaHandle = captchaHandle;
    }

    /// <summary>
    /// 用户登录
    /// </summary>
    /// <param name="input"></param>
    /// <remarks>默认用户名/密码：admin/admin</remarks>
    /// <returns></returns>
    [HttpPost("/login")]
    public async Task<string> LoginAsync([Required] LoginInput input)
    {
        // 获取加密后的密码
        var encryptPassword = MD5Encryption.Encrypt(input.Password);

        // 判断用户名和密码是否正确(排除全局多租户过滤器)Filter(null,true)
        var user = _sysAllUserRep.Queryable
            .WhereIF(input.TenantId > 0, m => m.TenantId == input.TenantId).First(u =>
                u.Account.Equals(input.Account) && u.Password.Equals(encryptPassword));
        _ = user ?? throw Oops.Bah(ErrorCode.D1000);

        // 验证账号是否被冻结
        if (user.Status == CommonStatus.DISABLE)
            throw Oops.Bah(ErrorCode.D1017);
        //获取对应租户
        var tenant = _sysTenantRep.Single(user.TenantId);
        // 生成Token令牌
        //var accessToken = await _jwtBearerManager.CreateTokenAdmin(user);
        int expiredTime = input.Isautomatic ? 7 * 24 * 60 : 24 * 60;
        var accessToken = JWTEncryption.Encrypt(new Dictionary<string, object>
        {
            {ClaimConst.CLAINM_USERID, user.Id},
            {ClaimConst.TENANT_ID, user.TenantId},
            {ClaimConst.CLAINM_ACCOUNT, user.Account},
            {ClaimConst.CLAINM_NAME, user.Name},
            {ClaimConst.CLAINM_ADMINTYPE, user.AdminType},
            //{ClaimConst.CLAINM_TENANT_TYPE, tenant.TenantType },
            {ClaimConst.CLAINM_TENANT_NAME, tenant.Name },
            {ClaimConst.CLAINM_OrgId, user.OrgId},
        }, expiredTime);
        // 设置Swagger自动登录
        _httpContextAccessor.HttpContext.SigninToSwagger(accessToken);

        // 生成刷新Token令牌
        var refreshToken = JWTEncryption.GenerateRefreshToken(accessToken);

        // 设置刷新Token令牌
        _httpContextAccessor.HttpContext.Response.Headers["x-access-token"] = refreshToken;
        //清除菜单与权限缓存
        //await _redisClient.DeleteKeysByPrefixAsync($"{CommonConst.CACHE_DIR}{CommonConst.CACHE_KEY_MENU}{user.Id}");
        //await _redisClient.DeleteKeysByPrefixAsync($"{CommonConst.CACHE_DIR}{CommonConst.CACHE_KEY_PERMISSION}{user.Id}");

        var db = SqlSugarFactory.GetClient(nameof(SysUser), user.TenantId);
        var ip = _httpContextAccessor.HttpContext.GetRemoteIpAddressToIPv4();
        await db.Updateable<SysUser>().Where(o => o.Id == user.Id).SetColumns(o => new SysUser
        {
            LastLoginIp = ip,
            LastLoginTime = DateTime.UtcNow
        }).ExecuteCommandAsync();
        return accessToken;
    }

    /// <summary>
    /// 获取验证码开关
    /// </summary>
    /// <returns></returns>
    [HttpGet("getCaptchaOpen")]
    public bool GetCaptchaOpen()
    {
        var config = App.Configuration["CaptchaOpen"];

        if (bool.TryParse(config, out var captchaOpen))
        {
            return captchaOpen;
        }

        return false;
    }

    /// <summary>
    /// 获取验证码（默认点选模式）
    /// </summary>
    /// <returns></returns>
    [HttpPost("captcha/get")]
    [NonUnify]
    public async Task<dynamic> GetCaptcha()
    {
        // 图片大小要与前端保持一致（坐标范围）
        return await Task.FromResult(_captchaHandle.CreateCaptchaImage(_captchaHandle.RandomCode(6), 310, 155));
    }

    /// <summary>
    /// 校验验证码
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("captcha/check")]
    [NonUnify]
    public async Task<dynamic> VerificationCode(ClickWordCaptchaInput input)
    {
        return await Task.FromResult(_captchaHandle.CheckCode(input));
    }
}
