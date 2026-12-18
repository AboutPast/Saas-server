using Magic.Core.Service.OAuth.Dto;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace Magic.Core.Service;

public interface ISysOauthService
{
    Task<dynamic> GetWechatUserInfo([FromQuery] string token, [FromQuery] string openId);
    Task<dynamic> WechatGetOpenid(GetOpenidInput input);
    Task WechatLoginCallback();
    Task<dynamic> GetPhone([Required] PhoneInput input);
    Task<dynamic> WechatLogin(WechatLoginInput input);
}
