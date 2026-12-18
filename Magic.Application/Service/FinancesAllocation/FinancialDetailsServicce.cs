using Furion;
using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Furion.FriendlyException;
using Magic.Application.Entity.FinancesManagement;
using Magic.Application.Entity.Student;
using Magic.Application.Enum;
using Magic.Application.Service.FinancesAllocation;
using Magic.Application.Service.FinancesAllocation.Dto;
using Magic.Application.Util;
using Magic.Core;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Yitter.IdGenerator;

/// <summary>
/// 财务详细管理
/// </summary>
[ApiDescriptionSettings("Application", Name = "FinancesAllocation")]
public class FinancialDetailsService : IFinancialDetailsService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<FinancialDetails> _financialDetailsRep;
    private readonly SqlSugarRepository<FinancesIncomeExpenditure> _financesIncomeExpenditureRep;
    private readonly SqlSugarRepository<Student> _studentRep;
    private readonly SqlSugarRepository<ClassConfiguration> _classConfigurationRep;
    private readonly SqlSugarRepository<FinancesAllocation> _financesAllocationRep;

    public FinancialDetailsService(
        SqlSugarRepository<FinancialDetails> financialDetailsRep,
        SqlSugarRepository<FinancesIncomeExpenditure> financesIncomeExpenditureRep,
        SqlSugarRepository<Student> studentRep,
        SqlSugarRepository<ClassConfiguration> classConfigurationRep,
        SqlSugarRepository<FinancesAllocation> financesAllocationRep)
    {
        _financialDetailsRep = financialDetailsRep;
        _financesIncomeExpenditureRep = financesIncomeExpenditureRep;
        _studentRep = studentRep;
        _classConfigurationRep = classConfigurationRep;
        _financesAllocationRep = financesAllocationRep;
    }

    /// <summary>
    /// 添加收支
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/financialDetails/add")]
    public async Task AddFinancialDetails(AddFinancialDetailsInput input)
    {
        foreach (var financialDetail in input.FinancialDetails)
        {
            if (financialDetail.Receivables < financialDetail.PaidBy) throw Oops.Bah("实收款不应大于应收款");
        }

        string financialSymbol = await GetFinancialSymbol();
        if (input.IncomeExpenditureId == 0)
        {
            var financesIncomeExpenditure = input.Adapt<FinancesIncomeExpenditure>();
            financesIncomeExpenditure.Id = YitIdHelper.NextId();
            await AddfinancialDetails(input.FinancialDetails, financialSymbol, financesIncomeExpenditure.Id);
            await _financesIncomeExpenditureRep.InsertAsync(financesIncomeExpenditure);

            //校验是否付清欠费
            await IsAmountOwing(financesIncomeExpenditure.Id);
        }
        else
        {
            await AddfinancialDetails(input.FinancialDetails, financialSymbol, input.IncomeExpenditureId);

            //校验是否付清欠费
            await IsAmountOwing(input.IncomeExpenditureId);
        }
    }

    /// <summary>
    /// 删除收支记录
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/financialDetails/delete")]
    public async Task DeleteFinancialDetails(DeleteFinancialDetailsInput input)
    {
        var financiaDetails = await _financialDetailsRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        if (financiaDetails != null)
        {
            financiaDetails.IsDeleted = true;
            financiaDetails.DeleteReason = input.DeleteReason;
            await _financialDetailsRep.AsUpdateable(financiaDetails).ExecuteCommandAsync();
        }
        //校验是否付清欠费
        await IsAmountOwing(financiaDetails.IncomeExpenditureId);
    }

    /// <summary>
    /// 获取记录
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/financialDetails/get")]
    public async Task<dynamic> GetFinancialDetails([FromQuery] GetFinancialDetailsInput input)
    {
        var financiaDetails = await _financialDetailsRep.Context.Queryable<FinancialDetails>()
            .LeftJoin<FinancesAllocation>((fd, fa) => fa.Id == fd.FinancesAllocationId)
            .Where((fd, fa) => fd.IncomeExpenditureId == input.IncomeExpenditureId)
            .Where((fd, fa) => fd.IsDeleted == false)
            .Select((fd, fa) => new GetFinancialDetailsOutput
            {
                Id = fd.Id,
            }, true)
            .ToListAsync();
        return financiaDetails;
    }

    /// <summary>
    /// 获取汇总信息
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/financialDetails/financialSummary")]
    public async Task<dynamic> FinancialSummary(FinancialSummaryInput input)
    {
        var financialDetail = await _financialDetailsRep.Context.Queryable<FinancialDetails>()
            .InnerJoin<FinancesAllocation>((fd, fa) => fa.Id == fd.FinancesAllocationId)
            .InnerJoin<FinancesIncomeExpenditure>((fd, fa, fi) => fi.Id == fd.IncomeExpenditureId)
            .InnerJoin<Student>((fd, fa, fi, st) => st.Id == fi.StudentId)
            .WhereIF(!string.IsNullOrEmpty(input.QueryStudent), (fd, fa, fi, st) => st.Name.Contains(input.QueryStudent) || st.CardId.Contains(input.QueryStudent))
            .WhereIF(!string.IsNullOrEmpty(input.PayPoint), (fd, fa, fi, st) => fd.PayPoint.Contains(input.PayPoint))
            .WhereIF(input.IncomeExpenditureId != null, (fd, fa, fi, st) => fd.IncomeExpenditureId == input.IncomeExpenditureId)
            .WhereIF(!input.StartDatetime.IsEmpty() && !input.EndDatetime.IsEmpty(), (fd, fa, fi, st) => fd.PaymentTime >= input.StartDatetime && fd.PaymentTime <= input.EndDatetime)
            .WhereIF(!input.reconciliationStatus.IsEmpty(), (fd, fa, fi, st) => fd.ReconciliationStatus == input.reconciliationStatus)
            .Where((fd, fa, fi, st) => fd.IsDeleted == false)
            .Select((fd, fa, fi, st) => new
            {
                PaidBy = SqlFunc.AggregateSumNoNull(fd.PaidBy),
                AmountOwing = SqlFunc.AggregateSumNoNull(fd.AmountOwing),
                Expenditures = SqlFunc.AggregateSumNoNull(fd.Expenditures),
                Refund = SqlFunc.AggregateSumNoNull(fd.Refund),
            })
            .FirstAsync();
        var summary = financialDetail.Adapt<FinancialSummaryOutput>();
        summary.Surplus = financialDetail.PaidBy - financialDetail.Refund - financialDetail.Expenditures;
        return summary;
    }

    /// <summary>
    /// 根据班型导入财务明细
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/financialDetails/getClassFinances")]
    public async Task<dynamic> GetClassFinances(GetClassFinancesInput input)
    {
        var finances = await _classConfigurationRep.Context.Queryable<ClassConfiguration, FinancesTuitions, FinancesAllocation>((cc, ft, fa) => ft.ClassConfigurationId == cc.Id)
            .Where((cc, ft, fa) => cc.Id == input.ClassId && fa.Id == ft.FinancesAllocationId)
            .Select((cc, ft, fa) => new GetClassFinancesOutput
            {
                Charges = fa.Charges,
                FinancesAllocationId = fa.Id,
                FundsUse = fa.FundsUse,
                IsDiscountedAvailability = fa.IsDiscountedAvailability,
                PaymentName = fa.PaymentName,
                Preferential = ft.Preferential,
                Remark = fa.Remark,
            })
            .ToListAsync();
        return finances;
    }

    /// <summary>
    /// 获取欠费款项列表
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/financialDetails/AmountOwingList")]
    public async Task<dynamic> AmountOwingList(AmountOwingListInput input)
    {
        var financiaDetails = await _financialDetailsRep.Context.Queryable<FinancialDetails>()
            .LeftJoin<FinancesAllocation>((fd, fa) => fa.Id == fd.FinancesAllocationId)
            .Where((fd, fa) => fd.IncomeExpenditureId == input.IncomeExpenditureId)
            .Where((fd, fa) => fd.AmountOwing != 0)
            .Where((fd, fa) => fd.IsDeleted == false)
            .Select((fd, fa) => new AmountOwingListOutput
            {
                Id = fd.Id,
                IncomeExpenditureId = fd.IncomeExpenditureId,
                FinancesAllocationId = fa.Id,
                PaymentName = fa.PaymentName,
                AmountOwing = fd.AmountOwing
            })
            .ToListAsync();
        return financiaDetails;
    }

    /// <summary>
    /// 对账
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/financialDetails/reconciliation")]
    public async Task Reconciliation(ReconciliationInput input)
    {
        var financialDetails = await _financialDetailsRep.Where(u => input.FinancialSymbol.Contains(u.FinancialSymbol)).ToListAsync();
        List<FinancialDetails> financialDetailList = new List<FinancialDetails>();
        var loginUser = UserManager.GetLoginUser();

        foreach (var financialDetail in financialDetails)
        {
            financialDetail.ReconciliationStatus = ReconciliationStatusEnum.已对账;
            financialDetail.Reconciler = loginUser.Name;
            financialDetail.ReconciliationTime = DateTime.Now;
            financialDetailList.Add(financialDetail);
        }
        if (financialDetailList.Any()) await _financialDetailsRep.Context.Updateable(financialDetailList).IgnoreColumns(ignoreAllNullColumns: true).ExecuteCommandAsync();
    }

    /// <summary>
    /// 添加补缴
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/financialDetails/supplementary")]
    public async Task SupplementaryPayment(SupplementaryPaymentInput input)
    {
        foreach (var item in input.FinancialDetails)
        {
            var detail = await _financialDetailsRep.FirstOrDefaultAsync(u => u.Id == item.Id) ?? throw Oops.Bah(ErrorCode.A0001);
            if (detail.AmountOwing - item.PaidBy < 0) throw Oops.Bah("实付大于欠费");
        }

        string financialSymbol = await GetFinancialSymbol();
        await AddfinancialDetails(input.FinancialDetails, financialSymbol, input.IncomeExpenditureId);
        foreach (var financialDetail in input.FinancialDetails)
        {
            var detail = await _financialDetailsRep.FirstOrDefaultAsync(u => u.Id == financialDetail.Id);
            if (detail != null)
            {
                detail.AmountOwing -= financialDetail.PaidBy;
                await _financialDetailsRep.AsUpdateable(detail).Where(u => u.Id == detail.Id).ExecuteCommandAsync();
            }
        }

        //校验是否付清欠费
        await IsAmountOwing(input.IncomeExpenditureId);
    }

    /// <summary>
    /// 对账状态数量统计
    /// </summary>
    /// <returns></returns>
    [HttpPost("/financialDetails/countReconciliation")]
    public async Task<dynamic> CountReconciliation(CountReconciliationInput input)
    {
        var reconciliationcount = await _financialDetailsRep.Context.Queryable<FinancialDetails>()
            .InnerJoin<FinancesAllocation>((fd, fa) => fa.Id == fd.FinancesAllocationId)
            .InnerJoin<FinancesIncomeExpenditure>((fd, fa, fi) => fi.Id == fd.IncomeExpenditureId)
            .InnerJoin<Student>((fd, fa, fi, st) => st.Id == fi.StudentId)
            .WhereIF(!string.IsNullOrEmpty(input.QueryStudent), (fd, fa, fi, st) => st.Name.Contains(input.QueryStudent) || st.CardId.Contains(input.QueryStudent))
            .WhereIF(!input.StartDatetime.IsEmpty() && !input.EndDatetime.IsEmpty(), (fd, fa, fi, st) => fd.PaymentTime >= input.StartDatetime && fd.PaymentTime <= input.EndDatetime)
            .WhereIF(!string.IsNullOrEmpty(input.PayPoint), (fd, fa, fi, st) => fd.PayPoint.Contains(input.PayPoint))
            .Where((fd, fa, fi, st) => fd.IsDeleted == false)
            .Distinct()
            .Select((fd, fa, fi, st) => new { fd.ReconciliationStatus, fd.FinancialSymbol })
            .ToListAsync();
        var output = new CountReconciliationOutput()
        {
            Reconciliation = reconciliationcount.Where(u => u.ReconciliationStatus.Equals(ReconciliationStatusEnum.已对账)).Count(),
            UReconciliation = reconciliationcount.Where(u => u.ReconciliationStatus.Equals(ReconciliationStatusEnum.未对账)).Count()
        };
        return output;
    }

    /// <summary>
    /// 生成票号
    /// </summary>
    /// <returns></returns>
    private async Task<string> GetFinancialSymbol()
    {
        var sno = await _financialDetailsRep.Context.Queryable<FinancialDetails>()
            .Where(u => u.FinancialSymbol.Contains(DateTime.Now.ToString("yyyyMMdd")))
            .OrderByDescending(u => u.CreatedTime)
            .Select(u => u.FinancialSymbol)
            .FirstAsync();
        var financialSymbol = GenerationTicketNumber.Next(sno, "jx");
        return financialSymbol;
    }

    /// <summary>
    /// 添加财务详细
    /// </summary>
    /// <param name="financialDetails"></param>
    /// <param name="financialSymbol"></param>
    /// <param name="IncomeExpenditureId"></param>
    /// <returns></returns>
    private async Task AddfinancialDetails<T>(List<T> financialDetails, string financialSymbol, long IncomeExpenditureId)
    {
        foreach (var financialDetail in financialDetails)
        {
            var detail = financialDetail.Adapt<FinancialDetails>();
            detail.AmountOwing = detail.Receivables - detail.PaidBy; //计算欠费
            detail.IncomeExpenditureId = IncomeExpenditureId;
            detail.FinancialSymbol = financialSymbol;
            detail.Id = YitIdHelper.NextId();
            await _financialDetailsRep.InsertAsync(detail);
        }
        await IsAmountOwing(IncomeExpenditureId);
    }

    /// <summary>
    /// 校验是否欠费
    /// </summary>
    /// <param name="IncomeExpenditureId"></param>
    /// <returns></returns>
    [NonAction]
    public async Task IsAmountOwing(long IncomeExpenditureId)
    {
        var summary = await FinancialSummary(new FinancialSummaryInput() { IncomeExpenditureId = IncomeExpenditureId });
        var financesIncomeExpenditure = await _financesIncomeExpenditureRep.FirstOrDefaultAsync(u => u.Id == IncomeExpenditureId);
        if (financesIncomeExpenditure != null)
        {
            var count = await _financialDetailsRep.Where(u => u.IncomeExpenditureId == IncomeExpenditureId).Where(u=>u.IsDeleted == false).CountAsync();
            if (count == 0) 
            { 
                financesIncomeExpenditure.PaymentStatus = PaymentStatusEnum.未缴费; 
            }
            else
            {
                financesIncomeExpenditure.PaymentStatus = summary.AmountOwing == 0 ? PaymentStatusEnum.缴清 : PaymentStatusEnum.欠费;
            }
            await _financesIncomeExpenditureRep.AsUpdateable(financesIncomeExpenditure).Where(u => u.Id == IncomeExpenditureId).ExecuteCommandAsync();
        }

    }
}
