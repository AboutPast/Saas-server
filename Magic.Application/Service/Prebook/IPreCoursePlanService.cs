using Magic.Application.Service.Prebook.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Magic.Application.Service.Prebook
{
    public interface IPreCoursePlanService
    {
        Task AddPreCoursePlan(AddPlanInput input);
        Task DeletePreCoursePlan(DeletePlanInput input);
        Task<dynamic> GetPreCoursePlan([FromQuery] GetPlanInput input);
        Task<dynamic> PreCoursePlanDetail([FromQuery] PreCoursePlanDetailInput input);
        Task<dynamic> GetPreTimeplanName();
        Task<object> QueryPreCoursesettings([FromQuery] QueryPreCoursesettingsInput input);
        Task UpdatePlan(UpdateCoursePlan input);
    }
}
