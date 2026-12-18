using Magic.Application.Service.ShiftManagement.Dto;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace Magic.Application.Service.ShiftManagement
{
    public interface IShiftAppointmentRecordService
    {
        Task AddShiftAppointmentRecord(AddShiftAppointmentRecordInput input);
        Task DeleteShiftAppointmentRecord(DeleteShiftAppointmentRecordInput input);
        Task<dynamic> ShiftAppointmentRecordDetail([FromQuery] ShiftAppointmentRecordDetailInput input);
        Task<object> QueryRecords([FromQuery]QueryRecordInput input);
        Task<dynamic> ShiftQueryStudent([FromQuery] ShiftQueryStudentInput input);
        Task<dynamic> ShiftQueryStudentAddress(ShiftQueryStudentAddressInput input);
        Task UpdateAppointmentStatus(UpdateStatusInput input);
        Task<dynamic> GetShifRules([FromQuery] GetShifRulesInput input);
    }
}
