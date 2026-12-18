using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Magic.Application.Entity.DrivingEncyclopedia;
using Magic.Application.Service.DrivingEncyclopedia.Dto;
using Magic.Application.Service.Wechat;
using Magic.Application.Service.Wechat.Dto;
using Magic.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

/// <summary>
/// 百科管理
/// </summary>
[ApiDescriptionSettings("MiniProgram", Name = "WechatEncyclopedia")]
[AllowAnonymous]
public class WechatEncyclopediaService : IWechatEncyclopediaService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<DrivingEncyclopedia> _drivingEncyclopediaRep;


    public WechatEncyclopediaService(SqlSugarRepository<DrivingEncyclopedia> rivingEncyclopediaRep)
    {
        _drivingEncyclopediaRep = rivingEncyclopediaRep;
    }

    /// <summary>
    /// 获取百科
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("getWechatEncyclopedia")]
    public async Task<dynamic> GetWechatEncyclopedia([FromQuery] GetWechatEncyclopediaInput input)
    {
        var status = 1;
        var encyclopedias = await _drivingEncyclopediaRep.Context.Queryable<DrivingEncyclopedia>()
            .WhereIF(!string.IsNullOrEmpty(input.Name), u => u.Name.Contains(input.Name))
            .WhereIF(input.Id != null, u => u.Id == input.Id)
            .WhereIF(input.Pid != null, u => u.Pid == input.Pid)
            .Where(u => u.Status == status)
            .Where(u => u.Type != 2)
            .Select<GetEncyclopediaOutput>()
            .ClearFilter()
            .ToListAsync();
        return encyclopedias;
    }
}