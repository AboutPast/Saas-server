using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Furion.FriendlyException;
using Magic.Application.Entity.FinancesManagement;
using Magic.Application.Service.ClassConfiguration;
using Magic.Application.Service.ClassConfiguration.Dto;
using Magic.Core;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

/// <summary>
/// 班型配置管理
/// </summary>
[ApiDescriptionSettings("Application", Name = "ClassConfiguration")]
public class ClassConfigurationService : IClassConfigurationService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<ClassConfiguration> _classConfigurationRep;
    private readonly SqlSugarRepository<FinancesTuitions> _financesTuitionsRep;
    private readonly SqlSugarRepository<FinancesAllocation> _financesAllocationRep;

    public ClassConfigurationService(
        SqlSugarRepository<ClassConfiguration> classConfigurationRep,
        SqlSugarRepository<FinancesTuitions> financesTuitionsRep,
        SqlSugarRepository<FinancesAllocation> financesAllocationRep)
    {
        _classConfigurationRep = classConfigurationRep;
        _financesTuitionsRep = financesTuitionsRep;
        _financesAllocationRep = financesAllocationRep;
    }

    /// <summary>
    /// 添加班型配置
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/classConfiguration/add")]
    public async Task AddClassConfiguration(AddClassConfigurationInput input)
    {
        decimal tuitionStandards = 0;
        decimal preferential = 0;
        foreach (var item in input.FinancesTuition)
        {
            if (item.Preferential != null)
            {
                preferential += (decimal)item.Preferential;
            }
        }
        foreach (var financesTuition in input.FinancesTuition)
        {
            var charges = await _financesAllocationRep.Where(u => u.Id == financesTuition.Id).Select(u => u.Charges).FirstAsync();
            tuitionStandards += charges;
        }
        if (tuitionStandards - preferential != input.TuitionStandards) throw Oops.Bah(ErrorCode.D1011);

        var isExist = await _classConfigurationRep.AnyAsync(u => u.Name == input.Name && u.IsDeleted == false);
        if (isExist) throw Oops.Bah(ErrorCode.A0002);

        var classConfiguration = input.Adapt<ClassConfiguration>();
        classConfiguration.Id = Yitter.IdGenerator.YitIdHelper.NextId();
        List<FinancesTuitions> financesTuitionsList = new();
        foreach (var item in input.FinancesTuition)
        {
            var financesTuition = new FinancesTuitions()
            {
                ClassConfigurationId = classConfiguration.Id,
                FinancesAllocationId = item.Id,
                Preferential = item.Preferential
            };
            financesTuitionsList.Add(financesTuition);
        }
        await _financesTuitionsRep.InsertAsync(financesTuitionsList);
        await _classConfigurationRep.InsertAsync(classConfiguration);
    }

    /// <summary>
    /// 删除班型配置
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/classConfiguration/delete")]
    public async Task DeleteClassConfiguration(DeleteClassConfigurationInput input)
    {
        var classConfiguration = await _classConfigurationRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        if (classConfiguration != null)
        {
            classConfiguration.IsDeleted = true;
            await _classConfigurationRep.AsUpdateable(classConfiguration)
                .Where(u => u.Id == input.Id)
                .ExecuteCommandAsync();
        }
        else
        {
            throw Oops.Bah("删除失败");
        }
    }

    /// <summary>
    /// 获取班型配置
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/classConfiguration/get")]
    public async Task<dynamic> GetClassConfiguration([FromQuery] GetClassConfigurationInput input)
    {
        var classConfiguration = await _classConfigurationRep.Context.Queryable<ClassConfiguration>()
            .WhereIF(!string.IsNullOrEmpty(input.Name), c => c.Name.Contains(input.Name))
            .Where(c => c.IsDeleted == false)
            .Select(c => new GetClassConfigurationOutout
            {
            })
            .ToPagedListAsync(input.PageNo, input.PageSize);
        return classConfiguration.XnPagedResult();
    }

    /// <summary>
    /// 根据id查询班型配置
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/classConfiguration/detail")]
    public async Task<dynamic> ClassConfigurationDetail(ClassConfigurationDetailInput input)
    {
        var classConfiguration = await _classConfigurationRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        if (classConfiguration == null) throw Oops.Bah("无班型");
        var financesTuition = await _financesTuitionsRep.Where(u => u.ClassConfigurationId == input.Id).ToListAsync();
        var output = classConfiguration.Adapt<DetailOutput>();
        if (financesTuition == null) return output;
        foreach (var item in financesTuition)
        {
            var financesAllocations = await _financesAllocationRep.Context.Queryable<FinancesAllocation, FinancesTuitions>((fi, ft) => ft.Id == item.Id)
                .Where((fi, ft) => fi.Id == item.FinancesAllocationId)
                .Select((fi, ft) => new FinancesAllocationOutput())
                .FirstAsync();
            if (financesAllocations == null) continue;
            output.FinancesAllocations.Add(financesAllocations);
        }
        return output;
    }

    /// <summary>
    /// 修改班型配置
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/classConfiguration/update")]
    public async Task UpdateClassConfiguration(UpdateClassConfigurationInput input)
    {
        try
        {
            _classConfigurationRep.Ado.BeginTran();
            _financesTuitionsRep.Ado.BeginTran();
            var classConfiguration = input.Adapt<ClassConfiguration>();
            var num = await _classConfigurationRep.AsUpdateable(classConfiguration)
                .IgnoreColumns(ignoreAllNullColumns: true)
                .Where(u => u.Id == input.Id)
                .ExecuteCommandAsync();

            //先删除再添加
            var financesTuitions = await _financesTuitionsRep.ToListAsync(u => u.ClassConfigurationId == input.Id);
            foreach (var financesTuition in financesTuitions)
            {
                await _financesTuitionsRep.DeleteAsync(financesTuition);
            }
            foreach (var item in input.FinancesTuition)
            {
                var financesTuition = new FinancesTuitions()
                {
                    ClassConfigurationId = classConfiguration.Id,
                    FinancesAllocationId = item.Id,
                    Preferential = item.Preferential,
                };
                await _financesTuitionsRep.InsertAsync(financesTuition);
            }
            _financesTuitionsRep.Ado.CommitTran();
            _classConfigurationRep.Ado.CommitTran();
        }
        catch (Exception)
        {
            _financesTuitionsRep.Ado.RollbackTran();
            _classConfigurationRep.Ado.RollbackTran();
            throw Oops.Bah("更新失败！");
        }
    }

    /// <summary>
    /// 获取班型名称
    /// </summary>
    /// <returns></returns>
    [HttpGet("/classConfiguration/getClassName")]
    public async Task<dynamic> GetClassName()
    {
        var className = await _classConfigurationRep.Where(u => u.IsDeleted == false && u.Status == true)
            .Select(u => new { u.Name, u.Id, u.TuitionStandards }).ToListAsync();
        return className;
    }

    /// <summary>
    /// 修改班型状态
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/classConfiguration/updateClassStatus")]
    public async Task UpdateClassStatus(UpdateClassStatusInput input)
    {
        var classConfiguration = await _classConfigurationRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        if (classConfiguration != null)
        {
            classConfiguration.Status = input.Status;
            await _classConfigurationRep.AsUpdateable(classConfiguration).Where(u => u.Id == input.Id).ExecuteCommandAsync();
        }
    }
}
