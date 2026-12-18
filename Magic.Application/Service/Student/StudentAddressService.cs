using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Magic.Application.Entity.ShiftManagement;
using Magic.Application.Service.Student.Dto;
using Magic.Core;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using Models;
using System.Threading.Tasks;

namespace Magic.Application.Service.Student;
/// <summary>
/// 学员地址管理
/// </summary>
[ApiDescriptionSettings("Application", Name = "StudentAddress", Order = 100)]
public class StudentAddressService : IStudentAddressService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<StudentAddress> _studentAddressRep;
    private readonly SqlSugarRepository<ShiftStreetTown> _shiftStreetTownRep;
    private readonly SqlSugarRepository<ShiftSite> _shiftSiteRep;

    public StudentAddressService(SqlSugarRepository<StudentAddress> studentAddressRep,
        SqlSugarRepository<ShiftStreetTown> shiftStreetTownRep,
        SqlSugarRepository<ShiftSite> shiftSiteRep)
    {
        _studentAddressRep = studentAddressRep;
        _shiftStreetTownRep = shiftStreetTownRep;
        _shiftSiteRep = shiftSiteRep;
    }

    /// <summary>
    /// 添加学生接送地址
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("StudentAddress/add")]
    public async Task AddStudentAddress(AddStudentAddressInput input)
    {
        var studentAddress = await GetStreetTownAndSite(input.Adapt<StudentAddress>());
        await _studentAddressRep.InsertAsync(studentAddress);
    }

    /// <summary>
    /// 修改学生接送地址
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("StudentAddress/update")]
    public async Task UpdateStudentAddress(UpdateStudentAddressInput input)
    {
        var studentAddress = await GetStreetTownAndSite(input.Adapt<StudentAddress>());
        await _studentAddressRep.AsUpdateable(studentAddress)
            .Where(u => u.StudentId == input.StudentId)
            .IgnoreColumns(u => u.Id)
            .IgnoreColumns(ignoreAllNullColumns: true)
            .ExecuteCommandAsync();
    }

    /// <summary>
    /// 获取学生接送地址
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("StudentAddress/get")]
    public async Task<StudentAddress> GetStudentAddress(GetStudentAddressInput input)
    {
        var address = await _studentAddressRep.Context.Queryable<StudentAddress>()
            .Where(u => u.StudentId == input.StudentId)
            .FirstAsync();
        return address;
    }

    /// <summary>
    /// 检验是否存在
    /// </summary>
    /// <param name="StudentId"></param>
    /// <returns></returns>
    [NonAction]
    public async Task<bool> StudentAddressAny(long StudentId)
    {
        var isExist = await _studentAddressRep.AnyAsync(u => u.StudentId == StudentId);
        return isExist;
    }

    /// <summary>
    /// 根据id获取接送地址名称
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [NonAction]
    public async Task<StudentAddress> GetStreetTownAndSite(StudentAddress input)
    {
        var studentAddress = input.Adapt<StudentAddress>();
        if (studentAddress.StreetTownId != null)
        {
            var streetTown = await _shiftStreetTownRep.Context.Queryable<ShiftStreetTown>()
                .Where(u => u.Id == input.StreetTownId)
                .FirstAsync();
            studentAddress.StreetTown = streetTown.Name;
        }
        if (studentAddress.SiteId != null)
        {
            var ShiftSite = await _shiftSiteRep.Context.Queryable<ShiftSite>()
                .Where(u => u.Id == input.SiteId)
                .FirstAsync();
            studentAddress.Site = ShiftSite.Name;
        }
        return studentAddress;
    }
}
