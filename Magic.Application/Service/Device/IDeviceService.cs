using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Magic.Application.Service.Device
{
    public interface IDeviceService
    {
        Task AddDevice(AddDeviceInput input);
        Task DeleteDevice(DeleteDeviceInput input);
        Task<dynamic> GetDeviceData([FromQuery] QueryDeviceInput input);
        Task<object> QueryDevicePageList([FromQuery] DeviceInput input);
        Task UpdateDevice(UpdateDeviceInput input);
        //Task<dynamic> ExportDevice([FromQuery] ExportDeviceInput input);
        Task ImportDevice(IFormFile file);
    }
}
