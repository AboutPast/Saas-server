using FreeRedis;
using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Furion.FriendlyException;
using Magic.Application.Entity.Prebook;
using Magic.Application.Service.Prebook;
using Magic.Application.Service.PreBook.Dto;
using Magic.Core;
using Magic.Core.Service;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Schema;

/// <summary>
/// 预约学车时间管理
/// </summary>
[ApiDescriptionSettings("Application", Name = "PreTimeplan")]
public class PrbookService : IPreTimeplanService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<PrebookTimeplan> _prebookTimeplanRep;  // 预约表仓储
    private readonly SqlSugarRepository<PreCoursesettings> _preCoursesettingsRep;
    private readonly SqlSugarRepository<PreCourse> _preCourseRep;
    private readonly SqlSugarRepository<PreCourseplanlot> _preCourseplanlotRep;
    private readonly IRedisClient _redisClient;

    public PrbookService(SqlSugarRepository<PrebookTimeplan> prebookTimeplanRep,
        SqlSugarRepository<PreCoursesettings> preCoursesettingsRep,
        SqlSugarRepository<PreCourse> preCourseRep,
        SqlSugarRepository<PreCourseplanlot> preCourseplanlotRep,
        IRedisClient redisClient)
    {
        _prebookTimeplanRep = prebookTimeplanRep;
        _preCoursesettingsRep = preCoursesettingsRep;
        _preCourseRep = preCourseRep;
        _preCourseplanlotRep = preCourseplanlotRep;
        _redisClient = redisClient;
    }

    /// <summary>
    /// 添加时间计划
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/preTimeplan/add")]
    public async Task AddPreTimeplan(AddPreTimeplanInput input)
    {
        var prebookTimeplan = input.Adapt<PrebookTimeplan>();
        var isExist = await _prebookTimeplanRep
            .AnyAsync(u => u.Name == prebookTimeplan.Name && u.IsDeleted == false);
        if (isExist) throw Oops.Bah(ErrorCode.A0002);
        prebookTimeplan.Id = Yitter.IdGenerator.YitIdHelper.NextId();
        await AddCourses(input.CourseSettings, prebookTimeplan.Id);
        await _prebookTimeplanRep.InsertAsync(prebookTimeplan);
    }

    /// <summary>
    /// 添加课程
    /// </summary>
    /// <param name="CourseSettings"></param>
    /// <param name="prebookTimeplan_Id"></param>
    /// <returns></returns>
    private async Task AddCourses(List<CourseSetting> CourseSettings, long prebookTimeplan_Id)
    {
        List<PreCourse> insertPreCourse = new List<PreCourse>();
        List<PreCoursesettings> insertpreCoursesettings = new List<PreCoursesettings>();
        foreach (var item in CourseSettings)
        {
            var courseSettings = new CourseSetting()
            {
                StartTime = item.StartTime,
                EndTime = item.EndTime,
                CourseStatus = item.CourseStatus,
                Number = item.Number,
            };
            var add = courseSettings.Adapt<PreCoursesettings>();
            add.Id = Yitter.IdGenerator.YitIdHelper.NextId();
            add.TimePlanId = prebookTimeplan_Id;
            foreach (var preCourse in item.PreCourses)
            {
                var precourse = new PreCourse()
                {
                    CourseSettingsId = add.Id,
                    Code = preCourse.Code,
                    DictCode = preCourse.DictCode,
                };
                insertPreCourse.Add(precourse);
            }
            insertpreCoursesettings.Add(add);
        }
        await _preCourseRep.InsertAsync(insertPreCourse);
        await _preCoursesettingsRep.InsertAsync(insertpreCoursesettings);
    }

    /// <summary>
    /// 删除时间段
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/preTimeplan/delete")]
    public async Task DeletePreTimeplan(DeletePreTimeplanInput input)
    {
        var status = 1;
        var isExist = await _preCourseplanlotRep
            .Where(u => u.IsDeleted == false)
            .AnyAsync(u => u.PreTimePlanId == input.Id && u.Status == status);
        if (isExist) throw Oops.Bah("有排课计划使用次课程设计，禁止删除");
        var prebookTimeplanRep = await _prebookTimeplanRep
            .FirstOrDefaultAsync(u => u.Id == input.Id);
        if (prebookTimeplanRep != null)
        {
            prebookTimeplanRep.IsDeleted = true;
            await _prebookTimeplanRep.AsUpdateable(prebookTimeplanRep).Where(u => u.Id == input.Id).ExecuteCommandAsync();
        }
        else
        {
            throw Oops.Bah("删除失败");
        }
    }

    /// <summary>
    /// 删除课程设计的时间段
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/preCoursesettings/delete")]
    public async Task DeleteCourseSetting(DeleteCourseSettingsInput input)
    {
        var preCoursesetting = await _preCoursesettingsRep
            .FirstOrDefaultAsync(u => u.Id == input.Id);
        if (preCoursesetting != null)
        {
            preCoursesetting.IsDeleted = true;
            await _preCoursesettingsRep.AsUpdateable(preCoursesetting).Where(u => u.Id == input.Id).ExecuteCommandAsync();
        }
    }

    /// <summary>
    /// 获取时间段管理表
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/preTimeplan/get")]
    public async Task<dynamic> GetPreTimeplan([FromQuery] GetPreTimeplanInput input)
    {
        var prebooklist = await _prebookTimeplanRep.Context
            .Queryable<PrebookTimeplan>()
            .Where(u => u.IsDeleted == false)
            .Select(u => new
            {
                u.Id,
                u.Name,
                u.Status,
                u.UpdatedTime,
                u.UpdatedUserId,
                u.UpdatedUserName
            })
            .ToPagedListAsync(input.PageNo, input.PageSize);
        return prebooklist.XnPagedResult();
    }

    /// <summary>
    /// 根据id查询
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/preTimeplan/detail")]
    public async Task<dynamic> PreTimeplanDetail([FromQuery] PreTimeplanDetailInput input)
    {
        var prebookTimeplan = await _prebookTimeplanRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        var preCoursesettingsList = await _preCoursesettingsRep
            .Where(u => u.TimePlanId == input.Id && u.IsDeleted == false)
            .ToListAsync();
        List<UpdateCourseSettings> courseSettingsList = new();
        foreach (var item in preCoursesettingsList)
        {
            UpdateCourseSettings courseSettings = item.Adapt<UpdateCourseSettings>();
            courseSettings.Id = item.Id;
            courseSettings.PreCourses = await GetPreCourse(item);
            courseSettingsList.Add(courseSettings);
        }
        var output = new PreTimeplanDetailOutput()
        {
            Id = prebookTimeplan.Id,
            Name = prebookTimeplan.Name,
            Status = prebookTimeplan.Status,
            CourseSettings = courseSettingsList,
        };
        return output;
    }

    /// <summary>
    /// 获取课程
    /// </summary>
    /// <param name="item"></param>
    /// <returns></returns>
    private async Task<List<Precourse>> GetPreCourse(PreCoursesettings item)
    {
        var precourselist = await _preCourseRep
            .Where(u => u.CourseSettingsId == item.Id && u.IsDeleted == false)
            .ToListAsync();
        List<Precourse> precourses = new();
        foreach (var precourse in precourselist)
        {
            precourses.Add(precourse.Adapt<Precourse>());
        }

        return precourses;
    }

    /// <summary>
    /// 更新时段
    /// 新增时间段，时间段的id设为0
    /// 新增课程，课程的id设为0
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/preTimeplan/update")]
    public async Task UdatePreTimeplan(UpdatePreTimeplanInput input)
    {
        var prebookTimeplan = input.Adapt<PrebookTimeplan>();
        await _prebookTimeplanRep.AsUpdateable(prebookTimeplan)
            .UpdateColumns(u => new
            {
                u.Name,
                u.Status,
                u.UpdatedTime,
                u.UpdatedUserId,
                u.UpdatedUserName
            })
            .Where(u => u.Id == prebookTimeplan.Id).ExecuteCommandAsync();

        var insertCourse = input.CourseSettings.Where(u => u.Id == 0).ToList();
        if (insertCourse.Any())
        {
            List<CourseSetting> courseSettingList = new List<CourseSetting>();
            foreach (var item in insertCourse)
            {
                courseSettingList.Add(item);
                input.CourseSettings.Remove(item);
            }
            await AddCourses(courseSettingList, prebookTimeplan.Id);
        }
        await UpdateCourseSetting(input.CourseSettings, prebookTimeplan.Id);

        //删除缓存
        var CoursePlanIds = await _preCourseplanlotRep.Context.Queryable<PreCourseplanlot>()
            .Where(u => u.PreTimePlanId == prebookTimeplan.Id)
            .Select(u => u.CoursePlanId)
            .ToListAsync();
        foreach (var item in CoursePlanIds)
        {
            await _redisClient.DeleteKeysByPrefixAsync($"GetLesson:GetLesson_{item}");
        }
    }

    /// <summary>
    /// 更新课程设计
    /// </summary>
    /// <param name="updateCourseSettingList"></param>
    /// <param name="prebookplanId"></param>
    /// <returns></returns>
    private async Task UpdateCourseSetting(List<UpdateCourseSettings> updateCourseSettingList, long prebookplanId)
    {
        List<PreCourse> insertPreCourses = new();
        List<PreCourse> deletePreCourses = new();
        List<PreCoursesettings> updatepreCoursesettings = new();

        foreach (var courseSetting in updateCourseSettingList)
        {
            var preCourses = await _preCourseRep.Where(u => u.CourseSettingsId == courseSetting.Id).ToListAsync();

            var updateCourseSetting = courseSetting.Adapt<PreCoursesettings>();
            updateCourseSetting.TimePlanId = prebookplanId;
            updatepreCoursesettings.Add(updateCourseSetting);

            foreach (var newPreCourse in courseSetting.PreCourses)
            {
                if (preCourses.Any(u => u.Id == newPreCourse.Id))
                {
                    preCourses.Remove(preCourses.First(u => u.Id == newPreCourse.Id));
                }
                else
                {
                    var precourse = new PreCourse()
                    {
                        CourseSettingsId = courseSetting.Id,
                        Code = newPreCourse.Code,
                        DictCode = newPreCourse.DictCode,
                    };
                    insertPreCourses.Add(precourse);
                }
            }
            if (preCourses.Any())
            {
                foreach (var preCourse in preCourses)
                {
                    preCourse.IsDeleted = true;
                    deletePreCourses.Add(preCourse);
                }
            }
        }
        if (insertPreCourses.Any()) await _preCourseRep.InsertAsync(insertPreCourses);
        if (deletePreCourses.Any()) await _preCourseRep.UpdateAsync(deletePreCourses);
        if (updatepreCoursesettings.Any()) await _preCoursesettingsRep.UpdateAsync(updatepreCoursesettings);
    }

    /// <summary>
    /// 更新状态
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/preTimeplan/updateStatus")]
    public async Task UpdateStatus(UpdateTimeplanStatusInput input)
    {
        var prebookplan = input.Adapt<PrebookTimeplan>();
        await _prebookTimeplanRep.AsUpdateable(prebookplan)
            .UpdateColumns(u => new
            {
                u.Status
            })
            .Where(u => u.Id == input.Id).ExecuteCommandAsync();
    }

}

