using Furion.DependencyInjection;
using Furion.FriendlyException;
using Furion.RemoteRequest.Extensions;
using Magic.Core.Entity;
using Mapster;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace Magic.Core;

public class WechatOAuth : IWechatOAuth, ISingleton
{
    //private readonly string _authorizeUrl = "https://open.weixin.qq.com/connect/oauth2/authorize";
    private readonly string _authorizeUrl = "https://api.weixin.qq.com/cgi-bin/token";
    //private readonly string _accessTokenUrl = "https://api.weixin.qq.com/sns/oauth2/access_token";
    private readonly string _accessTokenUrl = "https://api.weixin.qq.com/sns/jscode2session";
    private readonly string _refreshTokenUrl = "https://api.weixin.qq.com/sns/oauth2/refresh_token";
    private readonly string _userInfoUrl = "https://api.weixin.qq.com/sns/userinfo";
    private readonly string _userPhone = "https://api.weixin.qq.com/wxa/business/getuserphonenumber";
    private readonly string _userPhoneToken = "https://api.weixin.qq.com/cgi-bin/token";
    private readonly ThirdParty _oauthConfig;

    public WechatOAuth(IOptions<OAuthOptions> options)
    {
        _oauthConfig = options.Value.Wechat;
    }

    /// <summary>
    /// 获取微信Token
    /// </summary>
    /// <returns></returns>
    public async Task<TokenModel> GetAccessTokenAsync()
    {

        var param = new Dictionary<string, string>()
        {   
            ["grant_type"] = "client_credential",
            ["appid"] = _oauthConfig.app_id,
            ["secret"] = _oauthConfig.app_key,
        };
        return  await $"{_authorizeUrl}?{param.ToQueryString()}".GetAsAsync<TokenModel>();
        
    }

    /// <summary>
    /// 获取微信Openid
    /// </summary>
    /// <param name="code"></param>
    /// <returns></returns>
    public async Task<Code2SessionModel> GetOpenidAsync(string code)
    {
        var param = new Dictionary<string, string>()
        {
            ["appid"] = _oauthConfig.app_id,
            ["secret"] = _oauthConfig.app_key,
            ["js_code"] = code,
            ["grant_type"] = "authorization_code"
        };
        var accessTokenModel=await $"{_accessTokenUrl}?{param.ToQueryString()}".GetAsAsync<Code2SessionModel>();
        return accessTokenModel;
    }
    /// <summary>
    /// 获取电话
    /// </summary>
    /// <param name="phonecode"></param>
    /// <returns></returns>
    public async Task<PhoneInfo> GetPhoneNumber(string phonecode )
    {
        var TokenModel =GetAccessTokenAsync().Result;
        var PhoneToken = new Dictionary<string, string>()
        {
            ["access_token"] = TokenModel.AccessToken,
        };
        var PhoneInfo = await $"{_userPhone}?{PhoneToken.ToQueryString()}"
            .SetBody(new {code=phonecode}).PostAsAsync<Phone>();
        if (PhoneInfo.Errcode!=0)
            throw Oops.Bah($"{PhoneInfo.Errmsg}");
        return PhoneInfo.PhoneInfo;
    }
    /// <summary>
    /// 获取微信用户基本信息
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="openId"></param>
    /// <returns></returns>
    public async Task<UserInfoModel> GetUserInfoAsync(string accessToken, string openId)
    {
        var param = new Dictionary<string, string>()
        {
            ["access_token"] = accessToken,
            ["openid"] = openId,
            ["lang"] = "zh_CN",
        };
        var userInfoModel = await $"{_userInfoUrl}?{param.ToQueryString()}".GetAsAsync<UserInfoModel>();
        if (userInfoModel.HasError())
            throw Oops.Bah($"{ userInfoModel.ErrorMessage}");
        return userInfoModel;
    }

    /// <summary>
    /// 刷新微信Token
    /// </summary>
    /// <param name="refreshToken"></param>
    /// <returns></returns>
    public async Task<TokenModel> GetRefreshTokenAsync(string refreshToken)
    {
        var param = new Dictionary<string, string>()
        {
            ["appid"] = _oauthConfig.app_id,
            ["grant_type"] = "refresh_token",
            ["refresh_token"] = refreshToken
        };
        var refreshTokenModel = await $"{_refreshTokenUrl}?{param.ToQueryString()}".GetAsAsync<TokenModel>();
        return refreshTokenModel;
    }
}
