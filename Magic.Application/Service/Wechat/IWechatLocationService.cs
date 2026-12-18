using Magic.Application.Service.Wechat.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Magic.Application.Service.Wechat
{
    public interface IWechatLocationService
    {
        Task<dynamic> GetWechatStreetTown();
        Task<dynamic> GetWechatSite([FromQuery] GetWechatSiteInput input);
        Task WechatLocation(WechatLocationInput input);
        Task<object> QueryWechatLocation(QueryWechatLocationInput input);
    }
}
