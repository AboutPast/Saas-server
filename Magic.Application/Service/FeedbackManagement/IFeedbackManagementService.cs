using Magic.Application.Service.FeedbackManagement.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Magic.Application.Service.FeedbackManagement
{
    public interface IFeedbackManagementService
    {
        Task<dynamic> GetFeedbackManagement([FromQuery] GetFeedbackManagementInput input);
        Task DeleteFeedbackManagement(DeleteFeedbackManagementInput input);
        Task<dynamic> FeedbackManagementDetail(FeedbackManagementDetailInput input);
        Task UpdateFeedbackManagement(UpdateFeedbackManagementInput input);
        Task<IActionResult> ExportFeedbackManagement([FromQuery] ExportFeedbackManagementInput input);
    }
}
