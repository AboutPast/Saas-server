using System;
using System.Threading.Tasks;
using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Furion.FriendlyException;
using Magic.Application.Entity.ShiftManagement;
using Magic.Application.Service.ShiftManagement;
using Magic.Application.Service.ShiftManagement.Dto;
using Magic.Core;
using Mapster;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// 站点管理
/// </summary>
[ApiDescriptionSettings("Application", Name = "ShiftBoardingLocation")]
public class ShiftBoardingLocationService
    : IShiftBoardingLocationService,
        IDynamicApiController,
        ITransient
{
    private readonly SqlSugarRepository<ShiftStreetTown> _shiftStreetTownRep;
    private readonly SqlSugarRepository<ShiftSite> _shiftSiteRep;
    private readonly SqlSugarRepository<ShiftManagementStreetTown> _shiftManagementStreetTownRep;

    public ShiftBoardingLocationService(
        SqlSugarRepository<ShiftStreetTown> shiftStreetTownRep,
        SqlSugarRepository<ShiftSite> shiftSiteRep,
        SqlSugarRepository<ShiftManagementStreetTown> shiftManagementStreetTownRep
    )
    {
        _shiftStreetTownRep = shiftStreetTownRep;
        _shiftSiteRep = shiftSiteRep;
        _shiftManagementStreetTownRep = shiftManagementStreetTownRep;
    }

    /// <summary>
    /// 增加上车街镇
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/shiftStreetTowm/add")]
    public async Task AddShiftStreetTowm(AddShiftStreetTowmInput input)
    {
        var isExist = await _shiftStreetTownRep.AnyAsync(u =>
            u.Name == input.Name && u.IsDeleted == false
        );
        if (isExist)
            throw Oops.Bah(ErrorCode.A0002);
        var addShiftStreetTowm = input.Adapt<ShiftStreetTown>();
        await _shiftStreetTownRep.InsertAsync(addShiftStreetTowm);
    }

    /// <summary>
    /// 删除上车街镇
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/shiftStreetTowm/delete")]
    public async Task DeleteShiftStreetTowm(DeleteShiftStreetTowmInput input)
    {
        var isRevise = await _shiftManagementStreetTownRep.AnyAsync(u =>
            u.StreetTown_Id == input.Id && u.IsDeleted == false
        );
        if (isRevise)
            throw Oops.Bah("此地区已安排车俩，禁止删除！");
        var shiftStreetTown = await _shiftStreetTownRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        if (shiftStreetTown != null)
        {
            shiftStreetTown.IsDeleted = true;
            await _shiftStreetTownRep
                .AsUpdateable(shiftStreetTown)
                .Where(u => u.Id == input.Id)
                .ExecuteCommandAsync();
        }
        else
        {
            throw Oops.Bah("删除失败");
        }
    }

    /// <summary>
    /// 获取上车街镇
    /// </summary>
    /// <returns></returns>
    [HttpGet("/shiftStreetTowm/get")]
    public async Task<dynamic> GetShiftStreetTowm([FromQuery] GetDate input)
    {
        var shiftStreetTown = await _shiftStreetTownRep
            .Context.Queryable<ShiftStreetTown>()
            .Where(u => u.IsDeleted == false)
            .Select(u => new
            {
                u.Id,
                u.Name,
                u.Status,
            })
            .ToPagedListAsync(input.PageNo, input.PageSize);
        return shiftStreetTown.XnPagedResult();
    }

    /// <summary>
    /// 获取全部上车街镇
    /// </summary>
    /// <returns></returns>
    [HttpGet("/shiftStreetTowm/getAll")]
    public async Task<dynamic> GetAllShiftStreetTowm()
    {
        var shiftStreetTown = await _shiftStreetTownRep
            .Context.Queryable<ShiftStreetTown>()
            .Where(u => u.IsDeleted == false)
            .Select(u => new
            {
                u.Id,
                u.Name,
                u.Status,
            })
            .ToListAsync();
        return shiftStreetTown;
    }

    /// <summary>
    /// 根据id查询
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/shiftStreetTowm/detail")]
    public async Task<dynamic> ShiftStreetTowmDetail([FromQuery] ShiftStreetTowmDetailInput input)
    {
        var shiftStreetTowm = await _shiftStreetTownRep
            .Where(u => u.Id == input.Id)
            .Select(u => new
            {
                u.Id,
                u.Name,
                u.Status,
            })
            .ToListAsync();
        return shiftStreetTowm;
    }

    /// <summary>
    /// 更新上车街镇
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/shiftStreetTowm/update")]
    public async Task UpdateShiftStreetTowm(UpdateShiftStreetTowmInput input)
    {
        var isExist = await _shiftStreetTownRep.AnyAsync(u =>
            u.Name == input.Name && u.Status == input.Status
        );
        if (isExist)
            throw Oops.Bah(ErrorCode.A0002);
        var isRevise = await _shiftManagementStreetTownRep.AnyAsync(u =>
            u.StreetTown_Id == input.Id && u.IsDeleted == false
        );
        if (isRevise)
            throw Oops.Bah("此地区已安排车俩，禁止修改");
        var shiftStreetTown = input.Adapt<ShiftStreetTown>();
        await _shiftStreetTownRep
            .AsUpdateable(shiftStreetTown)
            .IgnoreColumns(ignoreAllNullColumns: true)
            .Where(u => u.Id == input.Id)
            .ExecuteCommandAsync();
    }

    /// <summary>
    /// 增加上车站点
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/shiftSite/add")]
    public async Task AddShiftSite(AddShiftSiteInput input)
    {
        var isExist = await _shiftSiteRep.AnyAsync(u =>
            u.Name == input.Name && u.StreetTown_Id == input.StreetTown_Id
        );
        if (isExist)
            throw Oops.Bah(ErrorCode.A0002);
        var addShiftSite = input.Adapt<ShiftSite>();
        await _shiftSiteRep.InsertAsync(addShiftSite);
    }

    /// <summary>
    /// 删除上车站点
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/shiftSite/delete")]
    public async Task DeleteShiftSite(DeleteShiftSiteInput input)
    {
        var shiftSite = await _shiftSiteRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        await _shiftSiteRep.DeleteAsync(shiftSite);
    }

    /// <summary>
    /// 根据街镇id获取上车站点
    /// </summary>
    /// <returns></returns>
    [HttpGet("/shiftSite/get")]
    public async Task<dynamic> GetShiftSite([FromQuery] GetShiftSiteDate input)
    {
        var shiftSite = await _shiftSiteRep
            .Context.Queryable<ShiftSite>()
            .Where(u => u.StreetTown_Id == input.Id)
            .Select(u => new { u.Id, u.Name })
            .ToPagedListAsync(input.PageNo, input.PageSize);
        ;
        return shiftSite.XnPagedResult();
    }

    /// <summary>
    /// 根据街镇id获取全部上车站点
    /// </summary>
    /// <returns></returns>
    [HttpGet("/shiftSite/getAll")]
    public async Task<dynamic> GetAllShiftSite([FromQuery] GetAllDate input)
    {
        var shiftSite = await _shiftSiteRep
            .Context.Queryable<ShiftSite>()
            .Where(u => u.StreetTown_Id == input.Id)
            .Select(u => new { u.Id, u.Name })
            .ToListAsync();
        return shiftSite;
    }

    /// <summary>
    /// 编辑上车站点
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/shiftSite/update")]
    public async Task UpdateShiftSite(UpdateShiftSiteInput input)
    {
        var isExist = await _shiftSiteRep.AnyAsync(u =>u.Name == input.Name && u.StreetTown_Id == input.StreetTown_Id);
        if (isExist) throw Oops.Bah(ErrorCode.A0002);
        var newShiftSite = input.Adapt<ShiftSite>();
        await _shiftSiteRep
            .AsUpdateable(newShiftSite)
            .IgnoreColumns(ignoreAllNullColumns: true)
            .Where(u => u.Id == input.Id)
            .ExecuteCommandAsync();
    }
}
