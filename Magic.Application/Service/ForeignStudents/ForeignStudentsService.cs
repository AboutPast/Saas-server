using Furion;
using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Furion.FriendlyException;
using Magic.Application.Entity.Foreigntudents;
using Magic.Application.Enum;
using Magic.Application.Service.ForeignStudents;
using Magic.Application.Service.ForeignStudents.Dto;
using Magic.Core;
using Magic.Core.Entity;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MiniExcelLibs;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using Yitter.IdGenerator;

/// <summary>
/// 外校学员管理
/// </summary>
[ApiDescriptionSettings("Application", Name = "ForeignStudents")]
public class ForeignStudentsService : IForeignStudentsService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<ForeignStudents> _foreignStudentsRep;

    public ForeignStudentsService(SqlSugarRepository<ForeignStudents> foreignStudentsRep)
    {
        _foreignStudentsRep = foreignStudentsRep;
    }

    /// <summary>
    /// 添加外校学员
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/foreignStudents/add")]
    public async Task AddForeignStudents(AddForeignStudentsInput input)
    {
        var foreignStudents = input.Adapt<ForeignStudents>();
        if (input.Audit == (int)AuditEnum.通过)
        {
            if (input.RegistrationDate > input.EffectiveDate || input.Payment != (int)PaymentEnum.收齐)
            {
                throw Oops.Bah("审核状态错误！");
            }
        }
        await _foreignStudentsRep.InsertAsync(foreignStudents);
    }

    /// <summary>
    /// 删除外校学员
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/foreignStudents/delete")]
    public async Task DeleteForeignStudents(DeleteForeignStudentsInput input)
    {
        var foreignStudents = await _foreignStudentsRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        await _foreignStudentsRep.DeleteAsync(foreignStudents);
    }

    /// <summary>
    /// 获取外校学员列表
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/foreignStudents/get")]
    public async Task<dynamic> GetForeignStudents([FromQuery] GetForeignStudentsInput input)
    {
        var foreignStudents = await _foreignStudentsRep.Context.Queryable<ForeignStudents>()
            .WhereIF(!string.IsNullOrEmpty(input.Name), u => u.Name.Contains(input.Name))
            .WhereIF(!string.IsNullOrEmpty(input.CardId), u => u.CardId.Contains(input.CardId))
            .OrderByDescending(u => u.CreatedTime)
            .Select<GetForeignStudentsOutput>()
            .ToPagedListAsync(input.PageNo, input.PageSize);
        return foreignStudents.XnPagedResult();
    }

    /// <summary>
    /// 根据id获取外校学员信息
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/foreignStudents/detail")]
    public async Task<dynamic> ForeignStudentsDetail(ForeignStudentsDetailInput input)
    {
        var foreignStudents = await _foreignStudentsRep.Context.Queryable<ForeignStudents>()
            .Where(u => u.Id == input.Id)
            .Select<GetForeignStudentsOutput>()
            .FirstAsync();
        return foreignStudents;
    }

    /// <summary>
    /// 修改外校学员信息
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/foreignStudents/Update")]
    public async Task UpdateForeignStudents(UpdateForeignStudentsInput input)
    {
        var foreignStudents = input.Adapt<ForeignStudents>();
        var num = await _foreignStudentsRep.AsUpdateable(foreignStudents)
            .IgnoreColumns(ignoreAllNullColumns: true)
            .ExecuteCommandAsync();
        if (num == 0) throw Oops.Bah("更新失败！");
    }

    /// <summary>
    /// 导出外校学员信息
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/foreignStudents/export")]
    public async Task<IActionResult> ExportForeignStudents([FromQuery] ExportForeignStudentsInput input)
    {
        var foreignStudent = await _foreignStudentsRep.Context.Queryable<ForeignStudents>()
            .Select(u => new
            {
                姓名 = u.Name,
                性别 = u.Sex,
                身份证号 = u.CardId,
                学员住址 = u.Address,
                报名日期 = u.RegistrationDate,
                审核状态 = u.Audit,
                缴费状态 = u.Payment,
                有效日期 = u.EffectiveDate
            })
            .ToListAsync();
        List<ExortForeignStudentsOutput> foreignStudents = new List<ExortForeignStudentsOutput>();
        foreach (var item in foreignStudent)
        {
            var exortForeignStudentsOutput = item.Adapt<ExortForeignStudentsOutput>();
            exortForeignStudentsOutput.缴费状态 = item.缴费状态 == (int)PaymentEnum.未收齐 ? PaymentEnum.未收齐.ToString() : PaymentEnum.收齐.ToString();
            exortForeignStudentsOutput.审核状态 = item.审核状态 == (int)AuditEnum.未通过 ? AuditEnum.未通过.ToString() : AuditEnum.通过.ToString();
            foreignStudents.Add(exortForeignStudentsOutput);
        }
        var memoryStream = new MemoryStream();
        memoryStream.SaveAs(foreignStudents);
        memoryStream.Seek(0, SeekOrigin.Begin);
        return await Task.FromResult(new FileStreamResult(memoryStream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
        {
            FileDownloadName = "外校学员档案.xlsx"
        });
    }

    /// <summary>
    /// 导入外校学员信息
    /// </summary>
    /// <param name="file"></param>
    /// <returns></returns>
    [HttpPost("/foreignStudents/import")]
    public async Task ImportForeignStudents(IFormFile file)
    {
        var path = Path.Combine(Path.GetTempPath(), $"{YitIdHelper.NextId()}.xlsx");
        using (var stream = File.Create(path))
        {
            await file.CopyToAsync(stream);
        }
        var rows = MiniExcel.Query<ForeignStudents>(path).ToList(); // 解析
        string errMsg = string.Empty;
        // 导入数据特殊处理
        for (int i = 0; i < rows.Count; i++)
        {
            if (string.IsNullOrEmpty(rows[i].CardId)) throw Oops.Bah($"第{i + 2}行记录错误，身份号码不能为空");
            var audit = rows[i].AuditText.Equals(AuditEnum.通过.ToString()) ? (int)AuditEnum.通过 : (int)AuditEnum.未通过;
            rows[i].Audit = audit;
            var payment = rows[i].PaymentText.Equals(PaymentEnum.收齐.ToString()) ? (int)PaymentEnum.收齐 : (int)PaymentEnum.未收齐;
            rows[i].Payment = payment;
            if (rows[i].Audit == (int)AuditEnum.通过)
            {
                if (rows[i].EffectiveDate < rows[i].RegistrationDate || rows[i].Payment != (int)PaymentEnum.收齐)
                {
                    throw Oops.Bah($"第{i + 2}行记录错误，数据错误");
                }
            }
        }
        var x = _foreignStudentsRep.Context.Storageable(rows)
          .WhereColumns(it => it.CardId)//指定非主键为条件（这一列数据库要唯一，多个new {it.id,it.name}）
          .ToStorage();//将数据进行分组 
        x.AsInsertable.ExecuteCommand();
        //重点看这一行更新要过滤掉实体主键 
        x.AsUpdateable.IgnoreColumns(z => new { z.Id, z.CardPhoto }).IgnoreColumns(ignoreAllNullColumns: true).ExecuteCommand();
    }

    /// <summary>
    /// 导入模板下载
    /// </summary>
    /// <returns></returns>
    [HttpGet("/foreignStudents/download")]
    public IActionResult DownLoadForeignStudents()
    {
        var filePath = Path.Combine(App.WebHostEnvironment.WebRootPath, CommonConst.IMPORTFILE_DIR, "外校学员导入模板.xlsx");
        var fileName = HttpUtility.UrlEncode("外校学员导入模板.xlsx", Encoding.GetEncoding("UTF-8"));
        var result = new FileStreamResult(new FileStream(filePath, FileMode.Open), "application/octet-stream") { FileDownloadName = fileName };
        return result;
    }

    /// <summary>
    /// 验证外校学员审核是否通过
    /// </summary>
    /// <returns></returns>
    [AllowAnonymous]
    [HttpGet("/foreignStudents/qualifiedInspection")]
    public async Task QualifiedInspection()
    {
        var auditList = await _foreignStudentsRep.Where(u => u.Audit == (int)AuditEnum.通过).ToListAsync();
        if (auditList != null)
        {
            foreach (var audit in auditList)
            {
                if (audit.EffectiveDate < DateTime.Now.Date)
                {
                    await _foreignStudentsRep.AsUpdateable(new ForeignStudents { Audit = (int)AuditEnum.未通过 })
                        .UpdateColumns(u => u.Audit).Where(u => u.Id == audit.Id)
                        .ExecuteCommandAsync();
                }
            }
        }
    }
}

