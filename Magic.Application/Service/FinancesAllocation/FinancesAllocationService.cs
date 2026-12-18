using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Furion.FriendlyException;
using Magic.Application.Entity.FinancesManagement;
using Magic.Application.Service.FinancesAllocation;
using Magic.Application.Service.FinancesAllocation.Dto;
using Magic.Core;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

/// <summary>
/// 款项配置管理
/// </summary>
[ApiDescriptionSettings("Application", Name = "FinancesAllocation")]
public class FinancesAllocationService : IFinancesAllocationService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<FinancesAllocation> _financesAllocationRep;

    public FinancesAllocationService(
        SqlSugarRepository<FinancesAllocation> financesAllocationRep)
    {
        _financesAllocationRep = financesAllocationRep;
    }

    /// <summary>
    /// 添加款项配置
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/financesAllocation/add")]
    public async Task AddFinancesAllocation(AddFinancesAllocationInput input)
    {
        var isExist = await _financesAllocationRep.Where(u=>u.IsDeleted == false).AnyAsync(u=>u.PaymentName == input.PaymentName);
        if (isExist) throw Oops.Bah(ErrorCode.A0002);

        var addFinancesAllocation = input.Adapt<FinancesAllocation>();
        await _financesAllocationRep.InsertAsync(addFinancesAllocation);
    }

    /// <summary>
    /// 删除款项配置
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/financesAllocation/delete")]
    public async Task DeleteFinancesAllocation(DeleteFinancesAllocationInput input)
    {
        var financesAllocation = await _financesAllocationRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        if (financesAllocation != null)
        {
            financesAllocation.IsDeleted = true;
            await _financesAllocationRep.AsUpdateable(financesAllocation).Where(u => u.Id == input.Id).ExecuteCommandAsync();
        }
        else
        {
            throw Oops.Bah("删除失败");
        }
    }

    /// <summary>
    /// 获取款项配置列表
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/financesAllocation/get")]
    public async Task<dynamic> GetFinancesAllocation([FromQuery] GetFinancesAllocationInput input)
    {
        var financesAllocation = await _financesAllocationRep.Context.Queryable<FinancesAllocation>()
            .WhereIF(!string.IsNullOrEmpty(input.PaymentsClassification), u => u.FinancesClassification.Contains(input.PaymentsClassification))
            .WhereIF(!string.IsNullOrEmpty(input.PaymentName), u => u.PaymentName.Contains(input.PaymentName))
            .WhereIF(!string.IsNullOrEmpty(input.FinancesType), u => u.FinancesType.Contains(input.FinancesType))
            .WhereIF(!string.IsNullOrEmpty(input.FundsUse), u => u.FundsUse.Contains(input.FundsUse))
            .Where(u => u.IsDeleted == false)
            .OrderBy(u => u.FinancesClassification)
            .Select<GetFinancesAllocationOutput>()
            .ToPagedListAsync(input.PageNo, input.PageSize);
        return financesAllocation.XnPagedResult();
    }

    /// <summary>
    /// 根据Id查询款项配置
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/financesAllocation/detail")]
    public async Task<dynamic> FinancesAllocationDetail(FinancesAllocationDetailInput input)
    {
        var financesAllocation = await _financesAllocationRep.Where(u => u.Id == input.Id)
            .Select<FinancesAllocationDetailOutput>()
            .FirstAsync();
        return financesAllocation;
    }

    /// <summary>
    /// 更新款项配置
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/financesAllocation/update")]
    public async Task UpdateFinancesAllocation(UpdateFinancesAllocationInput input)
    {
        var financesAllocation = input.Adapt<FinancesAllocation>();
        var num = await _financesAllocationRep.AsUpdateable(financesAllocation)
            .IgnoreColumns(ignoreAllNullColumns: true)
            .Where(u => u.Id == input.Id)
            .ExecuteCommandAsync();
        if (num == 0) throw Oops.Bah("更新失败！");
    }
}