using Magic.Application.Service.ShiftManagement.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Magic.Application.Service.ShiftManagement
{
    public interface IShiftManagementService
    {
        Task<dynamic> GetShiftManagement([FromQuery] ShiftManagementInput input);
        Task AddShiftManagement(AddshiftmanagementInput input);
        Task DeleteShiftManagement(DeleteshiftmanagementInput input);
        Task<dynamic> ShiftManagementDetail(ShiftManagementDetailInput input);
        Task UpdateShiftManagement(UpdateShiftManagementInput inpit);
        Task DeleteShiftTime(DeleteShiftTimeInput input);
        Task UpdateShiftManagementStatus(UpdateShiftManagementStatusInput input);
        Task<dynamic> GetNotScheduledStreetTown([FromQuery] GetNotScheduledStreetTownInput input);
    }
}
