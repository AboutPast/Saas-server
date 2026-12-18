using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Furion.LinqBuilder;
using Magic.Application.Entity.Student;
using Magic.Application.Service.Student;
using Magic.Application.Service.Student.Dto;
using Magic.Core;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
/// <summary>
/// 分教练配置
/// </summary>
[ApiDescriptionSettings("Application", Name = "AllocateSetting", Order = 100)]
public class StudentAllocateSettingService : IStudentAllocateSettingService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<StudentAllocate_Setting> _allocateSettingRep;
    public StudentAllocateSettingService(SqlSugarRepository<StudentAllocate_Setting> allocateSettingRep)
    {
        _allocateSettingRep = allocateSettingRep;
    }
    /// <summary>
    /// 获取配置信息
    /// </summary>
    /// <returns></returns>
    [HttpGet("/AllocateSetting/Getsetting")]
    public async Task<dynamic> GetAllowcateSetting()
    {
        var loginUser = UserManager.GetLoginUser();
        var result = await _allocateSettingRep.FirstOrDefaultAsync(u => u.TenantId == loginUser.TenantId);
        result.NotAllocateOrgIds = !string.IsNullOrEmpty(result.NotAllocateOrgs) ? result.NotAllocateOrgs.Split(',') : null;
        return result;
    }
    /// <summary>
    /// 保存配置
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/AllocateSetting/Savesetting")]
    public async Task SaveAllocateSetting(StudentAllocateSettingInput input)
    {
        var setting=input.Adapt<StudentAllocate_Setting>();
        var loginUser = UserManager.GetLoginUser();
        setting.TenantId = loginUser.TenantId;
        setting.NotAllocateOrgs = !input.NotAllocateOrgIds.IsNullOrEmpty() ?string.Join(",", input.NotAllocateOrgIds) :null;
        var x=await _allocateSettingRep.Context.Storageable(setting).WhereColumns(it => it.TenantId).ToStorageAsync();
        await x.AsInsertable.ExecuteCommandAsync(); //执行插入
        await x.AsUpdateable.IgnoreColumns(it => it.Id).IgnoreColumns(ignoreAllNullColumns: true).ExecuteCommandAsync(); //执行更新　
    }
}