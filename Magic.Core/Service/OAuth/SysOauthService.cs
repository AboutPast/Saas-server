using FreeRedis;
using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Furion.FriendlyException;
using Furion.LinqBuilder;
using Magic.Application.Enum;
using Magic.Core.Entity;
using Magic.Core.Service.OAuth.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;


namespace Magic.Core.Service;

/// <summary>
/// OAuth服务
/// </summary>
[ApiDescriptionSettings(Name = "OAuth", Order = 159)]
[AllowAnonymous]
public class SysOauthService : ISysOauthService, IDynamicApiController, ITransient
{
    private readonly HttpContext _httpContext;
    private readonly WechatOAuth _wechatOAuth;
    private readonly SqlSugarRepository<SysOauthUser> _sysOauthUserRep;
    private readonly IRedisClient _redisClient;

    public SysOauthService(IHttpContextAccessor httpContextAccessor, WechatOAuth wechatOAuth,
        SqlSugarRepository<SysOauthUser> sysOauthUserRep,
        IRedisClient redisClient)
    {
        _httpContext = httpContextAccessor.HttpContext;
        _wechatOAuth = wechatOAuth;
        _sysOauthUserRep = sysOauthUserRep;
        _redisClient = redisClient;
    }

    /// <summary>
    /// 获取微信Openid
    /// </summary>
    [HttpPost("oauth/WchatGetOpenid")]
    public async Task<dynamic> WechatGetOpenid(GetOpenidInput input)
    {
        var accessTokenModel = await _wechatOAuth.GetOpenidAsync(input.Code);
        if (accessTokenModel.SessionKey == null && accessTokenModel.OpenId == null) throw Oops.Bah(ErrorCode.W0001);
        var sysOauthUser = new SysOauthUser()
        {
            Openid = accessTokenModel.OpenId,
            Unionid = accessTokenModel.Unionid,
            SessionKey = accessTokenModel.SessionKey,
            UserType = 0,
            IsLogin = BoolEnum.是
        };
        var isExist = await _sysOauthUserRep.AnyAsync(o => o.Openid == accessTokenModel.OpenId && o.IsDeleted == false);
        if (!isExist) await _sysOauthUserRep.InsertAsync(sysOauthUser);

        var user = await _sysOauthUserRep.FirstOrDefaultAsync(o => o.Openid == accessTokenModel.OpenId && o.IsDeleted == false);
        if (user.SessionKey != accessTokenModel.SessionKey)
        {
            await _sysOauthUserRep.AsUpdateable(sysOauthUser).UpdateColumns(u => u.SessionKey)
                .Where(u => u.Openid == accessTokenModel.OpenId)
                .ExecuteCommandAsync();
        }

        var output = new GetOpenidOutput()
        {
            Openid = accessTokenModel.OpenId,
            IsGetPhone = user.Phone.IsNullOrEmpty()
        };
        return output;
    }

    /// <summary>
    /// 微信回调
    /// </summary>
    /// <returns></returns>
    [HttpPost("oauth/wechatcallback")]
    public Task WechatLoginCallback()
    {
        #region 旧登录
        /*        var accessTokenModel = await _wechatOAuth.GetOpenidAsync(input.Code);
        if (accessTokenModel.SessionKey == null && accessTokenModel.OpenId == null) throw Oops.Bah(ErrorCode.W0001);
        var sysOauthUser = new SysOauthUser()
        {
            Openid = accessTokenModel.OpenId,
            Unionid = accessTokenModel.Unionid,
            SessionKey = accessTokenModel.SessionKey,
            UserType = 0,
            IsLogin = true
        };
        var openid = new SysOauthServiceInput()
        {
            Openid = accessTokenModel.OpenId,
            Unionid = accessTokenModel.Unionid,
            UserType = 0,
            UserId = 0,
            IsGetPhone = true
        };
        var isExist = await _sysOauthUserRep.AnyAsync(o => o.Openid == accessTokenModel.OpenId);
        if (!isExist) await _sysOauthUserRep.InsertAsync(sysOauthUser);
        var user = await _sysOauthUserRep.FirstOrDefaultAsync(o => o.Openid == accessTokenModel.OpenId);
        if (user.SessionKey != accessTokenModel.SessionKey)
        {
            await _sysOauthUserRep.AsUpdateable(sysOauthUser).UpdateColumns(u => u.SessionKey)
                .Where(u => u.Openid == accessTokenModel.OpenId)
                .ExecuteCommandAsync();
        }
        if (user.IsLogin == false) return openid;
        openid.UserType = user.UserType;
        openid.UserId = user.UserId;
        if (user.Phone != null) openid.IsGetPhone = false;
        return openid;*/
        #endregion
        return Task.CompletedTask;
    }

    /// <summary>
    /// 获取微信用户基本信息
    /// </summary>
    /// <param name="token"></param>
    /// <param name="openId"></param>
    /// <returns></returns>
    [HttpGet("oauth/wechat/user")]
    public async Task<dynamic> GetWechatUserInfo([FromQuery] string token, [FromQuery] string openId)
    {
        return await _wechatOAuth.GetUserInfoAsync(token, openId);
    }
    /// <summary>
    /// 获取电话号码
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    /// <exception cref="System.NotImplementedException"></exception>
    [HttpPost("oauth/wechatGetPhone")]
    public async Task<dynamic> GetPhone([Required] PhoneInput input)
    {
        var isExist = await _sysOauthUserRep.AnyAsync(o => o.Openid == input.OpenId && o.Phone == null && o.IsDeleted == false);
        if (isExist)
        {
            string phoneInfo;
            #region 解密获取电话
            var user = await _sysOauthUserRep.FirstOrDefaultAsync(u => u.Openid == input.OpenId && u.IsDeleted == false);
            TelUserInfoModel phone = MiniProgramUtil.AESDecrypt(input.EncryptedDataStr, user.SessionKey, input.Iv);
            #endregion
            if (phone != null)
            {
                phoneInfo = phone.PurePhoneNumber;
            }
            else
            {
                #region 用code换取电话
                var codephone = await _wechatOAuth.GetPhoneNumber(input.Code);
                phoneInfo = codephone.PurePhoneNumber;
                #endregion
            }

            await _sysOauthUserRep.AsUpdateable(new SysOauthUser() { Phone = phoneInfo })
                .UpdateColumns(u => u.Phone)
                .Where(u => u.Openid == input.OpenId)
                .ExecuteCommandAsync();
            return phoneInfo;
        }
        var Userphone = await _sysOauthUserRep.Where(u => u.Openid == input.OpenId && u.IsDeleted == false).Select(u => u.Phone).FirstAsync();
        return Userphone;
    }

    /// <summary>
    /// 登录
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("oauth/wechatLogin")]
    public async Task<dynamic> WechatLogin(WechatLoginInput input)
    {
        var user = await _sysOauthUserRep.FirstOrDefaultAsync(u => u.Openid == input.OpenId && u.IsDeleted == false) ?? throw Oops.Bah(ErrorCode.A0001);
        if (user.IsLogin == BoolEnum.否)
        {
            await _sysOauthUserRep.AsUpdateable(new SysOauthUser() { IsLogin = BoolEnum.是 })
                .UpdateColumns(u => u.IsLogin).Where(u => u.Openid == input.OpenId)
                .ExecuteCommandAsync();
        }
        var output = new WechatLoginOutput()
        {
            UserType = user.UserType,
            UserId = user.UserId,
            Phone = user.Phone,
        };
        var key = $"IsSysOauthUser:IsSysOauthUser_{input.OpenId}";
        await _redisClient.SetAsync(key, true, CommonConst.CacheDay1);
        return output;
    }
}
