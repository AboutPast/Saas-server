using Magic.Application.Service.Car.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Magic.Application.Service.Car
{
    public interface ICarService
    {
        Task AddCar(AddCarInput input);
        Task DeleteCar(DeleteCarInput input);
        Task<dynamic> GetCarData([FromQuery] QueryCarInput input);
        Task<object> QueryCarPageList([FromQuery] CarInput input);
        Task UpdateCar(UpdateCarInput input);
    }
}
