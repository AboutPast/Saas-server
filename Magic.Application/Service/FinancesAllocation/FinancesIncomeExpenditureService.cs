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
using Magic.Core.Entity;
using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MiniExcelLibs;
using SqlSugar;
using StackExchange.Profiling.Internal;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Yitter.IdGenerator;

/// <summary>
/// 财务管理
/// </summary>
[ApiDescriptionSettings("Application", Name = "FinancesAllocation")]
public class FinancesIncomeExpenditureService : IFinancesIncomeExpenditureService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<FinancesIncomeExpenditure> _financesIncomeExpenditureRep;
    private readonly SqlSugarRepository<Student> _studentRep;
    private readonly SqlSugarRepository<FinancialDetails> _financialDetailsRep;
    private readonly SqlSugarRepository<FinancesAllocation> _financesAllocationRep;
    private readonly FinancialDetailsService _financialDetailsService;

    public FinancesIncomeExpenditureService(
        SqlSugarRepository<FinancesIncomeExpenditure> financesIncomeExpenditureRep,
        SqlSugarRepository<Student> studentRep,
        SqlSugarRepository<FinancialDetails> financialDetailsRep,
        SqlSugarRepository<FinancesAllocation> financesAllocationRep,
        FinancialDetailsService financialDetailsService)
    {
        _financesIncomeExpenditureRep = financesIncomeExpenditureRep;
        _studentRep = studentRep;
        _financialDetailsRep = financialDetailsRep;
        _financesAllocationRep = financesAllocationRep;
        _financialDetailsService = financialDetailsService;
    }


    /// <summary>
    /// 获取财务列表
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/financesIncomeExpenditure/get")]
    public async Task<dynamic> getFinancesIncomeExpenditure([FromQuery] getFinancesIncomeExpenditureInput input)
    {
        var financesIncomeExpenditure = await _studentRep.Context.Queryable<Student> ()
            .LeftJoin<FinancesIncomeExpenditure>((st, fi) => fi.StudentId == st.Id)
            .LeftJoin<ClassConfiguration>((st, fi, cc) => cc.Id == st.ClassId)
            .LeftJoin<SysOrg>((st, fi, cc, so) => so.Id == st.OrgId)
            .WhereIF(!string.IsNullOrEmpty(input.QueryStudent), (st, fi, cc, so) => st.Name.Contains(input.QueryStudent) || st.CardId.Contains(input.QueryStudent) || st.Phone.Contains(input.QueryStudent))
            .WhereIF(!string.IsNullOrEmpty(input.OrgName), (st, fi, cc, so) => so.Name.Contains(input.OrgName))
            .WhereIF(input.PaymentStatus != null && input.PaymentStatus != 0, (st, fi, cc, so) => fi.PaymentStatus == input.PaymentStatus)
            .WhereIF(input.PaymentStatus != null && input.PaymentStatus == 0, (st, fi, cc, so) => SqlFunc.Subqueryable<Student>().Where(s => s.Id == fi.StudentId).NotAny())
            .WhereIF(!string.IsNullOrEmpty(input.ClassName), (st, fi, cc, so) => cc.Name.Contains(input.ClassName))
            .WhereIF(input.StartDatetime != DateTime.MinValue && input.EndDatetime != DateTime.MaxValue, (st, fi, cc, so) => st.SignDate >= input.StartDatetime && st.SignDate <= input.EndDatetime)
            .OrderByDescending((st, fi, cc, so) => st.CreatedTime)
            .Select((st, fi, cc, so) => new GetFinancesIncomeExpenditureOutput
            {
                Id = fi.Id,
                StudentId = st.Id,
                Name = st.Name,
                CardId = st.CardId,
                SignDate = (DateTime)st.SignDate,
                PaymentStatus = fi.PaymentStatus,
                ClassName = cc.Name,
                Preferential = (decimal)SqlFunc.Subqueryable<FinancialDetails>().Where(u => u.IncomeExpenditureId == fi.Id).Where(u => u.IsDeleted == false).Sum(u => u.Preferential),
                Receivables = (decimal)SqlFunc.Subqueryable<FinancialDetails>().Where(u => u.IncomeExpenditureId == fi.Id).Where(u => u.IsDeleted == false).Sum(u => u.Receivables),
                PaidBy = (decimal)SqlFunc.Subqueryable<FinancialDetails>().Where(u => u.IncomeExpenditureId == fi.Id).Where(u => u.IsDeleted == false).Sum(u => u.PaidBy),
                AmountOwing = (decimal)SqlFunc.Subqueryable<FinancialDetails>().Where(u => u.IncomeExpenditureId == fi.Id).Where(u => u.IsDeleted == false).Sum(u => u.AmountOwing),
                Expenditures = (decimal)SqlFunc.Subqueryable<FinancialDetails>().Where(u => u.IncomeExpenditureId == fi.Id).Where(u => u.IsDeleted == false).Sum(u => u.Expenditures),
                Refund = (decimal)SqlFunc.Subqueryable<FinancialDetails>().Where(u => u.IncomeExpenditureId == fi.Id).Where(u => u.IsDeleted == false).Sum(u => u.Refund),
                Phone = st.Phone,
                OrgName = so.Name,
            })
            .ToPagedListAsync(input.PageNo, input.PageSize);
        foreach (var item in financesIncomeExpenditure.Items)
        {
            item.TuitionStandards = item.Preferential + item.Receivables;
            item.Surplus = item.PaidBy - item.Expenditures - item.Refund;
        }
        return financesIncomeExpenditure.XnPagedResult();
    }

    /// <summary>
    /// 导出财务列表
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/financesIncomeExpenditure/export")]
    public async Task<IActionResult> ExportIncomeExpenditure([FromQuery] getFinancesIncomeExpenditureInput input)
    {
        var financesIncomeExpenditure = await _studentRep.Context.Queryable<Student>()
            .LeftJoin<FinancesIncomeExpenditure>((st, fi) => fi.StudentId == st.Id)
            .LeftJoin<ClassConfiguration>((st, fi, cc) => cc.Id == st.ClassId)
            .LeftJoin<SysOrg>((st, fi, cc, so) => so.Id == st.OrgId)
            .WhereIF(!string.IsNullOrEmpty(input.QueryStudent), (st, fi, cc, so) => st.Name.Contains(input.QueryStudent) || st.CardId.Contains(input.QueryStudent) || st.Phone.Contains(input.QueryStudent))
            .WhereIF(!string.IsNullOrEmpty(input.OrgName), (st, fi, cc, so) => so.Name.Contains(input.OrgName))
            .WhereIF(input.PaymentStatus != null && input.PaymentStatus != 0, (st, fi, cc, so) => fi.PaymentStatus == input.PaymentStatus)
            .WhereIF(input.PaymentStatus != null && input.PaymentStatus == 0, (st, fi, cc, so) => SqlFunc.Subqueryable<Student>().Where(s => s.Id == fi.StudentId).NotAny())
            .WhereIF(!string.IsNullOrEmpty(input.ClassName), (st, fi, cc, so) => cc.Name.Contains(input.ClassName))
            .WhereIF(input.StartDatetime != DateTime.MinValue && input.EndDatetime != DateTime.MaxValue, (st, fi, cc, so) => st.SignDate >= input.StartDatetime && st.SignDate <= input.EndDatetime)
            .Select((st, fi, cc, so) => new GetFinancesIncomeExpenditureOutput
            {
                Id = fi.Id,
                StudentId = st.Id,
                Name = st.Name,
                CardId = st.CardId,
                SignDate = (DateTime)st.SignDate,
                PaymentStatus = fi.PaymentStatus,
                ClassName = cc.Name,
                Preferential = (decimal)SqlFunc.Subqueryable<FinancialDetails>().Where(u => u.IncomeExpenditureId == fi.Id).Where(u => u.IsDeleted == false).Sum(u => u.Preferential),
                Receivables = (decimal)SqlFunc.Subqueryable<FinancialDetails>().Where(u => u.IncomeExpenditureId == fi.Id).Where(u => u.IsDeleted == false).Sum(u => u.Receivables),
                PaidBy = (decimal)SqlFunc.Subqueryable<FinancialDetails>().Where(u => u.IncomeExpenditureId == fi.Id).Where(u => u.IsDeleted == false).Sum(u => u.PaidBy),
                AmountOwing = (decimal)SqlFunc.Subqueryable<FinancialDetails>().Where(u => u.IncomeExpenditureId == fi.Id).Where(u => u.IsDeleted == false).Sum(u => u.AmountOwing),
                Expenditures = (decimal)SqlFunc.Subqueryable<FinancialDetails>().Where(u => u.IncomeExpenditureId == fi.Id).Where(u => u.IsDeleted == false).Sum(u => u.Expenditures),
                Refund = (decimal)SqlFunc.Subqueryable<FinancialDetails>().Where(u => u.IncomeExpenditureId == fi.Id).Where(u => u.IsDeleted == false).Sum(u => u.Refund),
                Phone = st.Phone,
                OrgName = so.Name,
            })
            .ToListAsync();
        foreach (var item in financesIncomeExpenditure)
        {
            item.TuitionStandards = item.Preferential + item.Receivables;
            item.Surplus = item.PaidBy - item.Expenditures - item.Refund;
        }
        if (!financesIncomeExpenditure.Any())
            throw Oops.Bah("没有数据");
        var memoryStream = new MemoryStream();
        memoryStream.SaveAs(financesIncomeExpenditure);
        memoryStream.Seek(0, SeekOrigin.Begin);
        return await Task.FromResult(new FileStreamResult(memoryStream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
        {
            FileDownloadName = "财务列表.xlsx"
        });
    }

    /// <summary>
    /// 导入模板下载
    /// </summary>
    /// <returns></returns>
    [HttpGet("/financesIncomeExpenditure/downloadtemplate")]
    public IActionResult DownLoadTemplate()
    {
        var filePath = Path.Combine(App.WebHostEnvironment.WebRootPath, CommonConst.IMPORTFILE_DIR, "收支导入模板.xlsx");
        var fileName = HttpUtility.UrlEncode("收支导入模板.xlsx", Encoding.GetEncoding("UTF-8"));
        var result = new FileStreamResult(new FileStream(filePath, FileMode.Open), "application/octet-stream") { FileDownloadName = fileName };
        return result;
    }

    /// <summary>
    /// 导入财务
    /// </summary>
    /// <param name="file"></param>
    /// <returns></returns>
    [HttpPost("/financesIncomeExpenditure/import")]
    public async Task ImportIncomeExpenditure(IFormFile file)
    {
        var path = Path.Combine(Path.GetTempPath(), $"{YitIdHelper.NextId()}.xlsx");
        using (var stream = File.Create(path))
        {
            await file.CopyToAsync(stream);
        }
        var rows = MiniExcel.Query<ImportIncomeExpenditure>(path).ToList(); // 解析
        var financialDetails = new List<FinancialDetails>();
        string errMsg = string.Empty;
        // 导入数据特殊处理
        for (int i = 0; i < rows.Count; i++)
        {
            if (string.IsNullOrEmpty(rows[i].CardId)) throw Oops.Bah($"第{i + 2}行记录错误，身份证不能为空");
            if (string.IsNullOrEmpty(rows[i].FinancialSymbol)) throw Oops.Bah($"第{i + 2}行记录错误，财务票据不能为空");
            var studentId = await _studentRep.Where(u => u.CardId == rows[i].CardId).Select(u => u.Id).FirstAsync();
            if (studentId.IsNullOrZero()) throw Oops.Bah($"第{i + 2}行记录错误，学员档案中无学员{rows[i].Name}");
            var incomeExpenditureId = await _financesIncomeExpenditureRep.Where(u => u.StudentId == studentId).Select(u => u.Id).FirstAsync();
            if (incomeExpenditureId.IsNullOrZero())
            {
                FinancesIncomeExpenditure financesIncomeExpenditure = new FinancesIncomeExpenditure()
                {
                    Id = YitIdHelper.NextId(),
                    StudentId = studentId,
                    PaymentStatus = PaymentStatusEnum.未缴费
                };
                await _financesIncomeExpenditureRep.InsertAsync(financesIncomeExpenditure);
                rows[i].IncomeExpenditureId = financesIncomeExpenditure.Id;
            }
            else
            {
                rows[i].IncomeExpenditureId = incomeExpenditureId;
            }
            rows[i].StudentId = studentId;
            var allocation = await _financesAllocationRep.Where(u => u.IsDeleted == false)
                .Where(u => u.PaymentName == rows[i].PaymentName)
                .FirstAsync() ?? throw Oops.Bah($"第{i + 2}行记录错误，款项配置中无【{rows[i].PaymentName}】");
            rows[i].FinancesAllocationId = allocation.Id;

            var financialDetail = rows[i].Adapt<FinancialDetails>();
            financialDetails.Add(financialDetail);
        }
        var x = _financialDetailsRep.Context.Storageable(financialDetails)
            .WhereColumns(it => new { it.FinancesAllocationId, it.FinancialSymbol, it.IncomeExpenditureId })//指定非主键为条件（这一列数据库要唯一，多个new {it.id,it.name}）
            .ToStorage();//将数据进行分组 

        x.AsInsertable.ExecuteCommand();
        //重点看这一行更新要过滤掉实体主键 
        x.AsUpdateable.IgnoreColumns(z => z.Id).IgnoreColumns(ignoreAllNullColumns: true).ExecuteCommand();

        var incomeExpenditureIdList = rows.DistinctBy(u => u.IncomeExpenditureId).ToList();
        foreach (var item in incomeExpenditureIdList)
        {
            await _financialDetailsService.IsAmountOwing(item.IncomeExpenditureId); //计算导入的学员费用是否付清
        }
    }

    /// <summary>
    /// 获取收支流水
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/incomeExpenditureStatement/get")]
    public async Task<dynamic> IncomeExpenditureStatement([FromQuery] IncomeExpenditureStatementInput input)
    {
        var financiaDetail = await _financialDetailsRep.Context.Queryable<FinancialDetails>()
            .InnerJoin<FinancesIncomeExpenditure>((fd, fi) => fi.Id == fd.IncomeExpenditureId)
            .InnerJoin<Student>((fd, fi, st) => st.Id == fi.StudentId)
            .InnerJoin<FinancesAllocation>((fd, fi, st, fa) => fa.Id == fd.FinancesAllocationId)
            .LeftJoin<ClassConfiguration>((fd, fi,  st,fa, cc) => cc.Id == st.ClassId)
            .WhereIF(!string.IsNullOrEmpty(input.QueryStudent), (fd, fi, st, fa, cc) => st.Name.Contains(input.QueryStudent) || st.CardId.Contains(input.QueryStudent))
            .WhereIF(!string.IsNullOrEmpty(input.PayPoint), (fd, fi, st, fa, cc) => fd.PayPoint.Contains(input.PayPoint))
            .WhereIF(input.StartDatetime != DateTime.MinValue && input.EndDatetime != DateTime.MaxValue, (fd, fi, st, fa, cc) => fd.PaymentTime >= input.StartDatetime && fd.PaymentTime <= input.EndDatetime)
            .WhereIF(input.ReconciliationStatus != null, (fd, fi, st, fa, cc) => fd.ReconciliationStatus == input.ReconciliationStatus)
            .Where((fd, fi, st, fa, cc) => fd.IsDeleted == false)
            .Distinct()
            .OrderByDescending((fd, fi, st, fa, cc) => fd.CreatedTime)
            .Select((fd, fi, st, fa, cc) => fd.FinancialSymbol)
            .ToPagedListAsync(input.PageNo, input.PageSize);

        var financiaDetails = await _financialDetailsRep.Context.Queryable<FinancialDetails>()
            .InnerJoin<FinancesIncomeExpenditure>((fd, fi) => fi.Id == fd.IncomeExpenditureId)
            .InnerJoin<Student>((fd, fi, st) => st.Id == fi.StudentId)
            .InnerJoin<FinancesAllocation>((fd, fi, st, fa) => fa.Id == fd.FinancesAllocationId)
            .LeftJoin<ClassConfiguration>((fd, fi, st, fa, cc) => cc.Id == st.ClassId)
            .Where((fd, fi, st, fa, cc) => financiaDetail.Items.Contains(fd.FinancialSymbol))
            .Where((fd, fi, st, fa, cc) => fd.IsDeleted == false)
            .OrderByDescending((fd, fi, st, fa, cc) => fd.CreatedTime)
            .Select((fd, fi, st, fa, cc) => new IncomeExpenditureStatementOutput
            {
                Id = fd.Id,
                Reconciler = fd.Reconciler,
                ReconciliationTime = fd.ReconciliationTime,
                DeleteReason = fd.DeleteReason,
            }, true)
            .ToListAsync();

        List<IncomeExpenditureStatementOutput> incomeExpenditureStatementOutput = new();
        foreach (var item in financiaDetail.Items)
        {
            IncomeExpenditureStatementOutput incomeExpenditureStatement = financiaDetails.First(u => u.FinancialSymbol == item);
            foreach (var financiadetail in financiaDetails)
            {
                if (financiadetail.FinancialSymbol != item) continue;
                if (financiadetail.Id == incomeExpenditureStatement.Id) continue;
                incomeExpenditureStatement.AmountOwing += financiadetail.AmountOwing;
                incomeExpenditureStatement.Charges += financiadetail.Charges;
                incomeExpenditureStatement.Expenditures += financiadetail.Expenditures;
                incomeExpenditureStatement.Preferential += financiadetail.Preferential;
                incomeExpenditureStatement.PaidBy += financiadetail.PaidBy;
                incomeExpenditureStatement.PaymentName += "，" + financiadetail.PaymentName;
                incomeExpenditureStatement.Receivables += financiadetail.Receivables;
                incomeExpenditureStatement.Refund += financiadetail.Refund;
            }
            incomeExpenditureStatementOutput.Add(incomeExpenditureStatement);
        }
        SqlSugarPagedList<IncomeExpenditureStatementOutput> sqlSugarPagedList = new()
        {
            PageIndex = financiaDetail.PageIndex,
            HasNextPages = financiaDetail.HasNextPages,
            HasPrevPages = financiaDetail.HasPrevPages,
            Items = incomeExpenditureStatementOutput,
            PageSize = financiaDetail.PageSize,
            TotalCount = financiaDetail.TotalCount,
            TotalPages = financiaDetail.TotalPages,
        };
        return sqlSugarPagedList.XnPagedResult();
    }

    /// <summary>
    /// 获取收支流水详细
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/incomeExpenditureStatement/details")]
    public async Task<dynamic> StatementDetails([FromQuery] StatementDetailsInput input)
    {
        var financiaDetails = await _financialDetailsRep.Context.Queryable<FinancialDetails>()
            .InnerJoin<FinancesIncomeExpenditure>((fd, fi) => fi.Id == fd.IncomeExpenditureId)
            .InnerJoin<Student>((fd, fi, st) => st.Id == fi.StudentId)
            .InnerJoin<FinancesAllocation>((fd, fi, st, fa) => fa.Id == fd.FinancesAllocationId)
            .InnerJoin<ClassConfiguration>((fd, fi, st, fa, cc) => cc.Id == st.ClassId)
            .Where((fd, fi, st, fa, cc) => fd.FinancialSymbol == input.FinancialSymbol)
            .Where((fd, fi, st, fa, cc) => fd.IsDeleted == false)
            .OrderByDescending((fd, fi, st, fa, cc) => fd.CreatedTime)
            .Select((fd, fi, st, fa, cc) => new IncomeExpenditureStatementOutput
            {
                Id = fd.Id,
                Reconciler = fd.Reconciler,
                ReconciliationTime = fd.ReconciliationTime,
                DeleteReason = fd.DeleteReason,
            }, true)
            .ToListAsync();
        return financiaDetails;
    }


    /// <summary>
    /// 导出收支流水
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/incomeExpenditureStatement/export")]
    public async Task<IActionResult> ExportIncomeExpenditure([FromQuery] IncomeExpenditureStatementInput input)
    {
        var financiaDetails = await _financialDetailsRep.Context.Queryable<FinancialDetails>()
            .InnerJoin<FinancesIncomeExpenditure>((fd, fi) => fi.Id == fd.IncomeExpenditureId)
            .InnerJoin<Student>((fd, fi, st) => st.Id == fi.StudentId)
            .InnerJoin<FinancesAllocation>((fd, fi, st, fa) => fa.Id == fd.FinancesAllocationId)
            .InnerJoin<ClassConfiguration>((fd, fi, st, fa, cc) => cc.Id == st.ClassId)
            .WhereIF(!string.IsNullOrEmpty(input.QueryStudent), (fd, fi, st, fa, cc) => st.Name.Contains(input.QueryStudent) || st.CardId.Contains(input.QueryStudent))
            .WhereIF(!string.IsNullOrEmpty(input.PayPoint), (fd, fi, st, fa, cc) => fd.PayPoint.Contains(input.PayPoint))
            .WhereIF(input.StartDatetime != DateTime.MinValue && input.EndDatetime != DateTime.MaxValue, (fd, fi, st, fa, cc) => fd.PaymentTime >= input.StartDatetime && fd.PaymentTime <= input.EndDatetime)
            .WhereIF(input.ReconciliationStatus != null, (fd, fi, st, fa, cc) => fd.ReconciliationStatus == input.ReconciliationStatus)
            .Where((fd, fi, st, fa, cc) => fd.IsDeleted == false)
            .Select((fd, fi, st, fa, cc) => new NotDeleteIncomeExpenditureOutput
            {
                Id = fd.Id,
                Reconciler = fd.Reconciler,
                ReconciliationTime = fd.ReconciliationTime,
            }, true)
            .ToListAsync();

        if (!financiaDetails.Any())
            throw Oops.Bah("没有数据");

        var memoryStream = new MemoryStream();
        memoryStream.SaveAs(financiaDetails);
        memoryStream.Seek(0, SeekOrigin.Begin);
        return await Task.FromResult(new FileStreamResult(memoryStream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
        {
            FileDownloadName = "收支流水.xlsx"
        });
    }

    /// <summary>
    /// 获取作废流水记录
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/incomeExpenditureStatement/deleteRecords")]
    public async Task<dynamic> DeleteInExpRecords([FromQuery] DeleteInExpRecordsInput input)
    {
        var financiaDetails = await _financialDetailsRep.Context.Queryable<FinancialDetails>()
            .InnerJoin<FinancesIncomeExpenditure>((fd, fi) => fi.Id == fd.IncomeExpenditureId)
            .InnerJoin<Student>((fd, fi, st) => st.Id == fi.StudentId)
            .InnerJoin<FinancesAllocation>((fd, fi, st, fa) => fa.Id == fd.FinancesAllocationId)
            .InnerJoin<ClassConfiguration>((fd, fi, st, fa, cc) => cc.Id == st.ClassId)
            .WhereIF(!string.IsNullOrEmpty(input.QueryStudent), (fd, fi, st, fa, cc) => st.Name.Contains(input.QueryStudent) || st.CardId.Contains(input.QueryStudent))
            .WhereIF(!string.IsNullOrEmpty(input.PayPoint), (fd, fi, st, fa, cc) => fd.PayPoint.Contains(input.PayPoint))
            .WhereIF(input.StartDatetime != DateTime.MinValue && input.EndDatetime != DateTime.MaxValue, (fd, fi, st, fa, cc) => fd.PaymentTime >= input.StartDatetime && fd.PaymentTime <= input.EndDatetime)
            .WhereIF(input.ReconciliationStatus != null, (fd, fi, st, fa, cc) => fd.ReconciliationStatus == input.ReconciliationStatus)
            .Where((fd, fi, st, fa, cc) => fd.IsDeleted == true)
            .OrderByDescending((fd, fi, st, fa, cc) => fd.CreatedTime)
            .Select((fd, fi, st, fa, cc) => new IncomeExpenditureStatementOutput
            {
                Id = fd.Id,
                Reconciler = fd.Reconciler,
                ReconciliationTime = fd.ReconciliationTime,
                DeleteReason = fd.DeleteReason,
            }, true)
            .ToPagedListAsync(input.PageNo, input.PageSize);
        return financiaDetails.XnPagedResult();
    }
    /// <summary>
    /// 导出作废收支流水
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/deleteIncomeExpenditure/export")]
    public async Task<IActionResult> ExportDeleteIncomeExpenditure([FromQuery] IncomeExpenditureStatementInput input)
    {
        var financiaDetails = await _financialDetailsRep.Context.Queryable<FinancialDetails>()
            .InnerJoin<FinancesIncomeExpenditure>((fd, fi) => fi.Id == fd.IncomeExpenditureId)
            .InnerJoin<Student>((fd, fi, st) => st.Id == fi.StudentId)
            .InnerJoin<FinancesAllocation>((fd, fi, st, fa) => fa.Id == fd.FinancesAllocationId)
            .InnerJoin<ClassConfiguration>((fd, fi, st, fa, cc) => cc.Id == st.ClassId)
            .WhereIF(!string.IsNullOrEmpty(input.QueryStudent), (fd, fi, st, fa, cc) => st.Name.Contains(input.QueryStudent) || st.CardId.Contains(input.QueryStudent))
            .WhereIF(!string.IsNullOrEmpty(input.PayPoint), (fd, fi, st, fa, cc) => fd.PayPoint.Contains(input.PayPoint))
            .WhereIF(input.StartDatetime != DateTime.MinValue && input.EndDatetime != DateTime.MaxValue, (fd, fi, st, fa, cc) => fd.PaymentTime >= input.StartDatetime && fd.PaymentTime <= input.EndDatetime)
            .Where((fd, fi, st, fa, cc) => fd.IsDeleted == true)
            .OrderByDescending((fd, fi, st, fa, cc) => fd.CreatedTime)
            .Select((fd, fi, st, fa, cc) => new IncomeExpenditureStatementOutput
            {
                Id = fd.Id,
                Reconciler = fd.Reconciler,
                ReconciliationTime = fd.ReconciliationTime,
                DeleteReason = fd.DeleteReason,
            }, true)
            .ToListAsync();

        if (!financiaDetails.Any())
            throw Oops.Bah("没有数据");

        var memoryStream = new MemoryStream();
        memoryStream.SaveAs(financiaDetails);
        memoryStream.Seek(0, SeekOrigin.Begin);
        return await Task.FromResult(new FileStreamResult(memoryStream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
        {
            FileDownloadName = "作废收支流水.xlsx"
        });
    }

    /// <summary>
    /// 收支打印
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/incomeExpenditureStatement/print")]
    public async Task<dynamic> StatementPrint(StatementPrintInput input)
    {
        var financiaDetails = await _financialDetailsRep.Context.Queryable<FinancialDetails>()
            .InnerJoin<FinancesIncomeExpenditure>((fd, fi) => fi.Id == fd.IncomeExpenditureId)
            .InnerJoin<Student>((fd, fi, st) => st.Id == fi.StudentId)
            .InnerJoin<FinancesAllocation>((fd, fi, st, fa) => fa.Id == fd.FinancesAllocationId)
            .InnerJoin<ClassConfiguration>((fd, fi, st, fa, cc) => cc.Id == st.ClassId)
            .WhereIF(!input.IncomeExpenditureId.IsNullOrZero(), (fd, fi, st, fa, cc) => fd.IncomeExpenditureId == input.IncomeExpenditureId)
            .WhereIF(input.FinancialSymbol.Any(), (fd, fi, st, fa, cc) => input.FinancialSymbol.Contains(fd.FinancialSymbol))
            .Where((fd, fi, st, fa, cc) => fd.IsDeleted == false)
            .OrderByDescending((fd, fi, st, fa, cc) => fd.PaymentTime)
            .Select((fd, fi, st, fa, cc) => new IncomeExpenditureStatementOutput
            {
                Id = fd.Id,
                Reconciler = fd.Reconciler,
                ReconciliationTime = fd.ReconciliationTime,
                DeleteReason = fd.DeleteReason,
            }, true)
            .ToListAsync();
        var financiaDis = financiaDetails.DistinctBy(u => u.FinancialSymbol).ToList();
        List<StatementPrintOutput> outputList = new();
        foreach (var item in financiaDis)
        {
            StatementPrintOutput output = new()
            {
                CardId = item.CardId,
                Name = item.Name,
                FinancialSymbol = item.FinancialSymbol,
                PaymentMethod = item.PaymentMethod,
                Agent = item.Agent,
                PayPoint = item.PayPoint,
                PaymentTime = item.PaymentTime,
            };

            var paymentdata = PaymentdataHandle(financiaDetails, item.FinancialSymbol, item.FundsUse);
            output.Total = paymentdata.Total;
            output.TotalCapital = PriceToCnUtil.PriceToCn(paymentdata.Total);
            output.Table = paymentdata.PaymentLists;
            outputList.Add(output);
        }
        return outputList;
    }

    /// <summary>
    /// 支付款项处理
    /// </summary>
    /// <param name="financiaDetails"></param>
    /// <param name="financialSymbol"></param>
    /// <param name="fundsUse"></param>
    /// <returns></returns>
    private static Paymentdata PaymentdataHandle(List<IncomeExpenditureStatementOutput> financiaDetails, string financialSymbol, string fundsUse)
    {
        decimal total = 0;
        List<PaymentList> paymentLists = new();
        foreach (var financiaDetail in financiaDetails)
        {
            if (financiaDetail.FinancialSymbol != financialSymbol) continue;
            if (fundsUse == FundsUseEnum.收入.ToString())
            {
                var payment = new PaymentList()
                {
                    Money = financiaDetail.PaidBy,
                    PaymentName = financiaDetail.PaymentName,
                    Remark = financiaDetail.Remark,
                };
                paymentLists.Add(payment);
                total += (decimal)payment.Money;
            }
            if (fundsUse == FundsUseEnum.支出.ToString())
            {
                var payment = new PaymentList()
                {
                    Money = financiaDetail.Expenditures,
                    PaymentName = financiaDetail.PaymentName,
                    Remark = financiaDetail.Remark,
                };
                paymentLists.Add(payment);
                total += (decimal)payment.Money;
            }
            if (fundsUse == FundsUseEnum.退费.ToString())
            {
                var payment = new PaymentList()
                {
                    Money = financiaDetail.Refund,
                    PaymentName = financiaDetail.PaymentName,
                    Remark = financiaDetail.Remark,
                };
                paymentLists.Add(payment);
                total += (decimal)payment.Money;
            }
        }
        return new Paymentdata { PaymentLists = paymentLists, Total = total };
    }
}
