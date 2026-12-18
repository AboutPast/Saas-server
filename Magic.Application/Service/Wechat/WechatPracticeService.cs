using FreeRedis;
using Magic.Application.Entity.Prebook;
using Magic.Application.Service.Prebook;
using Magic.Application.Service.Wechat;
using Magic.Application.Service.Wechat.Dto;
using Microsoft.AspNetCore.Authorization;
using System.Data;
using Extensions = Magic.Core.Extensions;

/// <summary>
/// 练车管理
/// </summary>
[ApiDescriptionSettings("MiniProgram", Name = "WechatPractice")]
[AllowAnonymous]
public class WechatPracticeService : IWechatPracticeService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<PreAppointment> _preAppointmentRep;
    private readonly SqlSugarRepository<PreCourseplan> _preCourseplanRep;
    private readonly SqlSugarRepository<PreCourseplanlot> _preCourseplanlotRep;
    private readonly SqlSugarRepository<PreCoursesettings> _preCoursesettingsRep;
    private readonly SqlSugarRepository<PreRules> _preRulesRep;
    private readonly SqlSugarRepository<CancellationAppointment> _cancellationAppointmentRep;
    private readonly SqlSugarRepository<PreCourse> _preCourseRep;
    private readonly IPreRulesService _preRulesService;
    private readonly IRedisClient _redisClient;
    private static readonly object lockObject = new();

    public WechatPracticeService(SqlSugarRepository<PreAppointment> preAppointmentRep,
        SqlSugarRepository<PreCourseplan> preCourseplanRep,
        SqlSugarRepository<PreCourseplanlot> preCourseplanlotRep,
        SqlSugarRepository<PreCoursesettings> preCoursesettings,
        SqlSugarRepository<PreRules> preRules,
        SqlSugarRepository<CancellationAppointment> cancellationAppointmentRep,
        SqlSugarRepository<PreCourse> preCourseRep,
        IRedisClient redisClient,
        IPreRulesService preRulesService)
    {
        _preAppointmentRep = preAppointmentRep;
        _preCourseplanRep = preCourseplanRep;
        _preCourseplanlotRep = preCourseplanlotRep;
        _preCoursesettingsRep = preCoursesettings;
        _preRulesRep = preRules;
        _cancellationAppointmentRep = cancellationAppointmentRep;
        _preCourseRep = preCourseRep;
        _redisClient = redisClient;
        _preRulesService = preRulesService;
    }

    /// <summary>
    /// 添加练车预约
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("addWechatPractice")]
    public async Task AddWechatPractice(AddWechatPracticeInput input)
    {
        //get 缓存
        //throw（课程人数已满）
        var isExist = await _preAppointmentRep
            .Where(u => u.Status == (int)PickupEnum.Booking || u.Status == (int)PickupEnum.Finish)
            .AnyAsync(u => u.Student_Id == input.Student_Id && u.AppointmentDate.Date == input.AppointmentDate.Date
            && u.CourseSettings_Id == input.CourseSettings_Id && u.Course_Id == input.Course_Id);
        if (isExist) throw Oops.Bah("您已预约过该时段");

        var coursecount = 0; //已约人数
        var preCoursesettings = await _preCoursesettingsRep.Context.Queryable<PreCoursesettings>()
            .Where(u => u.TimePlanId == input.TimePlanId && u.IsDeleted == false)
            .Select(u => new { u.Id, u.Number, u.StartTime })
            .ToListAsync();
        var preCoursesetting = preCoursesettings.FirstOrDefault(u => u.Id == input.CourseSettings_Id) ?? throw Oops.Bah("数据错误，请刷新重试");

        //练车预约校验
        var enrollmentinput = input.Adapt<InspectionCourseEnrollmentInput>();
        enrollmentinput.StartTime = preCoursesetting.StartTime;
        await InspectionCourseEnrollment(enrollmentinput);

        lock (lockObject)
        {
            coursecount = _preAppointmentRep.Context.Queryable<PreAppointment>()
                .Where(u => u.Status == (int)PickupEnum.Booking || u.Status == (int)PickupEnum.Finish)
                .Where(u => u.AppointmentDate.Date == input.AppointmentDate.Date && u.CourseSettings_Id == input.CourseSettings_Id && u.Course_Id == input.Course_Id)
                .ClearFilter().Count();
            if (coursecount >= preCoursesetting.Number)
            {
                //set缓存
                throw Oops.Bah("课程人数已满");
            }
            else
            {
                var shiftAppointmentRecord = input.Adapt<PreAppointment>();
                shiftAppointmentRecord.Status = 1;
                _preAppointmentRep.Insert(shiftAppointmentRecord);
            }
        }
    }

    /// <summary>
    /// 练车预约校验
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    private async Task InspectionCourseEnrollment(InspectionCourseEnrollmentInput input)
    {
        var rulesLimit = await RulesLimited(input.Student_Id);
        var appointmentCount = await _preAppointmentRep.Context.Queryable<PreAppointment>()
            .Where(u => u.AppointmentDate.Date == input.AppointmentDate.Date && u.Student_Id == input.Student_Id)
            .Where(u => u.Status == (int)PickupEnum.Booking || u.Status == (int)PickupEnum.Finish)
            .ClearFilter()
            .CountAsync();
        if (appointmentCount >= rulesLimit.DayAppointmentNumber) throw Oops.Bah("当天预约已达到限定次数，可取消后重新预约");
        //var courseTime = await _preCoursesettingsRep.FirstOrDefaultAsync(u => u.Id == input.CourseSettings_Id);
        if (input.AppointmentDate > DateTime.Now.Date.AddDays(rulesLimit.CanAppointmentDate) || input.AppointmentDate < DateTime.Now.Date)
        {
            throw Oops.Bah($"请选择预约{rulesLimit.CanAppointmentDate}天内的课程");
        }
        var courseDateTime = Convert.ToDateTime(input.AppointmentDate.Date).Add(input.StartTime.TimeOfDay);
        if (courseDateTime < DateTime.Now.AddHours(rulesLimit.CanAppointmentTime))
        {
            throw Oops.Bah($"请提前{rulesLimit.CanAppointmentTime}小时预约");
        }

        if (rulesLimit.Limits.Count > 0 && rulesLimit.Limits.Count >= rulesLimit.NoShowNumber)
        {
            var earliestAllowedDate = rulesLimit.Limits[0].AppointmentDate.AddDays(rulesLimit.DisabledNumber);
            if (earliestAllowedDate >= input.AppointmentDate.Date)
            {
                var errorMessage = $"您爽约次数已超过{rulesLimit.NoShowNumber}次，请您于{earliestAllowedDate.ToLongDateString()}后再预约";
                throw Oops.Bah(errorMessage);
            }
        }

    }

    /// <summary>
    /// 获取分店Id和名称
    /// </summary>
    /// <returns></returns>
    [HttpGet("getWechatBranchName")]
    public async Task<dynamic> GetWechatBranchName()
    {
        var GetWechatBranchNameOutput = await _redisClient.GetAsync<List<GetWechatBranchNameOutput>>("BranchName");
        if (GetWechatBranchNameOutput == null)
        {
            var status = 1;
            GetWechatBranchNameOutput = await _preCourseplanRep.Context.Queryable<PreCourseplan, SysOrg>((p, s) => s.Id == p.Branch_Id)
                .Where((p, s) => p.Status == status && p.IsDeleted == false)
                .Select((p, s) => new GetWechatBranchNameOutput
                {
                    CourseplanId = p.Id,
                    BranchId = s.Id,
                    Name = s.Name
                })
                .ClearFilter()
                .ToListAsync();
            await _redisClient.SetAsync("BranchName", GetWechatBranchNameOutput, CommonConst.CacheDay30);
        }
        return GetWechatBranchNameOutput;
    }

    /// <summary>
    /// 获取排课计划
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("getWPreCourseplan")]
    public async Task<GetWPreCourseplanOutput> GetWPreCourseplan([FromQuery] GetWPreCourseplanInput input)
    {
        var key = $"PreCourseplan:PreCourseplan_{input.CourseplanId}";
        var isExist = await _redisClient.ExistsAsync(key);
        if (isExist) return await _redisClient.GetAsync<GetWPreCourseplanOutput>(key);
        var preCourseplan = await _preCourseplanRep.Where(u => u.Id == input.CourseplanId)
            .Where(u => u.IsDeleted == false)
            .Select(u => new
            {
                u.StartDate,
                u.EndDate,
            })
            .FirstAsync();
        var getWPreCourseplanOutput = await GetDateInterval(preCourseplan.StartDate, preCourseplan.EndDate);
        await _redisClient.SetAsync(key, getWPreCourseplanOutput, Extensions.GetCurDay().lastTime.Subtract(DateTime.Now));
        return getWPreCourseplanOutput;
    }

    /// <summary>
    /// 获取日期区间
    /// </summary>
    /// <param name="StartDate"></param>
    /// <param name="EndDate"></param>
    /// <returns></returns>
    private async Task<GetWPreCourseplanOutput> GetDateInterval(DateTime StartDate, DateTime EndDate)
    {
        var Output = new GetWPreCourseplanOutput();
        var rulesLimit = await _preRulesService.GetPreRules();
        var startDateTemp = StartDate.Date >= DateTime.Today ? StartDate : DateTime.Today;
        DateTime maxEndDate = startDateTemp.Date.AddDays(rulesLimit.CanAppointmentDate + rulesLimit.OpeningDate / 24);
        Output.StartDate = startDateTemp.ToString(CommonConst.DateFormat);
        Output.EndDate = (maxEndDate >= EndDate.Date ? EndDate : maxEndDate).ToString(CommonConst.DateFormat);
        return Output;
    }

    /// <summary>
    /// 获取练车时间
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("getWCourseTime")]
    [Obsolete]
    public async Task<dynamic> GetWCourseTime([FromQuery] GetWCourseTimeInput input)
    {
        var status = 1;
        var timePlanId = await GetTimePlanId(input.CourseplanId, input.AppointmentDate, status);
        var courses = await _preCoursesettingsRep.Context.Queryable<PreCoursesettings>()
            .Where(u => u.TimePlanId == timePlanId && u.IsDeleted == false)
            .Where(u => u.CourseStatus == status)
            .Select(u => new
            {
                u.Id,
                StartTime = u.StartTime.ToString("HH:mm"),
                EndTime = u.EndTime.ToString("HH:mm"),
                u.TimePlanId,
            })
            .ClearFilter()
            .ToListAsync();
        return courses.GroupBy(d => new { d.StartTime, d.EndTime }).Select(d => d.FirstOrDefault()).ToList();
    }

    /// <summary>
    /// 获取时间计划Id
    /// </summary>
    /// <param name="CourseplanId"></param>
    /// <param name="AppointmentDate"></param>
    /// <param name="status"></param>
    /// <returns></returns>
    private async Task<long> GetTimePlanId(long CourseplanId, DateTime AppointmentDate, int status)
    {
        var week = AppointmentDate.ToString("ddd");
        var DateInterval = await GetWPreCourseplan(new GetWPreCourseplanInput { CourseplanId = CourseplanId });
        if (Convert.ToDateTime(DateInterval.StartDate) > AppointmentDate.Date || Convert.ToDateTime(DateInterval.EndDate) <= AppointmentDate.Date) throw Oops.Bah("无排课计划");
        var timePlan = await _preCourseplanlotRep.Context.Queryable<PreCourseplanlot>()
            .Where(u => u.CoursePlanId == CourseplanId && u.Week == week && u.Status == status)
            .Where(u => u.IsDeleted == false)
            .Select(u => u.PreTimePlanId)
            .ClearFilter()
            .FirstAsync();
        return timePlan;
    }

    /// <summary>
    /// 获取练车课程
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("getWeChatCourse")]
    [Obsolete]
    public async Task<dynamic> GetWeChatCourse(GetWeChatCourseInput input)
    {
        var courses = await _preCoursesettingsRep.Context
            .Queryable<PreCoursesettings, PreCourse, SysDictType, SysDictData>((pc, p, s, sd) => p.CourseSettingsId == pc.Id)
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
                .Where(u => u.CourseSettings_Id == pc.Id && u.Course_Id == p.Id && u.AppointmentDate == input.AppointmentDate)
                .Count(),
            })
            .ClearFilter()
            .ToListAsync();
        return courses;
    }

    /// <summary>
    /// 获取所选日期课程
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("Getlesson")]
    public async Task<dynamic> GetLesson(GetLessonInput input)
    {
        var key = $"GetLesson:GetLesson_{input.CourseplanId}_{input.AppointmentDate.ToShortDateString()}";
        var isExist = await _redisClient.ExistsAsync(key);
        if (isExist) return await _redisClient.GetAsync<GetLessonOutput>(key);
        var status = 1;
        var timePlanId = await GetTimePlanId(input.CourseplanId, input.AppointmentDate, status);
        var courses = await _preCoursesettingsRep.Context
            .Queryable<PreCoursesettings, PreCourse, SysDictType, SysDictData>((pc, p, s, sd) => p.CourseSettingsId == pc.Id)
            .Where((pc, p, s, sd) => s.Code == p.DictCode && sd.TypeId == s.Id && sd.Code == p.Code.ToString())
            .Where((pc, p, s, sd) => pc.TimePlanId == timePlanId && pc.CourseStatus == status)
            .Where((pc, p, s, sd) => pc.IsDeleted == false && p.IsDeleted == false)
            .Distinct()
            .Select((pc, p, s, sd) => new CoursesList
            {
                Value = sd.Value,
                Code = sd.Code,
            })
            .ToListAsync();
        var lesson = new GetLessonOutput { PreTimePlanId = timePlanId, Courses = courses };
        await _redisClient.SetAsync(key, lesson, Extensions.GetCurDay(input.AppointmentDate).lastTime.Subtract(DateTime.Now));
        return lesson;
    }

    /// <summary>
    /// 获取课程时间
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("GetLessonTime")]
    public async Task<dynamic> GetLessonTime(GetlessonTimeInput input)
    {
        var lessonTime = await _preCourseRep.Context.Queryable<PreCourse>()
            .InnerJoin<PreCoursesettings>((pc, ps) => ps.Id == pc.CourseSettingsId)
            .Where((pc, ps) => pc.Code == input.Code && ps.TimePlanId == input.TimePlanId)
            .Where((pc, ps) => pc.IsDeleted == false && ps.IsDeleted == false && ps.CourseStatus == 1)
            .Select((pc, ps) => new
            {
                ps.StartTime,
                ps.EndTime,
                CourseSettingsId = ps.Id,
                CourseId = pc.Id,
                remainder = ps.Number - SqlFunc.Subqueryable<PreAppointment>()
                    .Where(u => u.Status == (int)PickupEnum.Booking || u.Status == (int)PickupEnum.Finish)
                    .Where(u => u.CourseSettings_Id == ps.Id && u.Course_Id == pc.Id && u.AppointmentDate.Date == input.AppointmentDate.Date)
                    .Count(),
            })
            .ToListAsync();

        List<GetlessonTimeOutput> outputs = new List<GetlessonTimeOutput>();

        var preRules = await _preRulesService.GetPreRules();

        var appointmentDateTime = DateTime.Now.AddDays(preRules.CanAppointmentDate - 1 + preRules.OpeningDate / 24).AddHours(preRules.OpeningDate % 24);

        var courseDate = Convert.ToDateTime(input.AppointmentDate.Date);
        foreach (var item in lessonTime)
        {
            var courseDateTime = courseDate.Add(item.StartTime.TimeOfDay);
            var output = new GetlessonTimeOutput()
            {
                StartTime = item.StartTime.ToString("HH:mm"),
                EndTime = item.EndTime.ToString("HH:mm"),
                CourseId = item.CourseId,
                CourseSettingsId = item.CourseSettingsId,
                Remainder = Math.Max(item.remainder, 0),
                IsEnable = !(courseDateTime > appointmentDateTime)
            };
            outputs.Add(output);
        }

        return outputs;
    }

    /// <summary>
    /// 获取练车预约规则
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("wechatGetPreRules")]
    public async Task<RulesOutput> WechatGetPreRules([FromQuery] WechatGetPreRulesInput input)
    {
 /*       var key = $"StudentPreRules:StudentPreRules_{input.Student_Id}";
        var isExist = await _redisClient.ExistsAsync(key);
        if (isExist) return await _redisClient.GetAsync<RulesOutput>(key);*/
        var rulesLimit = await RulesLimited(input.Student_Id);
        var output = rulesLimit.Adapt<RulesOutput>();
        List<long> updateList = new();
        if (rulesLimit.Limits is null || !rulesLimit.Limits.Any()) return output;
        if (rulesLimit.Limits.Count < rulesLimit.NoShowNumber) return output;
        if (rulesLimit.Limits[0].AppointmentDate.AddDays(rulesLimit.DisabledNumber) < DateTime.Now.Date)
        {
            foreach (var item in rulesLimit.Limits)
            {
                updateList.Add(item.Id);
                /*                    await _preAppointmentRep.AsUpdateable(new PreAppointment() { IsLimited = 0 })
                                        .UpdateColumns(u => new
                                        {
                                            u.IsLimited,
                                            u.UpdatedTime,
                                            u.UpdatedUserId,
                                            u.UpdatedUserName
                                        })
                                        .Where(u => u.Id == item.Id).ExecuteCommandAsync();*/
            }
            await _preAppointmentRep.AsUpdateable(new PreAppointment() { IsLimited = 0 })
                    .UpdateColumns(u => new
                    {
                        u.IsLimited,
                        u.UpdatedTime,
                        u.UpdatedUserId,
                        u.UpdatedUserName
                    })
                    .Where(u => updateList.Contains(u.Id)).ExecuteCommandAsync();
            await _redisClient.DelAsync($"StudentPreRules:StudentPreRules_{input.Student_Id}");
        }
        else if (rulesLimit.DisabledNumber != 0)
        {
            output.DisabledDateStart = rulesLimit.Limits[0].AppointmentDate.ToString(CommonConst.DateFormat);
            output.DisabledDateEnd = rulesLimit.Limits[0].AppointmentDate.AddDays(rulesLimit.DisabledNumber).ToString(CommonConst.DateFormat);
        }
        //await _redisClient.SetAsync(key, output, Extensions.GetCurDay().lastTime.Subtract(DateTime.Now));
        return output;
    }

    /// <summary>
    /// 取消练车预约
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("wechatUpdatePreStatus")]
    public async Task WechatUpdatePreStatus(WechatUpdatePreStatusInput input)
    {
        var isExist = await _preAppointmentRep
            .AnyAsync(u => u.Id == input.Id && u.Status == (int)PickupEnum.Booking);
        if (!isExist) throw Oops.Bah("禁止修改");
        var preAppointment = await _preAppointmentRep.Context.Queryable<PreAppointment, PreCoursesettings>((pa, pc) => pc.Id == pa.CourseSettings_Id)
            .Where((pa, pc) => pa.Id == input.Id)
            .Select((pa, pc) => new
            {
                pa.AppointmentDate,
                pc.StartTime,
                pa.CourseSettings_Id,
                pa.Course_Id
            })
            .ClearFilter()
            .FirstAsync();
        var preRule = await _preRulesService.GetPreRules(); ;
        var courseDateTime = Convert.ToDateTime(preAppointment.AppointmentDate.Date).Add(preAppointment.StartTime.TimeOfDay);
        if (courseDateTime < DateTime.Now.AddHours(preRule.CancelAppointmentTime))
        {
            throw Oops.Bah("请提前" + preRule.CancelAppointmentTime + "小时取消预约");
        }
        var preappointment = input.Adapt<PreAppointment>();
        preappointment.Status = 0;
        var cancellation = new CancellationAppointment()
        {
            AppointmentId = input.Id,
            Cause = input.Cause
        };
        await _cancellationAppointmentRep.InsertAsync(cancellation);
        await _preAppointmentRep.AsUpdateable(preappointment)
           .UpdateColumns(u => u.Status)
           .Where(u => u.Id == input.Id)
           .ExecuteCommandAsync();
        //删除缓存
    }

    /// <summary>
    /// 获取取消详情
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("wechatCancellationdDetails")]
    public async Task<dynamic> WechatCancellationdDetails([FromQuery] WechatDetailInput input)
    {
        var cause = await _preAppointmentRep.Context
            .Queryable<PreAppointment, CancellationAppointment>((pa, ca) => ca.AppointmentId == pa.Id)
            .Where((pa, ca) => pa.Id == input.Id)
            .Select((pa, ca) => new
            {
                ca.Cause,
            })
            .ClearFilter()
            .FirstAsync();
        var detail = await Detail(input);
        var canceldetail = detail.Adapt<WechatCancelPractice>();
        if (cause != null) canceldetail.Cause = cause.Cause;
        return canceldetail;
    }

    /// <summary>
    /// 获取练车预约列表
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("wechatPracticeRecord")]
    public async Task<dynamic> WechatPracticeRecord([FromQuery] WechatPracticeRecordInput input)
    {
        var record = await _preAppointmentRep.Context.Queryable<PreAppointment, PreCoursesettings>((pa, pc) => pc.Id == pa.CourseSettings_Id)
            .WhereIF(input.Status == 0, (pa, pc) => pa.Status != 1)
            .WhereIF(input.Status == 1, (pa, pc) => pa.Status == 1)
            .OrderByIF(input.Status == 0, (pa, pc) => pa.AppointmentDate, OrderByType.Desc)
            .OrderByIF(input.Status == 1, (pa, pc) => pa.AppointmentDate, OrderByType.Asc)
            .Where((pa, pc) => pa.Student_Id == input.Id)
            .Select((pa, pc) => new
            {
                pa.Id,
                AppointmentDate = pa.AppointmentDate.ToString(CommonConst.DateFormat),
                StartTime = pc.StartTime.ToString("HH:mm"),
                EndTime = pc.EndTime.ToString("HH:mm"),
                pa.Status
            })
            .ClearFilter()
            .ToPagedListAsync(input.PageNo, input.PageSize);
        return record.XnPagedResult();
    }

    /// <summary>
    /// 获取预约详细
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("wechatPracticeDetail")]
    public async Task<dynamic> WechatPracticeDetail([FromQuery] WechatDetailInput input)
    {
        return await Detail(input);
    }

    /// <summary>
    /// 获取预约信息
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    private async Task<WechatPracticeDetail> Detail(WechatDetailInput input)
    {
        var preAppointment = await _preAppointmentRep.Context
            .Queryable<PreAppointment, PreRules>((pa, pr) => pa.Id == input.Id)
            .LeftJoin<PreCoursesettings>((pa, pr, pc) => pc.Id == pa.CourseSettings_Id)
            .LeftJoin<Student>((pa, pr, pc, s) => s.Id == pa.Student_Id)
            .Select((pa, pr, pc, s) => new
            {
                pa.CoursePlan_Id,
                pa.Course_Id,
                AppointmentDate = pa.AppointmentDate.ToString(CommonConst.DateFormat),
                StartTime = pc.StartTime.ToString("HH:mm"),
                EndTime = pc.EndTime.ToString("HH:mm"),
                s.Phone,
                s.Name,
                pr.CancelAppointmentTime
            })
            .ClearFilter()
            .FirstAsync();
        WechatPracticeDetail wechatPracticeDetail = new WechatPracticeDetail()
        {
            AppointmentDate = preAppointment.AppointmentDate,
            StartTime = preAppointment.StartTime,
            EndTime = preAppointment.EndTime,
            Phone = preAppointment.Phone,
            Name = preAppointment.Name,
            CancelAppointmentTime = preAppointment.CancelAppointmentTime,
        };
        if (preAppointment.CoursePlan_Id != 0 && preAppointment.Course_Id != 0)
        {
            var branchCourse = await _preCourseplanRep.Context
                .Queryable<PreCourseplan, SysOrg, PreCourse, SysDictType, SysDictData>((pc, so, p, sd, s) => pc.Id == preAppointment.CoursePlan_Id
                && so.Id == pc.Branch_Id && p.Id == preAppointment.Course_Id)
                .Where((pc, so, p, sd, s) => sd.Code == p.DictCode && s.TypeId == sd.Id && s.Code == p.Code.ToString())
                .Select((pc, so, p, sd, s) => new
                {
                    so.Name,
                    s.Value,
                    so.Address
                })
                .ClearFilter()
                .FirstAsync();
            if (branchCourse != null)
            {
                wechatPracticeDetail.TrainingLocation = branchCourse.Address;
                wechatPracticeDetail.Branch = branchCourse.Name;
                wechatPracticeDetail.Course = branchCourse.Value;
            }
        }
        return wechatPracticeDetail;
    }

    /// <summary>
    /// 练车签到
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("wechatPracticeSignin")]
    public async Task WechatPracticeSignin([FromQuery] WechatDetailInput input)
    {
        var Record = await _preAppointmentRep
            .FirstOrDefaultAsync(u => u.Id == input.Id);
        if (Record.Status != (int)PickupEnum.Booking) throw Oops.Bah("禁止修改");
        if (Record.AppointmentDate.Date != DateTime.Now.Date) throw Oops.Bah($"请于{Record.AppointmentDate.ToLongDateString()}签到");
        var status = (int)PickupEnum.Finish;
        PreAppointment preAppointment = new PreAppointment()
        {
            Status = status,
        };
        var num = await _preAppointmentRep.AsUpdateable(preAppointment)
            .UpdateColumns(u => new
            {
                u.Status,
            })
            .Where(u => u.Id == input.Id)
            .ExecuteCommandAsync();
        if (num == 0) throw Oops.Bah("签到失败");
    }






    /// <summary>
    /// 规则查询和爽约查询
    /// </summary>
    /// <param name="Student_Id"></param>
    /// <returns></returns>
    private async Task<RulesLimitOutput> RulesLimited(long Student_Id)
    {
        var key = $"StudentPreRules:StudentPreRules_{Student_Id}";
        var isExist = await _redisClient.ExistsAsync(key);
        if (isExist) return await _redisClient.GetAsync<RulesLimitOutput>(key);
        var preRules = await _preRulesService.GetPreRules();
        var output = preRules.Adapt<RulesLimitOutput>();
        if (Student_Id != 0)
        {
            var Limited = await _preAppointmentRep.Where(u => u.Status == (int)PickupEnum.NoShow && u.Student_Id == Student_Id && u.IsLimited == 1)
                .OrderByDescending(u => u.AppointmentDate)
                .Select(u => new Limit
                {
                    Id = u.Id,
                    AppointmentDate = u.AppointmentDate
                })
                .ToListAsync();
            output.Limits = Limited;
        }
        await _redisClient.SetAsync(key, output, Extensions.GetCurDay().lastTime.Subtract(DateTime.Now));
        return output;
    }
}