using Magic.Application.Service.BusManagement.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Magic.Application.Service.BusManagement
{
    public interface IBusRoutesService
    {
        Task AddBusRoutes(AddBusRoutesInput input);
        Task DeleteBusRoutes(DeleteBusRoutesInput input);
        Task<dynamic> GetBusRoutes([FromQuery] GetBusRoutesInput input);
        Task<dynamic> BusRoutesDetail([FromQuery] BusRoutesDetailInput input);
        Task UpdateBusRoutes(UpdateBusRoutesInput input);
        Task AddBusStops(AddBusStopsInput input);
        Task DeleteBusStops(DeleteBusStopsInput input);
        Task<dynamic> BusStopsDetail([FromQuery] BusStopsDetailInput input);
        Task UpdateBusStops(UpdateBusStopsInput input);
    }
}
