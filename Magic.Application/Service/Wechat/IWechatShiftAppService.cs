using Magic.Application.Service.Wechat.Dto;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Service.Wechat
{
    public interface IWechatShiftAppService
    {
        Task<dynamic> WechatGetShiftRules([FromQuery] WechatGetShiftRulesInput input);
        Task<List<QueryShiftRecordsOutPut>> QueryShiftRecords([FromQuery] QueryShiftRecordsInput input);
        Task WechatAddShiftRecords(WechatAddShiftRecordsInput input);
        Task WechatUpdateShiftStatus(WechatUpdateShiftStatusInput input);
        Task WechatShiftSignin([FromQuery] WechatShiftSigninInput input);
    }
}
