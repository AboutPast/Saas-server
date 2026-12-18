using Magic.Core.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Service.Wechat.Dto
{
    public class GetWechatNoticeInput
    {
        public long UserId { get; set; }
    }

    public class GetWechatNoticeOutput : NoticeBase
    {
        public long Id { get; set; }
    }

    public class ReadWechatNoticeInput
    {
        public long noticeId { get; set; }
        public long userId { get; set; }
    }
}
