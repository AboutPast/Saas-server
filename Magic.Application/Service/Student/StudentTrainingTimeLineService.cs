using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Furion.FriendlyException;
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
using System.Xml.Linq;

[ApiDescriptionSettings("Application", Name = "student", Order = 100)]
public class StudentTrainingTimeLineService : IStudentTrainingTimeLineService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<StudentTrainingTimeLine> _studentTrainingTimeLineRep;  // 员工表仓储

    public StudentTrainingTimeLineService(SqlSugarRepository<StudentTrainingTimeLine> studentTrainingTimeLineRep)
    {
        _studentTrainingTimeLineRep = studentTrainingTimeLineRep;
    }
    /// <summary>
    /// 新增学员培训TimeLine
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [NonAction]
    public async Task AddStudentTrainingTimeLine(AddStudentTrainingTimeLineInput input)
    {
        var studentTrainingTimeLine = input.Adapt<StudentTrainingTimeLine>();
        await _studentTrainingTimeLineRep.InsertAsync(studentTrainingTimeLine);
    }
    /// <summary>
    /// 删除学员培训TimeLine
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/studenttrainingtimeline/delete")]
    public async Task DeleteStudentTrainingTimeLine(DeleteStudentTrainingTimeLineInput input)
    {
        var studentTrainingTimeLine = await _studentTrainingTimeLineRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        await _studentTrainingTimeLineRep.DeleteAsync(studentTrainingTimeLine);
    }

    /// <summary>
    /// 学员培训TimeLine单条明细
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/studenttrainingtimeline/detail")]
    public async Task<dynamic> GetStudentTrainingTimeLineData([FromQuery] StudentTrainingTimeLineInput input)
    {
        return await _studentTrainingTimeLineRep.FirstOrDefaultAsync(u => u.Id == input.Id);
    }
    /// <summary>
    /// 更新学员培训TimeLine
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [NonAction]
    public async Task UpdateStudentTrainingTimeLine(UpdateStudentTrainingTimeLineInput input)
    {
        var isExist = await _studentTrainingTimeLineRep.AnyAsync(u => u.Id == input.Id);
        if (!isExist) throw Oops.Bah(ErrorCode.A0001);

        var studentTrainingTimeLine = input.Adapt<StudentTrainingTimeLine>();
        await _studentTrainingTimeLineRep.AsUpdateable(studentTrainingTimeLine).IgnoreColumns(ignoreAllNullColumns: true).ExecuteCommandAsync();
    }
    /// <summary>
    /// 保存学员培训TimeLine
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/studenttrainingtimeline/save")]
    public async Task SaveStudentTrainingTimeLine(AddStudentTrainingTimeLineInput input)
    {
        var isExist = await _studentTrainingTimeLineRep.AnyAsync(u => u.Id == input.Id);
        var studentTrainingTimeLine = input.Adapt<StudentTrainingTimeLine>();
        if (!isExist)
        {   
            await _studentTrainingTimeLineRep.InsertAsync(studentTrainingTimeLine);
        }
        else
        {
            await _studentTrainingTimeLineRep.AsUpdateable(studentTrainingTimeLine).IgnoreColumns(ignoreAllNullColumns: true).ExecuteCommandAsync();
        }
    }
    /// <summary>
    /// 学员培训TimeLine记录列表
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/studenttrainingtimeline/list")]
    public async Task<object> QueryStudentTrainingTimeLinePageList([FromQuery] StudentTrainingTimeLineInput input)
    {
        var studentTrainingTimeLine = await _studentTrainingTimeLineRep.Context.Queryable<StudentTrainingTimeLine, Student>((st, s) => st.StudentId == s.Id)
           .WhereIF(!string.IsNullOrEmpty(input.Name), (st, s) => s.Name == input.Name)
           .OrderBy((st, s) => st.CreatedTime)
           .Select((st, s) => new { st.Id, st.IsPass, s.Name, st.StudentId, st.ProductNum, st.ProductType, st.ProjectCategory, st.ProjectName, st.Remark, st.CarTotalMileage,st.StartTime,st.EndTime })
           .ToPagedListAsync(input.PageNo, input.PageSize);
        return studentTrainingTimeLine.XnPagedResult();
    }
}

