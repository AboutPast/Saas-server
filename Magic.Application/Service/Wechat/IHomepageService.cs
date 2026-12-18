using Magic.Application.Service.Wechat.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Magic.Application.Service.Wechat
{
    public interface IHomepageService
    {
        Task<dynamic> GetProcessed([FromQuery] GetProcessedInput input);
        Task<dynamic> GetStudentInfo([FromQuery] GetStudentInfoInput input);
        Task<dynamic> GetStudentDetail([FromQuery] GetStudentDetailInput input);
        Task<dynamic> GetPickDropStudent([FromQuery] GetPickDropStudentInput input);
        Task WechatCheckStatus([FromQuery] WechatCheckStatusInput input);
        Task<TransferEnum> QueryIsTransfer(QueryIsTransferInput input);
        Task<bool> QueryStudentState(QueryStudentStateInput input);
        Task<bool> QueryIsSysOauthUser(QueryIsSysOauthUserInput input);
    }
}
