using Magic.Application.Service.ForeignStudents.Dto;
using Magic.Application.Service.Wechat.Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Magic.Application.Service.Wechat
{
    public interface IMepageService
    {
        Task<dynamic> Verification(VerificationInput input);
        Task<object> QueryAppointment([FromQuery] QueryAppointmentInput input);
        Task<dynamic> AppointmentDetail([FromQuery] AppointmentDetailInput input);
        Task CoachModifiesStatus(CoachModifiesStatusInput input);
        Task<dynamic> GetCoach([FromQuery] GetCoachInput input);
        Task<dynamic> GetTrainingTime([FromQuery] GetTrainingTimeInput input);
        //Task<dynamic> WeChatUploadImage(IFormFile file);
        Task<dynamic> GetPersonalInfo([FromQuery] GetPersonalInfoInput input);
        Task UpdatePersonalInfo(UpdatePersonalInfoInput input);
        Task<dynamic> GetAddress([FromQuery] GetAddressInput input);
        Task<dynamic> GetVerificationInfo([FromQuery] GetVerificationInfoInput input);
        Task<dynamic> GetConcurrentStudents([FromQuery] GetConcurrentStudentsInput input);
        Task<dynamic> WechatQueryForeignStudets([FromQuery] WechatQueryForeignStudetsInput input);
        Task WeChatSignOut(WeChatSignOutInput input);
    }
}
