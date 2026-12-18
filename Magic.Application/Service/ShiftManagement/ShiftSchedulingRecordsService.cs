using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Magic.Application.Entity;
using Magic.Application.Entity.ShiftManagement;
using Magic.Application.Service.ShiftManagement;
using Magic.Application.Service.ShiftManagement.Dto;
using Magic.Core;
using Magic.Core.Entity;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

/// <summary>
/// 排班管理
/// </summary>
[ApiDescriptionSettings("Application", Name = "ShiftScheduling")]
public class ShiftSchedulingRecordsService : IShiftSchedulingRecordsService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<ShiftSchedulingRecords> _shiftSchedulingRecordsRep;
    private readonly SqlSugarRepository<SysUser> _sysUserRep;
    private readonly SqlSugarRepository<CarInfo> _carInfoRep;

    public ShiftSchedulingRecordsService(SqlSugarRepository<ShiftSchedulingRecords> shiftSchedulingRecordsRep,
        SqlSugarRepository<SysUser> sysUserRep,
        SqlSugarRepository<CarInfo> carInfoRep)
    {
        _shiftSchedulingRecordsRep = shiftSchedulingRecordsRep;
        _sysUserRep = sysUserRep;
        _carInfoRep = carInfoRep;
    }

    /// <summary>
    /// 获取排班记录表
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/shiftScheduling/get")]
    public async Task<dynamic> GetShiftSchedulingRecords([FromQuery] ShiftSchedulingRecordsInput input)
    {
        var list = await _shiftSchedulingRecordsRep.Context
            .Queryable<ShiftSchedulingRecords, SysUser, CarInfo>
            ((ss, s, c) => s.Id == ss.Coach_Id && s.IsCoach == true && c.Id == ss.Car_Id)
            .WhereIF(!string.IsNullOrEmpty(input.CarNumber), (ss, s, c) => c.CarNumber.Contains(input.CarNumber))
            .WhereIF(!string.IsNullOrEmpty(input.Name), (ss, s, c) => s.Name.Contains(input.Name))
            .Where((ss, s, c) => ss.IsDeleted == false)
            .Select((ss, s, c) => new
            {
                ss.Id,
                c.CarNumber,
                s.Name,
                s.Phone,
                ss.CreatedTime
            })
            .ToPagedListAsync(input.PageNo, input.PageSize);
        return list.XnPagedResult();
    }

    /// <summary>
    /// 获取教练信息
    /// </summary>
    /// <returns></returns>
    [HttpGet("/shiftScheduling/getCoachInfo")]
    public async Task<dynamic> GetCoachInformation()
    {
        var list = await _sysUserRep.Context.Queryable<SysUser>()
            .Where(s => s.IsCoach == true && s.Status == CommonStatus.ENABLE)
            .Select(s => new
            {
                s.Id,
                s.Name,
                s.Phone
            }).ToArrayAsync();
        return list;
    }

    /// <summary>
    /// 获取车俩信息
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/shiftScheduling/getShiftCarInfo")]
    public async Task<dynamic> GetShiftCarInfo([FromQuery] ShiftCarInfoInput input)
    {
        var shiftCarInfo = await _carInfoRep.Context.Queryable<CarInfo>()
            .Where(u => u.UseType == input.UseType)
            .Select(u => new
            {
                u.Id,
                u.CarNumber,
                u.SeatNumber,
            })
            .ToArrayAsync();
        return shiftCarInfo;
    }

    /// <summary>
    /// 增加排班
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/shiftScheduling/add")]
    public async Task AddShiftSchedulingRecords(AddShiftSchedulingRecordsInput input)
    {
        var shiftSchedulingRecords = input.Adapt<ShiftSchedulingRecords>();
        await _shiftSchedulingRecordsRep.InsertAsync(shiftSchedulingRecords);
    }

    /// <summary>
    /// 删除排班
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/shiftScheduling/delete")]
    public async Task DeleteShiftSchedulingRecords(DeleteShiftSchedulingRecordsInput input)
    {
        var shiftSchedulingRecords = await _shiftSchedulingRecordsRep
            .FirstOrDefaultAsync(u => u.Id == input.Id);
        if (shiftSchedulingRecords != null)
        {
            shiftSchedulingRecords.IsDeleted = true;
            await _shiftSchedulingRecordsRep.AsUpdateable(shiftSchedulingRecords).Where(u => u.Id == input.Id).ExecuteCommandAsync();
        }
    }

    /// <summary>
    /// 根据id查排班信息
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/shiftScheduling/detail")]
    public async Task<dynamic> ShiftSchedulingRecordsDetail([FromQuery] ShiftSchedulingRecordsDetailInput input)
    {
        var list = await _shiftSchedulingRecordsRep.Context
            .Queryable<ShiftSchedulingRecords, SysUser, CarInfo>
            ((s, st, c) => s.Id == input.Id && s.Coach_Id == st.Id && c.Id == s.Car_Id)
            .Select((s, st, c) => new
            {
                s.Id,
                Car_Id = c.Id,
                c.CarNumber,
                c.SeatNumber,
                c.UseType,
                Coach_Id = st.Id,
                st.Name,
                st.Phone
            })
            .ToArrayAsync();
        return list;
    }

    /// <summary>
    /// 修改排班记录
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/shiftScheduling/update")]
    public async Task UpdateShiftSchedulingRecords(UpdateShiftSchedulingRecordsInput input)
    {
        var shiftSchedulingRecords = input.Adapt<ShiftSchedulingRecords>();
        await _shiftSchedulingRecordsRep.AsUpdateable(shiftSchedulingRecords)
            .IgnoreColumns(ignoreAllNullColumns: true)
            .Where(u => u.Id == input.Id)
            .ExecuteCommandAsync();
    }


}

