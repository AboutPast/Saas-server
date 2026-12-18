using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Magic.Application.Service.Notice;
using Magic.Application.Service.Wechat.Dto;
using Magic.Core;
using Magic.Core.Entity;
using Magic.Core.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Magic.Application.Service.Wechat;

/// <summary>
/// 微信通知公告服务
/// </summary>
[ApiDescriptionSettings("Application", Name = "Notice", Order = 100)]
public class NoticeService : INoticeService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<SysOauthUser> _sysOauthUseRep;
    private readonly ISysNoticeService _sysNoticeService;

    public NoticeService(SqlSugarRepository<SysOauthUser> sysOauthUseRep,
        ISysNoticeService sysNoticeService)
    {
        _sysOauthUseRep = sysOauthUseRep;
        _sysNoticeService = sysNoticeService;
    }

    /// <summary>
    /// 微信用户
    /// </summary>
    /// <returns></returns>
    [HttpGet("sysNotice/WechatUser")]
    public async Task<dynamic> WechatNotice()
    {
        var studnetList = await _sysOauthUseRep.Context.Queryable<SysOauthUser>()
            .InnerJoin<Entity.Student.Student>((o, s)=> s.Id == o.UserId)
            .Where((o, s) => o.IsDeleted == false)
            .Select((o, s)=> new NoticeOutput 
            {
                Id = s.Id,
                Name = s.Name
            })
            .Distinct()
            .ClearFilter()
            .ToListAsync();
        var coachList = await _sysOauthUseRep.Context.Queryable<SysOauthUser>()
            .InnerJoin<SysUser>((o, u) => u.Id == o.UserId)
            .Where((o, u) => o.IsDeleted == false)
            .Select((o, u) => new NoticeOutput 
            { 
                Id = u.Id,
                Name = u.Name,
            })
            .Distinct()
            .ClearFilter()
            .ToListAsync();
        List<NoticeOutput> output = new List<NoticeOutput>();
        output.AddRange(coachList);
        output.AddRange(studnetList);
        return output;
    }

    /// <summary>
    /// 添加微信通告
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("sysNotice/AddWechatNotice")]
    public async Task AddWechatNotice(AddWechatNoticeInput input)
    {
        await _sysNoticeService.AddNotice(input);
    }
}
