using FreeRedis;
using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Furion.FriendlyException;
using Magic.Application.Entity.Prebook;
using Magic.Application.Service.Prebook;
using Magic.Application.Service.Prebook.Dto;
using Magic.Core;
using Magic.Core.Service;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

/// <summary>
/// 学车课程管理
/// </summary>
[ApiDescriptionSettings("Application", Name = "PreCoursePlan")]
public class PreCoursePlanService : IPreCoursePlanService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<PrebookTimeplan> _prebookTimeplanRep;  // 预约表仓储
    private readonly SqlSugarRepository<PreCourseplan> _preCourseplanRep;
    private readonly SqlSugarRepository<PreCourseplanlot> _preCourseplanlotRep;
    private readonly SqlSugarRepository<PreCoursesettings> _preCoursesettingsRep;
    private readonly SqlSugarRepository<PreAppointment> _preAppointmentRep;
    private readonly IRedisClient _redisClient;

    public PreCoursePlanService(SqlSugarRepository<PrebookTimeplan> prebookTimeplanRep,
        SqlSugarRepository<PreCourseplan> preCourseplanRep,
        SqlSugarRepository<PreCourseplanlot> preCourseplanlotRep,
        SqlSugarRepository<PreCoursesettings> preCoursesettingsRep,
        SqlSugarRepository<PreAppointment> preAppointmentRep,
        IRedisClient redisClient)
    {
        _prebookTimeplanRep = prebookTimeplanRep;
        _preCourseplanlotRep = preCourseplanlotRep;
        _preCourseplanRep = preCourseplanRep;
        _preCoursesettingsRep = preCoursesettingsRep;
        _preAppointmentRep = preAppointmentRep;
        _redisClient = redisClient;
    }

    /// <summary>
    /// 增加排课计划
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/preCoursePlan/add")]
    public async Task AddPreCoursePlan(AddPlanInput input)
    {
        var preCourseplan = input.Adapt<PreCourseplan>();
        preCourseplan.Id = Yitter.IdGenerator.YitIdHelper.NextId();
        var isExist = await _preCourseplanRep
            .AnyAsync(u => u.Name == preCourseplan.Name && u.IsDeleted == false);
        if (isExist) throw Oops.Bah(ErrorCode.A0002);
        //判断唯一启用
        if (input.Status == 1) { await Sole(input.Branch_Id); }
        if (input.IsForever == 1) preCourseplan.EndDate = DateTime.Now.AddYears(1000);
        List<PreCourseplanlot> preCourseplanlotList = new();
        foreach (var courseplan in input.Courseplanlot)
        {
            var courseplanlot = new Courseplanlot()
            {
                Week = courseplan.Week,
                Status = courseplan.Status,
                PreTimePlanId = courseplan.PreTimePlanId
            };
            var add = courseplanlot.Adapt<PreCourseplanlot>();
            add.CoursePlanId = preCourseplan.Id;
            preCourseplanlotList.Add(add);
        }
        await _preCourseplanlotRep.InsertAsync(preCourseplanlotList);
        await _preCourseplanRep.InsertAsync(preCourseplan);
    }

    /// <summary>
    /// 删除计划
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/preCoursePlan/delete")]
    public async Task DeletePreCoursePlan(DeletePlanInput input)
    {
        var status = 1;
        var count = await _preAppointmentRep.Where(u => u.CoursePlan_Id == input.Id && u.Status == status).AnyAsync();
        if (count) throw Oops.Bah("已有学生预约，禁止删除！");
        var preCourseplan = await _preCourseplanRep
            .FirstOrDefaultAsync(u => u.Id == input.Id);
        if (preCourseplan != null)
        {
            preCourseplan.IsDeleted = true;
            await _preCourseplanRep.AsUpdateable(preCourseplan).Where(u => u.Id == input.Id).ExecuteCommandAsync();
            await DeletePreCourse(preCourseplan);

            //删除缓存
            await _redisClient.DelAsync("BranchName", $"PreCourseplan:PreCourseplan_{input.Id}");
            await _redisClient.DeleteKeysByPrefixAsync($"GetLesson:GetLesson_{input.Id}");
        }
        else
        {
            throw Oops.Bah("删除失败");
        }
    }

    /// <summary>
    /// 删除课程
    /// </summary>
    /// <param name="preCourseplan"></param>
    /// <returns></returns>
    private async Task DeletePreCourse(PreCourseplan preCourseplan)
    {
        var preCourseplanLot = await _preCourseplanlotRep.Where(u => u.CoursePlanId == preCourseplan.Id).ToListAsync();
        List<PreCourseplanlot> preCourseplanlotList = new();
        foreach (var item in preCourseplanLot)
        {
            item.IsDeleted = true;
            preCourseplanlotList.Add(item);
        }
        await _preCourseplanlotRep.UpdateAsync(preCourseplanlotList);
    }

    /// <summary>
    /// 获取排班计划表
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/preCoursePlan/get")]
    public async Task<dynamic> GetPreCoursePlan([FromQuery] GetPlanInput input)
    {
        var device = await _preCourseplanRep.Context.Queryable<PreCourseplan>()
            .WhereIF(!string.IsNullOrEmpty(input.Name), u => u.Name.Contains(input.Name))
            .WhereIF(input.Status != 0, u => u.Status == input.Status)
            .WhereIF(input.BeginDate != null, u => u.StartDate.Date == input.BeginDate.Value.Date)
            .WhereIF(input.EndDate != null, u => u.EndDate.Date == input.EndDate.Value.Date)
            .Where(u => u.IsDeleted == false)
            .Select(u => new
            {
                u.Id,
                u.Name,
                u.Branch_Id,
                u.StartDate,
                u.EndDate,
                u.IsForever,
                u.UpdatedTime,
                u.Status
            })
            .ToPagedListAsync(input.PageNo, input.PageSize);
        return device.XnPagedResult();
    }

    /// <summary>
    /// 根据id查询排班计划
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/preCoursePlan/detail")]
    public async Task<dynamic> PreCoursePlanDetail([FromQuery] PreCoursePlanDetailInput input)
    {
        var preCoursePlan = await _preCourseplanRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        var preCoursePlanlot = await _preCourseplanlotRep
            .Where(u => u.CoursePlanId == input.Id && u.IsDeleted == false)
            .ToListAsync();
        List<CourseplanlotOut> courseplanlotlist = new();
        foreach (var item in preCoursePlanlot)
        {
            var courseplan = item.Adapt<CourseplanlotOut>();
            courseplan.Courses = await GetPreCourseList(item);
            courseplanlotlist.Add(courseplan);
        }
        var output = preCoursePlan.Adapt<PreCoursePlanDetailOutput>();
        output.Courseplanlot = courseplanlotlist;
        return output;
    }

    /// <summary>
    /// 获取课程
    /// </summary>
    /// <param name="item"></param>
    /// <returns></returns>
    private async Task<List<Course>> GetPreCourseList(PreCourseplanlot item)
    {
        var courses = await _preCoursesettingsRep.Context
            .Queryable<PreCoursesettings, PreCourse>((ps, p) => p.CourseSettingsId == ps.Id)
            .Where((ps, p) => ps.TimePlanId == item.PreTimePlanId)
            .Where((ps, p) => ps.IsDeleted == false && p.IsDeleted == false && ps.CourseStatus == 1)
            .Select((ps, p) => new
            {
                ps.StartTime,
                ps.EndTime,
                ps.CourseStatus,
                ps.Number,
                p.Code
            })
            .ToListAsync();
        List<Course> courseslist = new();
        foreach (var item1 in courses)
        {
            var course = item1.Adapt<Course>();
            courseslist.Add(course);
        }

        return courseslist;
    }

    /// <summary>
    /// 获取时段名称
    /// </summary>
    /// <returns></returns>
    [HttpGet("/preCoursePlan/getPreTimeplanName")]
    public async Task<dynamic> GetPreTimeplanName()
    {
        var courses = await _prebookTimeplanRep.Context.Queryable<PrebookTimeplan>()
            .Where(u => u.IsDeleted == false)
            .Where(u => u.Status == 1)
            .Select(u => new
            {
                u.Id,
                u.Name,
            })
            .ToListAsync();
        return courses;
    }

    /// <summary>
    /// 根据时间段id查询课表
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/preCoursesettings/query")]
    public async Task<object> QueryPreCoursesettings([FromQuery] QueryPreCoursesettingsInput input)
    {
        var preTimeplan = await _preCoursesettingsRep.Context
            .Queryable<PreCoursesettings, PreCourse>((ps, p) => p.CourseSettingsId == ps.Id)
            .Where((ps, p) => ps.TimePlanId == input.Id)
            .Where((ps, p) => p.IsDeleted == false)
            .Select((ps, p) => new
            {
                ps.StartTime,
                ps.EndTime,
                ps.CourseStatus,
                ps.Number,
                p.Code
            })
            .ToListAsync();
        return preTimeplan;
    }

    /// <summary>
    /// 修改排班计划
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/preCoursePlan/updatePlan")]
    public async Task UpdatePlan(UpdateCoursePlan input)
    {
        //判断唯一
        if (input.Status == 1) { await Sole(input.Branch_Id); }
        var coursePlan = input.Adapt<PreCourseplan>();
        if (input.IsForever == 1) coursePlan.EndDate = DateTime.Now.AddYears(1000);
        List<PreCourseplanlot> updatePreCourseplanlots = new List<PreCourseplanlot>();
        foreach (var item in input.Courseplanlot)
        {
            var course = item.Adapt<PreCourseplanlot>();
            course.CoursePlanId = coursePlan.Id;
            updatePreCourseplanlots.Add(course);
        }
        await _preCourseplanRep.AsUpdateable(coursePlan)
            .IgnoreColumns(ignoreAllNullColumns: true)
            .Where(u => u.Id == coursePlan.Id)
            .ExecuteCommandAsync();
        await _preCourseplanlotRep.UpdateAsync(updatePreCourseplanlots);

        //删除缓存
        await _redisClient.DelAsync("BranchName", $"PreCourseplan:PreCourseplan_{input.Id}");
        await _redisClient.DeleteKeysByPrefixAsync($"GetLesson:GetLesson_{input.Id}");
    }


    /// <summary>
    /// 设置排课班次各只有一个启用
    /// </summary>
    /// <param name="Branch_Id "></param>
    /// <returns></returns>
    private async Task Sole(long Branch_Id)
    {
        int preCourseplanStatusCount = await _preCourseplanRep.Where(u => u.Status == 1 && u.Branch_Id == Branch_Id).CountAsync();
        if (preCourseplanStatusCount >= 1)
        {
            var preCourseplanStatus = await _preCourseplanRep.FirstOrDefaultAsync(u => u.Status == 1 && u.Branch_Id == Branch_Id);
            preCourseplanStatus.Status = 0;
            await _preCourseplanRep.AsUpdateable(preCourseplanStatus)
                .UpdateColumns(u => new
                {
                    u.Status
                })
                .Where(u => u.Id == preCourseplanStatus.Id).ExecuteCommandAsync();
        }
    }
}
