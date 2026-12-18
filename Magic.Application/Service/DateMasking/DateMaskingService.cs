using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Magic.Application.Entity.DateMasking;
using Magic.Application.Entity.Prebook;
using Magic.Application.Service.DateMasking;
using Magic.Application.Service.DateMasking.Dto;
using Magic.Core;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

/// <summary>
/// 日期屏蔽管理
/// </summary>
[ApiDescriptionSettings("Application", Name = "DateMasking")]
public class DateMaskingService : IDateMaskingService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<DateMasking> _dateMaskingRep;

    public DateMaskingService(SqlSugarRepository<DateMasking> dateMaskingRep)
    {
        _dateMaskingRep = dateMaskingRep;
    }

    /// <summary>
    /// 添加日期屏蔽记录
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/dateMasking/add")]
    public async Task AddDateMasking(AddDateMaskingInput input)
    {
        var dateMasking = input.Adapt<DateMasking>();
        await _dateMaskingRep.InsertAsync(dateMasking);
    }

    /// <summary>
    /// 删除日期屏蔽
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/dateMasking/delete")]
    public async Task DeleteDateMasking(DeleteDateMaskingInput input)
    {
        var dateMasking = await _dateMaskingRep.FirstOrDefaultAsync(u=>u.Id == input.Id);
        await _dateMaskingRep?.DeleteAsync(dateMasking);
    }

    /// <summary>
    /// 获取日期屏蔽记录
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/dateMasking/get")]
    public async Task<dynamic> GetDateMasking([FromQuery]GetDateMaskingInput input)
    {
        var dateMasking = await _dateMaskingRep.Context.Queryable<DateMasking>()
            .Select(u=>new
            {
                u.Id,
                u.Name,
                StartDate = u.StartDate.ToString("yyyy-MM-dd HH:mm"),
                EndDate = u.EndDate.ToString("yyyy-MM-dd HH:mm"),
                u.Status,
            })
            .ToListAsync();
        return dateMasking;
    }

    /// <summary>
    /// 根据日期屏蔽id查询
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/dateMasking/detail")]
    public async Task<dynamic> DateMaskingDetail([FromQuery] DateMaskingDetailInput input)
    {
        var dateMasking = await _dateMaskingRep.Context.Queryable<DateMasking>()
            .Where(u=>u.Id==input.Id)
            .Select(u => new
            {
                u.Id,
                u.Name,
                StartDate = u.StartDate.ToString("yyyy-MM-dd HH:mm"),
                EndDate = u.EndDate.ToString("yyyy-MM-dd HH:mm"),
                u.Status,
            })
            .ToListAsync();
        return dateMasking;
    }

    /// <summary>
    /// 修改日期屏蔽
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/dateMasking/update")]
    public async Task UpdateDateMasking(UpdateDateMaskingInput input)
    {
        var dateMasking = input.Adapt<DateMasking>();
        await _dateMaskingRep.AsUpdateable(dateMasking)
            .UpdateColumns(u => new
            {
                u.Name,
                u.StartDate,
                u.EndDate,
                u.Status
            })
            .Where(u => u.Id == input.Id).ExecuteCommandAsync();
    }
}

