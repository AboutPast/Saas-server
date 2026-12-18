using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Magic.Application.Entity.ShiftManagement;
using Magic.Application.Service.Wechat;
using Magic.Application.Service.Wechat.Dto;
using Magic.Core;
using Magic.Core.Entity;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models;
using System.Threading.Tasks;

/// <summary>
/// 地址管理
/// </summary>
[ApiDescriptionSettings("MiniProgram", Name = "WechatLocat")]
[AllowAnonymous]
public class WechatLocationService : IWechatLocationService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<SysOauthUser> _sysOauthUserRep;
    private readonly SqlSugarRepository<ShiftStreetTown> _shiftStreetTownRep;
    private readonly SqlSugarRepository<ShiftSite> _shiftSiteRep;
    private readonly SqlSugarRepository<StudentAddress> _studentAddressRep;

    public WechatLocationService(SqlSugarRepository<SysOauthUser> sysOauthUserRep,
        SqlSugarRepository<ShiftStreetTown> shiftStreetTownRep,
        SqlSugarRepository<ShiftSite> shiftSiteRep,
        SqlSugarRepository<StudentAddress> studentAddressRep
        )
    {
        _sysOauthUserRep = sysOauthUserRep;
        _shiftSiteRep = shiftSiteRep;
        _shiftStreetTownRep = shiftStreetTownRep;
        _studentAddressRep = studentAddressRep;
    }

    /// <summary>
    /// 获取街镇
    /// </summary>
    /// <returns></returns>
    [HttpGet("getWechatStreetTown")]
    public async Task<dynamic> GetWechatStreetTown()
    {
        var status = 1;
        var shiftStreetTown = await _shiftStreetTownRep.Context.Queryable<ShiftStreetTown>()
            .Where(u => u.IsDeleted == false)
            .Where(u => u.Status == status)
            .Select(u => new
            {
                u.Id,
                u.Name,
            })
            .ClearFilter()
            .ToListAsync();
        return shiftStreetTown;
    }

    /// <summary>
    /// 获取站点
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("getWechatSite")]
    public async Task<dynamic> GetWechatSite([FromQuery] GetWechatSiteInput input)
    {
        var shiftSite = await _shiftSiteRep.Context.Queryable<ShiftSite>()
            .Where(u => u.StreetTown_Id == input.Id)
            .Select(u => new
            {
                u.Id,
                u.Name,
            })
            .ClearFilter()
            .ToListAsync();
        return shiftSite;
    }

    /// <summary>
    /// 添加和修改接送地址
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("wechatLocation")]
    public async Task WechatLocation(WechatLocationInput input)
    {
/*        var sysOauthUser = input.Adapt<SysOauthUser>();
        if (input.PickupLocation == null) sysOauthUser.PickupLocation = "";
        await _sysOauthUserRep.AsUpdateable(sysOauthUser)
            .UpdateColumns(u => new
            {
                u.PickupLocation,
                u.Site_Id,
                u.StreetTown_Id
            })
            .Where(u => u.UserId == input.UserId)
            .ExecuteCommandAsync();*/
        var studentaddress = new StudentAddress()
        {
            SiteId = input.Site_Id,
            Site = input.Site == null ? "" : input.Site,
            StreetTownId = input.StreetTown_Id,
            StreetTown = input.StreetTown == null ? "" : input.StreetTown,
            PickupLocation = input.PickupLocation is null ? "" : input.PickupLocation,
            StudentId = input.UserId
        };
        var x = await  _studentAddressRep.Context.Storageable(studentaddress)
            .WhereColumns(it => it.StudentId)//指定非主键为条件（这一列数据库要唯一，多个new {it.id,it.name}）
            .ToStorageAsync();//将数据进行分组 

        x.AsInsertable.ExecuteCommand();
        //重点看这一行更新要过滤掉实体主键 
        x.AsUpdateable.IgnoreColumns(z => z.Id).IgnoreColumns(ignoreAllNullColumns: true).ExecuteCommand();
    }

    /// <summary>
    /// 根据用户id获取上车地点
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("queryWechatLocation")]
    public async Task<object> QueryWechatLocation(QueryWechatLocationInput input)
    {
/*        var Location = await _sysOauthUserRep.Context.Queryable<SysOauthUser, ShiftStreetTown, ShiftSite>
            ((so, st, ss) => so.UserId == input.UserId && st.Id == so.StreetTown_Id && ss.Id == so.Site_Id)
            .Where((so, st, ss) => so.IsDeleted == false)
            .Select((so, st, ss) => new
            {
                StreetTown_Id = st.Id,
                StreetTownName = st.Name,
                Site_Id = ss.Id,
                SiteName = ss.Name,
                so.PickupLocation,
            })
            .ClearFilter()
            .ToListAsync();
        return Location;*/
        var location = await _studentAddressRep.Context.Queryable<StudentAddress>()
            .Where(u => u.StudentId == input.UserId)
            .Select(u => new
            {
                StreetTown_Id = u.Id,
                StreetTownName = u.StreetTown,
                Site_Id = u.Id,
                SiteName = u.Site,
                u.PickupLocation,
            })
            .ClearFilter()
            .ToListAsync();
        return location;
    }
}