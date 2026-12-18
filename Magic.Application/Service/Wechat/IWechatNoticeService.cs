using Magic.Application.Service.Wechat.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Service.Wechat
{
    public interface IWechatNoticeService
    {
        Task<dynamic> GetWechatNotice(GetWechatNoticeInput input);
        Task ReadWechatNotice(ReadWechatNoticeInput input);
    }
}
