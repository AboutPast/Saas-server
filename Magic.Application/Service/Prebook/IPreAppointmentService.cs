using Magic.Application.Service.Prebook.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Magic.Application.Service.Prebook
{
    public interface IPreAppointmentService
    {
        Task AddPreAppointment(AddPreAppointmentInput input);
        Task DeletePreAppointment(DeletePreAppointmentInput input);
        Task<dynamic> GetPreAppointment([FromQuery] GetPreAppointmentInput input);
        Task<dynamic> PreAppointmentDetail([FromQuery] PreAppointmentDetailInput input);
        Task UpdatePreAppointment(UpdatePreAppointmentInput input);
        Task<dynamic> GetBranchName();
        Task<dynamic> GetPreCourseplanInfo([FromQuery] GetPreCourseplanInfoInput input);
        Task<dynamic> GetCourseTime([FromQuery] GetCourseTimeInput input);
        Task<dynamic> GetCourse(GetCourseInput input);
        Task<dynamic> ExportPreAppointment([FromQuery] ExportPreAppointmentInput input);
    }
}
