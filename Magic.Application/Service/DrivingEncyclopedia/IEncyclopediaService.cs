using Magic.Application.Service.DrivingEncyclopedia.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Magic.Application.Service.DrivingEncyclopedia
{
    public interface IEncyclopediaService
    {
        Task<dynamic> GetEncyclopedia();
        Task AddEncyclopedia(AddEncyclopediaInput input);
        Task DeleteEncyclopedia(DeleteEncyclopediaInput input);
        Task UpdateEncyclopedia(UpdateEncyclopediaInput input);
        Task<dynamic> EncyclopediaDetail(EncyclopediaDetailInput input);
        Task<dynamic> GetEncyclopediaType();
        Task<object> QueryEncyclopedia([FromQuery] QueryEncyclopediaInput input);
    }
}
