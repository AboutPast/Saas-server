using Magic.Application.Service.Wechat.Dto;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Service.Wechat
{
    public interface IWechatPracticeService
    {
        Task AddWechatPractice(AddWechatPracticeInput input);
        Task<dynamic> GetWechatBranchName();
        Task<GetWPreCourseplanOutput> GetWPreCourseplan([FromQuery] GetWPreCourseplanInput input);
        Task<dynamic> GetWCourseTime([FromQuery] GetWCourseTimeInput input);
        Task<dynamic> GetWeChatCourse(GetWeChatCourseInput input);
        Task<RulesOutput> WechatGetPreRules([FromQuery] WechatGetPreRulesInput input);
        Task WechatUpdatePreStatus(WechatUpdatePreStatusInput input);
        Task<dynamic> WechatCancellationdDetails([FromQuery] WechatDetailInput input);
        Task<dynamic> WechatPracticeRecord([FromQuery] WechatPracticeRecordInput input);
        Task<dynamic> WechatPracticeDetail([FromQuery] WechatDetailInput input);
        Task WechatPracticeSignin([FromQuery] WechatDetailInput input);
    }
}
