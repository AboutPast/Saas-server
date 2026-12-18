using Furion;
using Furion.DataEncryption;
using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Furion.FriendlyException;
using Furion.LinqBuilder;
using Magic.Core.Entity;
using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UAParser;

namespace Magic.Core.Service;

/// <summary>
/// 登录授权相关服务
/// </summary>
[ApiDescriptionSettings(Name = "Auth", Order = 160)]
public class AuthService : IAuthService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<SysUser> _sysUserRep; // 用户表仓储  
    private readonly SqlSugarRepository<SysAllUser> _sysAllUserRep; // 所有用户表仓储  
    private readonly SqlSugarRepository<SysTenant> _sysTenantRep;

    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ISysRoleService _sysRoleService; // 系统角色服务  
    private readonly ISysMenuService _sysMenuService; // 系统菜单服务
    private readonly ISysAppService _sysAppService; // 系统应用服务

    public AuthService(SqlSugarRepository<SysUser> sysUserRep, SqlSugarRepository<SysTenant> sysTenantRep,
        IHttpContextAccessor httpContextAccessor, SqlSugarRepository<SysAllUser> sysAllUserRep,
        ISysRoleService sysRoleService, ISysMenuService sysMenuService,
        ISysAppService sysAppService
        )
    {
        _sysUserRep = sysUserRep;
        _sysAllUserRep = sysAllUserRep;
        _sysTenantRep = sysTenantRep;
        _httpContextAccessor = httpContextAccessor;
        _sysRoleService = sysRoleService;
        _sysMenuService = sysMenuService;
        _sysAppService = sysAppService;
    }

    ///// <summary>
    ///// 模拟租户登录
    ///// </summary>
    ///// <param name="input"></param>
    ///// <remarks>默认用户名/密码：admin/admin</remarks>
    ///// <returns></returns>
    //[HttpPost("/simulationTenantLogin")]
    //public async Task<string> SimulationLoginAsync([Required] LoginInput input)
    //{
    //    SysTenant tenant = null;

    //    if (input.TenantId > 0)
    //    {
    //        tenant = _sysTenantRep.Single(input.TenantId.Value);
    //        if (tenant == null || tenant.IsDeleted)
    //            throw Oops.Bah("租户不存在");
    //    }

    //    var user = _sysAllUserRep.Queryable
    //        .Where(m => m.TenantId == input.TenantId)
    //        .First(u => u.Account.Equals(input.Account));
    //    _ = user ?? throw Oops.Bah(ErrorCode.D1000);

    //    // 验证账号是否被冻结
    //    if (user.Status == CommonStatusEnum.DISABLE)
    //        throw Oops.Bah(ErrorCode.D1017);

    //    // 生成Token令牌
    //    //var accessToken = await _jwtBearerManager.CreateTokenAdmin(user);
    //    var accessToken = JWTEncryption.Encrypt(new Dictionary<string, object>
    //    {
    //        { ClaimConst.CLAINM_USERID, user.Id },
    //        { ClaimConst.TENANT_ID, user.TenantId },
    //        { ClaimConst.CLAINM_ACCOUNT, user.Account },
    //        { ClaimConst.CLAINM_NAME, user.Name },
    //        { ClaimConst.CLAINM_ADMINTYPE, user.AdminType },
    //        //{ ClaimConst.CLAINM_TENANT_TYPE, tenant.TenantType },
    //        { ClaimConst.CLAINM_TENANT_NAME, tenant.Name },
    //    });

    //    // 设置Swagger自动登录
    //    _httpContextAccessor.HttpContext.SigninToSwagger(accessToken);

    //    // 生成刷新Token令牌
    //    var refreshToken = JWTEncryption.GenerateRefreshToken(accessToken, 30);

    //    // 设置刷新Token令牌
    //    _httpContextAccessor.HttpContext.Response.Headers["x-access-token"] = refreshToken;
    //    return accessToken;
    //}

    /// <summary>
    /// 获取当前登录用户信息
    /// </summary>
    /// <returns></returns>
    [HttpGet("getLoginUser")]
    public async Task<LoginOutput> GetLoginUserAsync()
    {
        SysUser user;
        var loginUser = UserManager.GetLoginUser();

        if (loginUser.IsSuperAdmin)
        {
            var allUser = await _sysAllUserRep.Where(o => o.Id == loginUser.UserId).FirstAsync();

            if (allUser == null)
            {
                throw Oops.Bah("未登录");
            }

            user = allUser.Adapt<SysUser>();
        }
        else
        {
            user = _sysUserRep.Single(loginUser.UserId);
            if (user == null) throw Oops.Bah("未登录");
        }

        var userId = user.Id;
        var httpContext = App.HttpContext;
        var loginOutput = user.Adapt<LoginOutput>();

        loginOutput.LastLoginTime = user.LastLoginTime = DateTime.Now;
        var ip = httpContext.GetRemoteIpAddressToIPv4();
        loginOutput.LastLoginIp = user.LastLoginIp = ip;
        var clent = Parser.GetDefault().Parse(httpContext.Request.Headers["User-Agent"]);
        loginOutput.LastLoginBrowser = clent.UA.Family + clent.UA.Major;
        loginOutput.LastLoginOs = clent.OS.Family + clent.OS.Major;

        // 角色信息
        loginOutput.Roles = await _sysRoleService.GetUserRole(userId);

        // 权限信息
        loginOutput.Permissions = await _sysMenuService.GetLoginPermissionList(userId);

        // 数据范围信息(机构Id集合)
        loginOutput.DataScopes = await DataFilterExtensions.GetDataScopeIdList(FilterType.Org);

        // 具备应用信息（多系统，默认激活一个，可根据系统切换菜单）,返回的结果中第一个为激活的系统
        loginOutput.Apps = await _sysAppService.GetLoginApps(userId);

        // 菜单信息
        if (loginOutput.Apps.Count > 0)
        {
            var defaultActiveAppCode = loginOutput.Apps.FirstOrDefault().Code;
            loginOutput.Menus = await _sysMenuService.GetLoginMenusAntDesign(userId, defaultActiveAppCode);
        }

        return loginOutput;
    }

    /// <summary>
    /// 退出
    /// </summary>
    /// <returns></returns>
    [HttpGet("logout")]
    public async Task LogoutAsync()
    {
        _httpContextAccessor.HttpContext.SignoutToSwagger();
        await Task.CompletedTask;
    }

    /// <summary>
    /// 超级管理员切换租户
    /// </summary>
    /// <returns></returns>
    [HttpPost("changeTenant")]
    public async Task<string> ChangeTenant(long tenantId)
    {
        var loginUser = UserManager.GetLoginUser();

        switch (loginUser.AdminType)
        {
            case AdminType.SuperAdmin:
            case AdminType.Agent:
            case AdminType.XwjxUser:
                break;
            default:
                throw Oops.Bah("你无此权限");
        }
        
        var tenantName = await _sysTenantRep.Where(o => o.Id == tenantId)
            .Select(o => o.Name).FirstAsync();

        if (tenantName.IsNullOrEmpty()) throw Oops.Bah("不存在此驾校");
        int expiredTime = 7 * 24 * 60;
        var accessToken = JWTEncryption.Encrypt(new Dictionary<string, object>
        {
            {ClaimConst.CLAINM_USERID, loginUser.UserId},
            {ClaimConst.TENANT_ID, tenantId},
            {ClaimConst.CLAINM_ACCOUNT, loginUser.Account},
            {ClaimConst.CLAINM_NAME, loginUser.Name},
            {ClaimConst.CLAINM_ADMINTYPE, loginUser.AdminType},
            //{ClaimConst.CLAINM_TENANT_TYPE, tenant.TenantType },
            {ClaimConst.CLAINM_TENANT_NAME, tenantName }
        }, expiredTime);
        // 设置Swagger自动登录
        _httpContextAccessor.HttpContext.SigninToSwagger(accessToken);

        // 生成刷新Token令牌
        var refreshToken = JWTEncryption.GenerateRefreshToken(accessToken);

        // 设置刷新Token令牌
        _httpContextAccessor.HttpContext.Response.Headers["x-access-token"] = refreshToken;
        return accessToken;
    }
}