using Magic.Application.Service.ShiftManagement.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Magic.Application.Service.ShiftManagement
{
    public interface IShiftSchedulingRecordsService
    {
        Task<dynamic> GetShiftSchedulingRecords([FromQuery] ShiftSchedulingRecordsInput input);
        Task<dynamic> GetCoachInformation();
        Task<dynamic> GetShiftCarInfo([FromQuery] ShiftCarInfoInput input);
        Task AddShiftSchedulingRecords(AddShiftSchedulingRecordsInput input);
        Task DeleteShiftSchedulingRecords(DeleteShiftSchedulingRecordsInput input);
        Task<dynamic> ShiftSchedulingRecordsDetail([FromQuery] ShiftSchedulingRecordsDetailInput input);
        Task UpdateShiftSchedulingRecords(UpdateShiftSchedulingRecordsInput input);

    }
}
