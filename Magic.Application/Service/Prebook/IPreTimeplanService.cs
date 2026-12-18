using Magic.Application.Service.PreBook.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Magic.Application.Service.Prebook
{
    public interface IPreTimeplanService
    {
        Task AddPreTimeplan(AddPreTimeplanInput input);
        Task DeletePreTimeplan(DeletePreTimeplanInput input);
        Task DeleteCourseSetting(DeleteCourseSettingsInput input);
        Task<dynamic> GetPreTimeplan([FromQuery] GetPreTimeplanInput input);
        Task<dynamic> PreTimeplanDetail([FromQuery] PreTimeplanDetailInput input);
        Task UdatePreTimeplan(UpdatePreTimeplanInput input);
        Task UpdateStatus(UpdateTimeplanStatusInput input);
    }
}
