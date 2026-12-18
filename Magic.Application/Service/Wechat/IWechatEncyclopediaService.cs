using Magic.Application.Service.Wechat.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Magic.Application.Service.Wechat
{
    public interface IWechatEncyclopediaService
    {
        Task<dynamic> GetWechatEncyclopedia([FromQuery] GetWechatEncyclopediaInput input);
    }
}
