using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Furion.FriendlyException;
using Magic.Application.Entity.Prebook;
using Magic.Application.Entity.Student;
using Magic.Application.Enum;
using Magic.Application.Service.Prebook;
using Magic.Application.Service.Prebook.Dto;
using Magic.Core;
using Magic.Core.Entity;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using MiniExcelLibs;
using SqlSugar;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;


/// <summary>
/// 预约学车记录管理
/// </summary>
[ApiDescriptionSettings("Application", Name = "PreAppointment")]
public class PreAppointmentService : IPreAppointmentService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<PreAppointment> _preAppointmentRep;  // 预约表仓储
    private readonly SqlSugarRepository<PreCoursesettings> _preCoursesettingsRep;
    private readonly SqlSugarRepository<PreCourseplan> _preCourseplanRep;
    private readonly SqlSugarRepository<PreCourseplanlot> _preCourseplanlotRep;
    private readonly SqlSugarRepository<PreCourse> _preCourseRep;

    public PreAppointmentService(SqlSugarRepository<PreAppointment> preAppointmentRep,
        SqlSugarRepository<PreCoursesettings> preCoursesettingsRep,
        SqlSugarRepository<PreCourseplan> preCourseplanRep,
        SqlSugarRepository<PreCourseplanlot> preCourseplanlotRep,
        SqlSugarRepository<PreCourse> preCourseRep)
    {
        _preAppointmentRep = preAppointmentRep;
        _preCoursesettingsRep = preCoursesettingsRep;
        _preCourseplanRep = preCourseplanRep;
        _preCourseplanlotRep = preCourseplanlotRep;
        _preCourseRep = preCourseRep;
    }

    /// <summary>
    /// 添加练车预约
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/preAppointment/add")]
    public async Task AddPreAppointment(AddPreAppointmentInput input)
    {
        var count = await _preAppointmentRep.Context.Queryable<PreAppointment>()
            .Where(u => u.Status == (int)PickupEnum.Booking || u.Status == (int)PickupEnum.Finish)
            .Where(u => u.AppointmentDate.Date == input.AppointmentDate.Date && u.CourseSettings_Id == input.CourseSettings_Id && u.Course_Id == input.Course_Id)
            .ClearFilter()
            .CountAsync();
        var courseNum = await _preCoursesettingsRep.Context.Queryable<PreCoursesettings>().Where(u => u.Id == input.CourseSettings_Id).Select(u => u.Number).ClearFilter().FirstAsync();
        if (courseNum == count) throw Oops.Bah("课程人数已满");
        var shiftAppointmentRecord = input.Adapt<PreAppointment>();
        shiftAppointmentRecord.Status = 1;
        await _preAppointmentRep.InsertAsync(shiftAppointmentRecord);
    }

    /// <summary>
    /// 删除练车预约
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/preAppointment/delete")]
    public async Task DeletePreAppointment(DeletePreAppointmentInput input)
    {
        var preAppointment = await _preAppointmentRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        await _preAppointmentRep.DeleteAsync(preAppointment);
    }

    /// <summary>
    /// 获取练车预约
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/preAppointment/get")]
    public async Task<dynamic> GetPreAppointment([FromQuery] GetPreAppointmentInput input)
    {
        var preAppointment = await _preAppointmentRep.Context
            .Queryable<PreAppointment, Student>((pa, s) => s.Id == pa.Student_Id)
            //.LeftJoin<Student>((pa, s) => s.Id == pa.Student_Id)
            .LeftJoin<PreCourseplan>((pa, s, pcp) => pcp.Id == pa.CoursePlan_Id)
            .LeftJoin<PreCoursesettings>((pa, s, pcp, pc) => pc.Id == pa.CourseSettings_Id)
            .LeftJoin<PreCourse>((pa, s, pcp, pc, p) => p.Id == pa.Course_Id)
            .WhereIF(!string.IsNullOrEmpty(input.Name), (pa, s, pcp, pc, p) => s.Name.Contains(input.Name))
            .WhereIF(input.Code != null, (pa, s, pcp, pc, p) => p.Code == input.Code)
            .WhereIF(input.Branch_Id != null, (pa, s, pcp, pc, p) => pcp.Branch_Id == input.Branch_Id)
            .WhereIF(input.StartAppointmentDate != DateTime.MinValue && input.EndAppointmentDate != DateTime.MinValue,
            (pa, s, pcp, pc, p) => pa.AppointmentDate.Date >= input.StartAppointmentDate.Date && pa.AppointmentDate <= input.EndAppointmentDate)
            .WhereIF(input.Status != null, (pa, s, pcp, pc, p) => pa.Status == input.Status)
            .OrderByDescending((pa, s, pcp, pc, p) => pa.AppointmentDate)
            .Select((pa, s, pcp, pc, p) => new
            {
                pa.Id,
                s.Name,
                s.Phone,
                AppointmentDate = pa.AppointmentDate.ToString(CommonConst.DateFormat),
                StartTime = pc.StartTime.ToString("HH:mm"),
                EndTime = pc.EndTime.ToString("HH:mm"),
                p.Code,
                pcp.Branch_Id,
                pa.Status
            })
            .ToPagedListAsync(input.PageNo, input.PageSize);
        return preAppointment.XnPagedResult();
    }

    /// <summary>
    /// 根据id查询练车记录
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/preAppointment/detail")]
    public async Task<dynamic> PreAppointmentDetail([FromQuery] PreAppointmentDetailInput input)
    {
        var preAppointment = await _preAppointmentRep.Context
            .Queryable<PreAppointment, Student, PreCourseplan, PreCoursesettings, PreCourse>(
            (pa, s, pcp, pc, p) => s.Id == pa.Student_Id && pcp.Id == pa.CoursePlan_Id
            && pc.Id == pa.CourseSettings_Id && p.Id == pa.Course_Id)
            .Where((pa, s, pcp, pc, p) => pa.Id == input.Id)
            .OrderByDescending((pa, s, pcp, pc, p) => pa.AppointmentDate)
            .Select((pa, s, pcp, pc, p) => new
            {
                pa.Id,
                StudentId = s.Id,
                s.Name,
                s.Phone,
                AppointmentDate = pa.AppointmentDate.ToString(CommonConst.DateFormat),
                CoursesttingsId = pc.Id,
                StartTime = pc.StartTime.ToString("HH:mm"),
                EndTime = pc.EndTime.ToString("HH:mm"),
                CourseId = p.Id,
                pcp.Branch_Id
            })
            .ToListAsync();
        return preAppointment;
    }

    /// <summary>
    /// 修改预约记录
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/preAppointment/update")]
    public async Task UpdatePreAppointment(UpdatePreAppointmentInput input)
    {
        var preAppointment = input.Adapt<PreAppointment>();
        await _preAppointmentRep.AsUpdateable(preAppointment)
            .UpdateColumns(u => new
            {
                u.CoursePlan_Id,
                u.AppointmentDate,
                u.CourseSettings_Id,
                u.Course_Id,
                u.Status,
                u.UpdatedTime,
                u.UpdatedUserId,
                u.UpdatedUserName
            })
            .Where(u => u.Id == input.Id)
            .ExecuteCommandAsync();

    }

    /// <summary>
    /// 获取分店Id和名称
    /// </summary>
    /// <returns></returns>
    [HttpGet("/preAppointment/getBranchName")]
    public async Task<dynamic> GetBranchName()
    {
        var status = 1;
        var branchName = await _preCourseplanRep.Context.Queryable<PreCourseplan, SysOrg>((p, s) => s.Id == p.Branch_Id)
            .Where((p, s) => p.Status == status)
            .Where((p, s) => p.IsDeleted == false)
            .Select((p, s) => new
            {
                CourseplanId = p.Id,
                BranchId = s.Id,
                s.Name
            })
            .ToListAsync();
        return branchName;
    }

    /// <summary>
    /// 获取排课计划
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/preAppointment/getPreCourseplanInfo")]
    public async Task<dynamic> GetPreCourseplanInfo([FromQuery] GetPreCourseplanInfoInput input)
    {
        var preCourseplan = await _preCourseplanRep.Where(u => u.Id == input.CourseplanId)
            .Select(u => new
            {
                u.FirstRelease,
                u.StartDate,
                u.EndDate,
            })
            .ToListAsync();
        return preCourseplan;
    }

    /// <summary>
    /// 获取练车时间
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/preAppointment/getCourseTime")]
    public async Task<dynamic> GetCourseTime([FromQuery] GetCourseTimeInput input)
    {
        var week = input.AppointmentDate.ToString("ddd");
        var timePlan = await _preCourseplanlotRep.Context.Queryable<PreCourseplanlot>()
            .Where(u => u.CoursePlanId == input.CourseplanId && u.Week == week)
            .Where(u => u.Status == 1 && u.IsDeleted == false)
            .Select(u => u.PreTimePlanId).FirstAsync();
        var courses = await _preCoursesettingsRep.Context.Queryable<PreCoursesettings>().Where(u => u.TimePlanId == timePlan && u.CourseStatus == 1)
            .Where(u => u.IsDeleted == false)
            .Select(u => new
            {
                u.StartTime,
                u.EndTime,
                u.TimePlanId,
            })
            .ToListAsync();
        return courses.GroupBy(d => new { d.StartTime, d.EndTime }).Select(d => d.FirstOrDefault()).ToList();
    }

    /// <summary>
    /// 获取练车课程
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/preAppointment/getCourse")]
    public async Task<dynamic> GetCourse(GetCourseInput input)
    {
        var courses = await _preCoursesettingsRep.Context
            .Queryable<PreCoursesettings, PreCourse, SysDictType, SysDictData>((pc, p, s, sd) => p.CourseSettingsId == pc.Id && p.IsDeleted == false)
            .Where((pc, p, s, sd) => s.Code == p.DictCode && sd.TypeId == s.Id && sd.Code == p.Code.ToString())
            .Where((pc, p, s, sd) => pc.StartTime == input.StartTime && pc.EndTime == input.EndTime && pc.TimePlanId == input.TimePlanId)
            .Where((pc, p, s, sd) => pc.IsDeleted == false && p.IsDeleted == false)
            .Select((pc, p, s, sd) => new
            {
                CoursesettingsId = pc.Id,
                CourseId = p.Id,
                sd.Value,
                remainder = pc.Number - SqlFunc.Subqueryable<PreAppointment>()
                .Where(u => u.Status == (int)PickupEnum.Booking || u.Status == (int)PickupEnum.Finish)
                .Where(u => u.CourseSettings_Id == pc.Id && u.Course_Id == p.Id && u.AppointmentDate.Date == input.AppointmentDate.Date)
                .Count(),
            })
            .ToListAsync();
        return courses;
    }

    /// <summary>
    /// 导出预约数据
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/preAppointment/export")]
    public async Task<dynamic> ExportPreAppointment([FromQuery] ExportPreAppointmentInput input)
    {
        var preAppointment = await _preAppointmentRep.Context
            .Queryable<PreAppointment, Student>((pa, s) => s.Id == pa.Student_Id)
            //.LeftJoin<Student>((pa, s) => s.Id == pa.Student_Id)
            .LeftJoin<PreCourseplan>((pa, s, pcp) => pcp.Id == pa.CoursePlan_Id)
            .LeftJoin<PreCoursesettings>((pa, s, pcp, pc) => pc.Id == pa.CourseSettings_Id)
            .LeftJoin<PreCourse>((pa, s, pcp, pc, p) => p.Id == pa.Course_Id)
            .LeftJoin<SysOrg>((pa, s, pcp, pc, p, so) => so.Id == pcp.Branch_Id)
            .LeftJoin<SysDictType>((pa, s, pcp, pc, p, so, sd) => sd.Code == p.DictCode)
            .LeftJoin<SysDictData>((pa, s, pcp, pc, p, so, sd, sdd) => sdd.TypeId == sd.Id && sdd.Code == p.Code.ToString())
            .WhereIF(!string.IsNullOrEmpty(input.Name), (pa, s, pcp, pc, p, so, sd, sdd) => s.Name.Contains(input.Name))
            .WhereIF(input.Branch_Id != null, (pa, s, pcp, pc, p, so, sd, sdd) => pcp.Branch_Id == input.Branch_Id)
            .WhereIF(input.Code != null, (pa, s, pcp, pc, p) => p.Code == input.Code)
            .WhereIF(input.StartAppointmentDate != DateTime.MinValue && input.EndAppointmentDate != DateTime.MinValue,
            (pa, s, pcp, pc, p) => pa.AppointmentDate.Date >= input.StartAppointmentDate.Date && pa.AppointmentDate <= input.EndAppointmentDate)
            .WhereIF(input.Status != null, (pa, s, pcp, pc, p, so, sd, sdd) => pa.Status == input.Status)
            .OrderByDescending((pa, s, pcp, pc, p, so, sd, sdd) => pa.AppointmentDate)
            .Select((pa, s, pcp, pc, p, so, sd, sdd) => new
            {
                姓名 = s.Name,
                电话 = s.Phone,
                预约日期 = pa.AppointmentDate.ToString(CommonConst.DateFormat),
                开始时间 = pc.StartTime.ToString("HH:mm"),
                结束时间 = pc.EndTime.ToString("HH:mm"),
                预约项目 = sdd.Value,
                分店名 = so.Name,
                状态 = (CourseEnum)pa.Status
            })
            .ToListAsync();
        var memoryStream = new MemoryStream();
        memoryStream.SaveAs(preAppointment);
        memoryStream.Seek(0, SeekOrigin.Begin);
        return await Task.FromResult(new FileStreamResult(memoryStream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
        {
            FileDownloadName = "预约练车记录.xlsx"
        });
    }
}
