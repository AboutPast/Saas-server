using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Magic.Core.Service;

public interface ISysNoticeService
{
    Task AddNotice(AddNoticeInput input);
    Task FeedbackNotification(FeedbackNotificationInput input);
    Task ChangeStatus(ChangeStatusNoticeInput input);
    Task DeleteNotice(DeleteNoticeInput input);
    Task<NoticeDetailOutput> GetNotice([FromQuery] QueryNoticeInput input);
    Task<object> QueryNoticePageList([FromQuery] NoticeInput input);
    Task<dynamic> ReceivedNoticePageList([FromQuery] NoticeInput input);
    Task UpdateNotice(UpdateNoticeInput input);
    Task ReadNotice(ReadNoticeInput input);
}
