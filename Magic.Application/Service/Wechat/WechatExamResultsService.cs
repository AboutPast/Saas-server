using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Furion.FriendlyException;
using Magic.Application;
using Magic.Application.Entity;
using Magic.Application.Entity.DrivingEncyclopedia;
using Magic.Application.Enum;
using Magic.Application.Service.Wechat;
using Magic.Application.Service.Wechat.Dto;
using Magic.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/// <summary>
/// 考试成绩管理
/// </summary>
[ApiDescriptionSettings("MiniProgram", Name = "ExamResults")]
[AllowAnonymous]
public class WechatExamResultsService : IWechatExamResultsService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<Exam> _examRep;


    public WechatExamResultsService(SqlSugarRepository<Exam> examRep)
    {
        _examRep = examRep;
    }

    /// <summary>
    /// 获取考试记录
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/wechatExamResults/getExamRecords")]
    public async Task<dynamic> GetExamRecords([FromQuery] GetExamRecordsInput input)
    {
        var exam = await _examRep.Context.Queryable<Exam>()
            .Where(u => u.StudentId == input.Id)
            .OrderBy(u => u.ExamDate)
            .Select<GetExamRecordsOutput>()
            .ClearFilter()
            .ToListAsync();
        return exam;
    }

    /// <summary>
    /// 获取最近的考试
    /// </summary>
    /// <returns></returns>
    [HttpGet("/wechatExamResults/recentExam")]
    public async Task<dynamic> RecentExam([FromQuery] RecentExamInput input)
    {
        var exam = await _examRep.Context.Queryable<Exam>()
            .Where(u => u.StudentId == input.Id)
            .Where(u => u.State == ExamState.约考成功)
            .OrderBy(u => u.ExamDate)
            .Select<RecentExamOutput>()
            .ClearFilter()
            .FirstAsync();
        return exam;
    }

    /// <summary>
    /// 修改考试状态
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/wechatExamResults/updateExamStatus")]
    public async Task UpdateExamStatus(UpdateExamStatusInput input)
    {
        var exam = await _examRep.FirstOrDefaultAsync(u => u.Id == input.ExamId);
        if (input.State != ExamState.取消约考)
        {
            if (exam.State != ExamState.约考成功) throw Oops.Bah("禁止修改");
            if (exam.State == ExamState.约考成功 && exam.ExamDate.Date > DateTime.Now.Date) throw Oops.Bah("禁止修改");
        }
        await _examRep.AsUpdateable(new Exam() { State = input.State, Audits = ExamAuditEnum.未审核 })
            .UpdateColumns(u => new { u.State, u.Audits })
            .Where(u => u.Id == input.ExamId)
            .ExecuteCommandAsync();
    }
}

