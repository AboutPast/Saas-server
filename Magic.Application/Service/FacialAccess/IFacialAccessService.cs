using Magic.Application.Service.FacialAccess.Dto;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Service.FacialAccess
{
    public interface IFacialAccessService
    {
        Task<FacialAccessResult<FacialAccessAuthOutput>> GetAccessToken([FromQuery] FacialAccessAuthInput input);
        Task<FacialAccessResult<object>> HeartBeat([FromHeader] string token, [FromQuery] string deviceNumber);
        Task<FacialAccessResult<object>> GetUpdatePersonList([FromHeader] string token, [FromQuery] PersonListInput input);
        Task<FacialAccessResult<object>> GetPersonInfo([FromHeader] string token, [FromQuery] PersonInfoInput input);
        Task<FacialAccessResult<object>> UploadSyncError(SyncErrorInput input);
        Task<FacialAccessResult<object>> UploadRecord([FromQuery] UploadRecordInput input);
        Task<FacialAccessResult<object>> CommandFeedback([FromHeader] string token, [FromQuery] string CommandId);
    }
}
