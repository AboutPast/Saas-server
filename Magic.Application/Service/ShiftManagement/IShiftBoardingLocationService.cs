using Magic.Application.Service.ShiftManagement.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Magic.Application.Service.ShiftManagement
{
    public interface IShiftBoardingLocationService
    {
        Task AddShiftStreetTowm(AddShiftStreetTowmInput input);
        Task DeleteShiftStreetTowm(DeleteShiftStreetTowmInput input);
        Task<dynamic> GetShiftStreetTowm([FromQuery] GetDate input);
        Task<dynamic> GetAllShiftStreetTowm();
        Task<dynamic> ShiftStreetTowmDetail([FromQuery] ShiftStreetTowmDetailInput input);
        Task UpdateShiftStreetTowm(UpdateShiftStreetTowmInput input);
        Task AddShiftSite(AddShiftSiteInput input);
        Task DeleteShiftSite(DeleteShiftSiteInput input);
        Task<dynamic> GetShiftSite([FromQuery] GetShiftSiteDate input);
        Task<dynamic> GetAllShiftSite([FromQuery] GetAllDate input);
    }
}
