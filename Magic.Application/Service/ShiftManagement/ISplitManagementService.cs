using Magic.Application.Service.ShiftManagement.Dto;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace Magic.Application.Service.ShiftManagement
{
    public interface ISplitManagementService
    {
        Task<dynamic> GetAppointmentRecord([FromQuery] GetAppointmentRecordInput input);
        Task<dynamic> GetSplitDate();
        Task<dynamic> GetSplitTime([FromQuery] GetSplitTimeInput input);
        Task<dynamic> GetSchedulingRecords([FromQuery] GetSchedulingRecordsInput input);
        Task SplitCar([Required] SplitCarInput input);
        Task<dynamic> AppointmentRecordsDetail([Required] AppointmentRecordsDetailInput input);
        Task CancelSplit(CancelSplitInput input);
    }
}
