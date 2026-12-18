using Magic.Application.Service.Complaint.Dto;

namespace Magic.Application.Service.Complaint
{
    public interface IComplaintService : IDynamicApiController
    {
        Task<object> GetComplaint([FromQuery] GetComplaintInput input);
        Task AddComplaint(AddComplaintInput input);
        Task DeleteComplaint(DeleteComplaintInput input);
        Task<ComplaintOutput> ComplaintDetail(ComplaintDetailInput input);
        Task Handle(UpdateComplaintInput input);
        Task<IActionResult> ExportComplaint(ExportComplaintInput input);
    }
}