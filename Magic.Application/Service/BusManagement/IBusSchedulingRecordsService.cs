using Magic.Application.Service.BusManagement.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Magic.Application.Service.BusManagement
{
    public interface IBusSchedulingRecordsService
    {
        Task AddBusScheduling(AddBusSchedulingInput input);
        Task DeleteBusScheduling(DeleteBusSchedulingInput input);
        Task<dynamic> GetBusScheduling([FromQuery] GetBusSchedulingInput input);
        Task<dynamic> BusSchedulingDetail(BusSchedulingDetailInput input);
        Task UpdateBusScheduling(UpdateBusSchedulingInput input);
        Task<dynamic> GetBusRoutesName();
        Task<dynamic> GetBusRulesName();
    }
}
