using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Magic.Application.Service.Wechat.Dto;
using Magic.Core;
using Magic.Core.Entity;
using Magic.Core.Service;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Magic.Application.Service.Wechat;
/// <summary>
/// 通知管理
/// </summary>
[ApiDescriptionSettings("MiniProgram", Name = "WechatNotice")]
[AllowAnonymous]
public class WechatNoticeService: IWechatNoticeService, IDynamicApiController, ITransient
{
    public ISysNoticeUserService _sysNoticeUserService;
    public SqlSugarRepository<SysNoticeUser> _sysNoticeUserRep;
    public SqlSugarRepository<SysNotice> _sysNoticeRep;

    public WechatNoticeService(ISysNoticeUserService sysNoticeUserService,
        SqlSugarRepository<SysNoticeUser> sysNoticeUserRep,
        SqlSugarRepository<SysNotice> sysNoticeRep) 
    { 
        _sysNoticeUserService = sysNoticeUserService;
        _sysNoticeUserRep = sysNoticeUserRep;
        _sysNoticeRep = sysNoticeRep;
    }

    /// <summary>
    /// 获取微信通知
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("GetWechatNotice")]
    public async Task<dynamic> GetWechatNotice(GetWechatNoticeInput input)
    {
        var noticeId = await _sysNoticeUserRep.Context.Queryable<SysNoticeUser>()
            .Where(u => u.UserId == input.UserId)
            .OrderByDescending(u => u.CreatedTime)
            .FirstAsync();
        if( noticeId == null ) return null;
        if (noticeId.ReadStatus == NoticeUserStatusEnum.UNREAD)
        {
            var notice = await _sysNoticeRep.FirstOrDefaultAsync(u => u.Id == noticeId.NoticeId);
            return notice.Adapt<GetWechatNoticeOutput>();
        }
        else
        {
            return null;
        }
    }

    /// <summary>
    /// 阅读微信通知
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("ReadNotice")]
    public async Task ReadWechatNotice(ReadWechatNoticeInput input)
    {
        await _sysNoticeUserService.Read(input.noticeId, input.userId, Core.NoticeUserStatusEnum.READ);
    }
}
