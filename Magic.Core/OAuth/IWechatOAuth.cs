using System.Collections.Generic;
using System.Threading.Tasks;

namespace Magic.Core;

public interface IWechatOAuth
{
    Task<TokenModel> GetAccessTokenAsync();
    Task<Code2SessionModel> GetOpenidAsync(string code);
    Task<PhoneInfo> GetPhoneNumber(string phonecode);
    Task<UserInfoModel> GetUserInfoAsync(string accessToken, string openId);
    Task<TokenModel> GetRefreshTokenAsync(string refreshToken);
}
