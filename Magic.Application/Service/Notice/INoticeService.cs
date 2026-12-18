using Magic.Application.Service.Wechat.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Service.Notice
{
    public interface INoticeService
    {
        Task<dynamic> WechatNotice();
        Task AddWechatNotice(AddWechatNoticeInput input);
    }
}
