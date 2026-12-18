using Magic.Application.Service.Wechat.Dto;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Service.Wechat
{
    public interface IWechatBusAppService
    {
        Task<dynamic> WechatGetBus([FromQuery] WechatGetBusInput input);
        Task<dynamic> WechatQueryBusStops([FromQuery] WechatQueryBusStopsInput input);
        Task WechatAddBusAppointment(WechatAddBusAppointmentInput input);
        Task<dynamic> WechatQueryBusRules([FromQuery] WechatQueryBusRulesInput input);
        Task WechatUpdateBusStatus(WechatUpdateBusStatusInput input);
        Task WechatBusSignin([FromQuery] WechatBusSigninInput input);
    }
}
