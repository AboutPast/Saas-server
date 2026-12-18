using FreeRedis;
using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Furion.FriendlyException;
using Magic.Application;
using Magic.Application.Entity;
using Magic.Application.Entity.BusManagement;
using Magic.Application.Entity.Prebook;
using Magic.Application.Entity.ShiftManagement;
using Magic.Application.Entity.Student;
using Magic.Application.Enum;
using Magic.Application.Service.Exam.Dto;
using Magic.Application.Service.Prebook;
using Magic.Application.Service.ShiftManagement.Dto;
using Magic.Application.Service.Wechat;
using Magic.Application.Service.Wechat.Dto;
using Magic.Core;
using Magic.Core.Entity;
using Magic.Core.Service;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Models;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Extensions = Magic.Core.Extensions;

/// <summary>
/// 首页 
/// </summary>
[ApiDescriptionSettings("MiniProgram", Name = "Homepage")]
[AllowAnonymous]

public class HomepageService : IHomepageService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<Student> _studentRep;
    private readonly SqlSugarRepository<ShiftSchedulingRecords> _shiftSchedulingRecordsRep;
    private readonly SqlSugarRepository<ShiftAppointmentRecords> _shiftAppointmentRecordsRep;
    private readonly SqlSugarRepository<StudentAllocate> _studentAllocateRep;
    private readonly SqlSugarRepository<BusSchedulingRecords> _busSchedulingRecordsRep;
    private readonly SqlSugarRepository<PreAppointment> _preAppointmentRep;
    private readonly SqlSugarRepository<BusAppointmentRecords> _busAppointmentRecordsRep;
    private readonly SqlSugarRepository<Exam> _examRep;
    private readonly SqlSugarRepository<SysOauthUser> _sysOauthUserRep;
    private readonly SqlSugarRepository<SysConfig> _sysConfigRep;
    private readonly IRedisClient _redisClient;

    public HomepageService(SqlSugarRepository<Student> studentRep,
        SqlSugarRepository<ShiftSchedulingRecords> shiftSchedulingRecordsRep,
        SqlSugarRepository<ShiftAppointmentRecords> shiftAppointmentRecordsRep,
        SqlSugarRepository<StudentAllocate> studentAllocateRep,
        SqlSugarRepository<BusSchedulingRecords> busSchedulingRecordsRep,
        SqlSugarRepository<PreAppointment> preAppointmentRep,
        SqlSugarRepository<BusAppointmentRecords> busAppointmentRecordsRep,
        SqlSugarRepository<Exam> examRep,
        SqlSugarRepository<SysOauthUser> sysOauthUserRep,
        SqlSugarRepository<SysConfig> sysConfigRep,
        IRedisClient redisClient
        )
    {
        _studentRep = studentRep;
        _shiftSchedulingRecordsRep = shiftSchedulingRecordsRep;
        _shiftAppointmentRecordsRep = shiftAppointmentRecordsRep;
        _studentAllocateRep = studentAllocateRep;
        _busSchedulingRecordsRep = busSchedulingRecordsRep;
        _preAppointmentRep = preAppointmentRep;
        _busAppointmentRecordsRep = busAppointmentRecordsRep;
        _examRep = examRep;
        _sysOauthUserRep = sysOauthUserRep;
        _sysConfigRep = sysConfigRep;
        _redisClient = redisClient;
    }

    /// <summary>
    /// 今日代办
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("getProcessed")]
    public async Task<dynamic> GetProcessed([FromQuery] GetProcessedInput input)
    {
        var status = (int)PickupEnum.Booking;
        // 1代表学生，2代表教练
        if (input.UserType == 1)
        {
            //教练车接送记录
            var shiftRecords = await _shiftAppointmentRecordsRep.Context.Queryable<ShiftAppointmentRecords, ShiftStreetTown, ShiftSite>(
                (sa, st, ss) => sa.Student_Id == input.Id && sa.AppointmentDate.Date == DateTime.Now.Date && sa.Status == status)
                .Where((sa, st, ss) => st.Id == sa.StreetTown_Id && ss.Id == sa.Site_Id)
                .Select((sa, st, ss) => new PickUp
                {
                    Id = sa.Id,
                    AppointmentDate = sa.AppointmentDate.ToString(CommonConst.DateFormat),
                    StartTime = sa.AppointmentTime.ToString("HH:mm"),
                    PickupLocation = st.Name + ss.Name + sa.PickupLocation
                })
                .ClearFilter()
                .ToListAsync();
            //接送车接送记录
            var busRecords = await _busAppointmentRecordsRep.Context.Queryable<BusAppointmentRecords, BusStops>((ba, bs) => bs.Id == ba.Stop_Id)
                .Where((ba, bs) => ba.Student_Id == input.Id && ba.BusAppointmentDate.Date == DateTime.Now.Date && ba.Status == status)
                .Select((ba, bs) => new PickUp
                {
                    Id = ba.Id,
                    AppointmentDate = ba.BusAppointmentDate.ToString(CommonConst.DateFormat),
                    StartTime = bs.StopTime.ToString("HH:mm"),
                    PickupLocation = bs.Stop
                })
                .ClearFilter()
                .ToListAsync();
            //练车记录
            var practiceCar = await _preAppointmentRep.Context.Queryable<PreAppointment, PreCoursesettings, PreCourseplan, SysOrg>(
                (pa, pc, p, s) => pc.Id == pa.CourseSettings_Id && pc.Id == pa.CourseSettings_Id)
                .Where((pa, pc, p, s) => p.Id == pa.CoursePlan_Id && s.Id == p.Branch_Id)
                .Where((pa, pc, p, s) => pa.Student_Id == input.Id && pa.AppointmentDate.Date == DateTime.Now.Date && pa.Status == status)
                .Select((pa, pc, p, s) => new PracticeCar
                {
                    Id = pa.Id,
                    AppointmentDate = pa.AppointmentDate.ToString(CommonConst.DateFormat),
                    StartTime = pc.StartTime.ToString("HH:mm"),
                    EndTime = pc.EndTime.ToString("HH:mm"),
                    PracticeLocation = s.Name
                })
                .ClearFilter()
                .ToListAsync();
            var processdeOutput = new ProcessedOutput()
            {
                PracticeCars = practiceCar,
                ShiftPickUp = shiftRecords,
                BusPickUp = busRecords
            };
            return processdeOutput;
        }
        if (input.UserType == 2)
        {
            List<ShiftRecords> shiftRecords = await GetShiftRecord(input);
            //接送车记录
            List<BusRecords> busRecords = await GetBusRecord(input, status);
            var processdeOutput = new ProcessedOutput()
            {
                ShiftRecords = shiftRecords.OrderBy(u => u.AppointmentDate).ThenBy(u => u.StartTime).ToList(),
                BusRecords = busRecords.OrderBy(u => u.AppointmentDate).ThenBy(u => u.StartTime).ToList(),
            };
            return processdeOutput;
        }
        return Oops.Bah(ErrorCode.D1011);
    }

    /// <summary>
    /// 获取大巴记录
    /// </summary>
    /// <param name="input"></param>
    /// <param name="status"></param>
    /// <returns></returns>
    private async Task<List<BusRecords>> GetBusRecord(GetProcessedInput input, int status)
    {
        var busRecordList = await _busSchedulingRecordsRep.Context
            .Queryable<BusSchedulingRecords, BusRoutes, CarInfo>((bs, br, c) => bs.Coach_Id == input.Id && bs.Status == status)
            .Where((bs, br, c) => br.Id == bs.Routes_Id && c.Id == bs.Car_Id)
            .Select((bs, br, c) => new
            {
                Id = bs.Id,
                RouteName = br.RouteName,
                AppointmentDate = DateTime.Now.ToString(CommonConst.DateFormat),
                StartTime = br.StartTime.ToString("HH:mm"),
                EndTime = br.EndTime.ToString("HH:mm"),
                BusType = br.BusType,
                CarNumber = c.CarNumber,
            })
            .ClearFilter()
            .ToListAsync();
        List<BusRecords> busRecords = new List<BusRecords>();
        foreach (var busRecord in busRecordList)
        {
            var PeopleNumber = await _busAppointmentRecordsRep.Context
                .Queryable<BusAppointmentRecords>()
                .Where(u => u.BusAppointmentDate.Date == DateTime.Now.Date && u.BusScheduling_Id == busRecord.Id)
                .ClearFilter()
                .CountAsync();
            if (PeopleNumber == 0) continue;
            var busrecord = busRecord.Adapt<BusRecords>();
            busrecord.PeopleNumber = PeopleNumber;
            busRecords.Add(busrecord);
        }
        return busRecords;
    }

    /// <summary>
    /// 获取日常接送记录
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    private async Task<List<ShiftRecords>> GetShiftRecord(GetProcessedInput input)
    {
        var shiftScheduling = await _shiftSchedulingRecordsRep.Context.Queryable<ShiftSchedulingRecords, CarInfo>((ss, c) => c.Id == ss.Car_Id)
            .Where((ss, c) => ss.Coach_Id == input.Id)
            .Select((ss, c) => new ShiftScheduling
            {
                Id = ss.Id,
                CarNumber = c.CarNumber
            })
            .ClearFilter()
            .FirstAsync();
        if (shiftScheduling == null) return new List<ShiftRecords>();
        var shiftApps = await _shiftAppointmentRecordsRep.Context.Queryable<ShiftAppointmentRecords>()
            .Where(u => u.Records_Id == shiftScheduling.Id && u.AppointmentDate.Date == DateTime.Now.Date)
            .Select(u => new ShiftApps
            {
                StartTime = u.AppointmentTime,
                EndTime = u.AppointmentTime,
                TransferType = u.TransferType,
            })
            .ClearFilter()
            .ToListAsync();
        var shiftRecords = new List<ShiftRecords>();
        if (shiftApps.Any())
        {
            var shiftApp = shiftApps.DistinctBy(u => new { u.StartTime, u.TransferType }).ToList();
            foreach (var item in shiftApp)
            {
                shiftRecords.Add(new ShiftRecords()
                {
                    AppointmentDate = DateTime.Now.ToShortDateString(),
                    ShiftType = item.TransferType,
                    StartTime = item.StartTime.ToShortTimeString(),
                    EndTime = item.EndTime.ToShortTimeString(),
                    CarNumber = shiftScheduling.CarNumber,
                    PeopleNumber = shiftApps.Count(u => u.StartTime == item.StartTime && u.TransferType == item.TransferType)
                });
            }
        }
        return shiftRecords;
    }

    /// <summary>
    /// 获取学生信息
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("getStudentInfo")]
    public async Task<dynamic> GetStudentInfo([FromQuery] GetStudentInfoInput input)
    {
        var studentInfolist = await _studentAllocateRep.Context.Queryable<StudentAllocate, Student, Exam>
            ((sa, st, ex) => st.Id == sa.StudentId && ex.StudentId == sa.StudentId && ex.Subject == sa.Subject)
            .Where((sa, st, ex) => sa.CoachId == input.CoachId && ex.ExamDate.Date >= DateTime.Now.Date.AddDays(-1))
            .WhereIF(!string.IsNullOrEmpty(input.StudentName), (sa, st, ex) => st.Name.Contains(input.StudentName))
            .Select((sa, st, ex) => new
            {
                ex.ExamDate,
                ex.Subject,
                sa.StudentId,
                StudentName = st.Name,
                ex.State
            })
            .ClearFilter()
            .ToListAsync();
        if (!studentInfolist.Any()) throw Oops.Bah("无学员");
        var students = studentInfolist.DistinctBy(u => new { u.ExamDate.Date, u.Subject }).ToList();
        List<GetStudentInfoOutput> output = new List<GetStudentInfoOutput>();
        foreach (var student in students)
        {
            var studentInfo = student.Adapt<StudentInfo>();
            GetStudentInfoOutput getStudentInfoOutput = new GetStudentInfoOutput()
            {
                ExamDate = student.ExamDate,
                Subject = student.Subject,
            };
            getStudentInfoOutput.StudentInfo.Add(studentInfo);
            foreach (var item in studentInfolist)
            {
                if (item.StudentId == student.StudentId) continue;
                if (item.ExamDate == student.ExamDate && item.Subject == student.Subject)
                {
                    var studentinfo = item.Adapt<StudentInfo>();
                    getStudentInfoOutput.StudentInfo.Add(studentinfo);
                }
            }
            output.Add(getStudentInfoOutput);
        }
        return output.AsQueryable().OrderBy(x => x.ExamDate).PageResult(input.PageNo, input.PageSize);
    }

    /// <summary>
    /// 获取学生详细信息
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("getStudentDetail")]
    public async Task<dynamic> GetStudentDetail([FromQuery] GetStudentDetailInput input)
    {
        var examlist = await _examRep.Context.Queryable<Exam>().Where(r => r.StudentId == input.StudentId).ToListAsync();
        var exam = examlist.Where(u => u.ExamDate == input.ExamDate).OrderBy(u => u.ExamDate).FirstOrDefault();
        var student = await _studentRep.Context.Queryable<Student>()
            .Where(st => st.Id == input.StudentId)
            .Select(st => new
            {
                st.Id,
                st.Name,
                st.Sex,
                st.Phone,
                st.ExamType,
                st.SignDate,
            })
            .ClearFilter()
            .FirstAsync();
        /*        var location = await _sysOauthUserRep.Context.Queryable<SysOauthUser, ShiftStreetTown, ShiftSite>
                    ((so, st, ss) => so.UserId == student.Id && st.Id == so.StreetTown_Id && ss.Id == so.Site_Id)
                    .Where((so, st, ss) => so.IsDeleted == false)
                    .Select((so, st, ss) => new
                    {
                        StreetTownName = st.Name,
                        SiteName = ss.Name,
                        so.PickupLocation,
                    })
                    .ClearFilter()
                    .FirstAsync();*/
        var location = await _sysOauthUserRep.Context.Queryable<StudentAddress>()
                    .Where(u => u.StudentId == student.Id)
                    .Select(u => new
                    {
                        StreetTownName = u.StreetTown,
                        SiteName = u.Site,
                        u.PickupLocation,
                    })
                    .ClearFilter()
                    .FirstAsync();
        StudentDetail detail = new StudentDetail()
        {
            Name = student.Name,
            Sex = student.Sex,
            Phone = student.Phone,
            ExamType = student.ExamType,
            ExamDate = exam.ExamDate.ToLongDateString(),
            Subject = exam.Subject,
            ExamCount = examlist.Where(u => u.Subject == exam.Subject && (u.State == ExamState.约考成功 || u.State == ExamState.合格 || u.State == ExamState.不合格)).Count(),
            CreatedTime = student.SignDate.ToString(),
            Location = location == null ? null : location.StreetTownName + location.SiteName + location.PickupLocation
        };
        return detail;
    }

    /// <summary>
    /// 接送学员列表
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("getPickDropStudent")]
    public async Task<dynamic> GetPickDropStudent([FromQuery] GetPickDropStudentInput input)
    {
        var picksSend = await _shiftSchedulingRecordsRep.Context
            .Queryable<ShiftSchedulingRecords, ShiftAppointmentRecords, Student>
            ((sr, sa, s) => sr.Coach_Id == input.Id)
            .Where((sr, sa, s) => sa.Records_Id == sr.Id && s.Id == sa.Student_Id)
            .WhereIF(input.Status == 0, (sr, sa, s) => sa.AppointmentDate.Date >= DateTime.Now.Date)
            .WhereIF(input.Status == 1, (sr, sa, s) => sa.AppointmentDate.Date < DateTime.Now.Date && sa.AppointmentDate > DateTime.Now.AddDays(-14))
            .Select((sr, sa, s) => new PickSend
            {
                AppointmentDate = sa.AppointmentDate.ToString(CommonConst.DateFormat),
                StartTime = sa.AppointmentTime.ToString("HH:mm"),
                Id = sa.Id,
                Name = s.Name,
                Phone = s.Phone,
                Type = sa.TransferType,
                Status = sa.Status
            })
            .ClearFilter()
            .ToListAsync();
        var busPicksSend = await _busSchedulingRecordsRep.Context
            .Queryable<BusSchedulingRecords, BusAppointmentRecords, BusRoutes, Student>
            ((bs, ba, br, s) => ba.BusScheduling_Id == bs.Id
            && s.Id == ba.Student_Id && br.Id == bs.Routes_Id)
            .Where((bs, ba, br, s) => bs.Coach_Id == input.Id)
            .WhereIF(input.Status == 0, (bs, ba, br, s) => ba.BusAppointmentDate.Date >= DateTime.Now.Date)
            .WhereIF(input.Status == 1, (bs, ba, br, s) => ba.BusAppointmentDate.Date < DateTime.Now.Date && ba.BusAppointmentDate > DateTime.Now.AddDays(-14))
            .Select((bs, ba, br, s) => new PickSend
            {
                AppointmentDate = ba.BusAppointmentDate.ToString(CommonConst.DateFormat),
                StartTime = br.StartTime.ToString("HH:mm"),
                EndTime = br.EndTime.ToString("HH:mm"),
                Id = ba.Id,
                Name = s.Name,
                Phone = s.Phone,
                Type = br.BusType,
                Status = ba.Status
            })
            .ClearFilter()
            .ToListAsync();
        List<GetPickDropStudentOutput> getPickDropStudentOutputs = new List<GetPickDropStudentOutput>();
        if (picksSend.Any())
        {
            List<GetPickDropStudentOutput> pick = ProcessData(picksSend);
            getPickDropStudentOutputs.AddRange(pick);
        }
        if (busPicksSend.Any())
        {
            List<GetPickDropStudentOutput> send = ProcessData(busPicksSend);
            getPickDropStudentOutputs.AddRange(send);
        }
        if (input.Status == 0)
        {
            return getPickDropStudentOutputs.AsQueryable().OrderBy(x => x.AppointmentDate).ThenBy(x => x.StartTime).PageResult(input.PageNo, input.PageSize);
        }
        else
        {
            return getPickDropStudentOutputs.AsQueryable().OrderByDescending(x => x.AppointmentDate).ThenBy(x => x.StartTime).PageResult(input.PageNo, input.PageSize);
        }
    }

    /// <summary>
    /// 处理数据
    /// </summary>
    /// <param name="picks"></param>
    /// <returns></returns>
    private static List<GetPickDropStudentOutput> ProcessData(List<PickSend> picks)
    {
        List<GetPickDropStudentOutput> getPickDropStudentOutputs = new List<GetPickDropStudentOutput>();
        var picksDistinct = picks.DistinctBy(u => new { u.AppointmentDate, u.StartTime, u.Type }).ToList();
        foreach (var pick in picksDistinct)
        {
            //第一次对比，放入参数
            var pickSend = pick.Adapt<PikeSendDetail>();
            var getpickDropStudentOutputs = new GetPickDropStudentOutput()
            {
                AppointmentDate = pick.AppointmentDate,
                StartTime = pick.StartTime,
                EndTime = pick.EndTime,
                Type = pick.Type,
            };
            getpickDropStudentOutputs.PikeSends.Add(pickSend);
            foreach (var item in picks)
            {
                if (item.Id == pick.Id) continue;
                if (item.AppointmentDate == pick.AppointmentDate && item.StartTime == pick.StartTime && item.Type == pick.Type)
                {
                    var pikeSendDetail = item.Adapt<PikeSendDetail>();
                    getpickDropStudentOutputs.PikeSends.Add(pikeSendDetail);
                }
            }
            getPickDropStudentOutputs.Add(getpickDropStudentOutputs);
        }
        return getPickDropStudentOutputs;
    }

    /// <summary>
    /// 微信检查预约到点签到
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("wechatCheckStatus")]
    public async Task WechatCheckStatus([FromQuery] WechatCheckStatusInput input)
    {
        var time = await _sysConfigRep.Context.Queryable<SysConfig>().Where(u=>u.Code == "TIMED_CHECKIN").Select(u=>u.Value).ClearFilter().FirstAsync();
        var status = (int)PickupEnum.Finish;
        //预约日常接送检查签到状态
        var shiftapps = await _shiftAppointmentRecordsRep.Where(u => u.Status == (int)PickupEnum.Booking)
            .WhereIF(input.StudentId != null, u => u.Student_Id == input.StudentId)
            .Select(u => new
            {
                u.Id,
                u.AppointmentDate,
                u.AppointmentTime,
            })
            .ClearFilter()
            .ToListAsync();
        if (shiftapps.Any())
        {
            foreach (var shiftApp in shiftapps)
            {
                if (shiftApp.AppointmentDate.Date > DateTime.Now.Date) continue;
                if (shiftApp.AppointmentDate.Date == DateTime.Now.Date && shiftApp.AppointmentTime.AddHours(time.ParseToDouble()).TimeOfDay > DateTime.Now.TimeOfDay) continue;
                await _shiftAppointmentRecordsRep.AsUpdateable(new ShiftAppointmentRecords() { Status = status })
                    .UpdateColumns(u => u.Status)
                    .Where(u => u.Id == shiftApp.Id)
                    .ExecuteCommandAsync();
            }
        }
        //预约大巴检查签到状态
        var busapps = await _busAppointmentRecordsRep.Context.Queryable<BusAppointmentRecords, BusStops>((ba, bs) => bs.Id == ba.Stop_Id)
            .Where((ba, bs) => ba.Status == (int)PickupEnum.Booking)
            .WhereIF(input.StudentId != null, (ba, bs) => ba.Student_Id == input.StudentId)
            .Select((ba, bs) => new
            {
                ba.Id,
                AppointmentDate = ba.BusAppointmentDate,
                AppointmentTime = bs.StopTime,
            })
            .ClearFilter()
            .ToListAsync();
        if (busapps.Any())
        {
            foreach (var busapp in busapps)
            {
                if (busapp.AppointmentDate.Date > DateTime.Now.Date) continue;
                if (busapp.AppointmentDate.Date == DateTime.Now.Date && busapp.AppointmentTime.AddHours(time.ParseToDouble()).TimeOfDay > DateTime.Now.TimeOfDay) continue;
                await _busAppointmentRecordsRep.AsUpdateable(new BusAppointmentRecords() { Status = status })
                    .UpdateColumns(u => u.Status)
                    .Where(u => u.Id == busapp.Id)
                    .ExecuteCommandAsync();
            }
        }
        //预约练车检查签到状态
        var preapps = await _preAppointmentRep.Context.Queryable<PreAppointment, PreCoursesettings>((pa, pc) => pc.Id == pa.CourseSettings_Id)
            .Where((pa, pc) => pa.Status == (int)PickupEnum.Booking)
            .Select((pa, pc) => new
            {
                pa.Id,
                pa.AppointmentDate,
                AppointmentTime = pc.StartTime,
            })
            .ClearFilter()
            .ToListAsync();
        if (preapps.Any())
        {
            foreach (var preapp in preapps)
            {
                if (preapp.AppointmentDate.Date > DateTime.Now.Date) continue;
                if (preapp.AppointmentDate.Date == DateTime.Now.Date && preapp.AppointmentTime.AddHours(time.ParseToDouble()).TimeOfDay > DateTime.Now.TimeOfDay) continue;
                await _preAppointmentRep.AsUpdateable(new PreAppointment() { Status = status })
                    .UpdateColumns(u => u.Status)
                    .Where(u => u.Id == preapp.Id)
                    .ExecuteCommandAsync();
            }
        }
    }

    /// <summary>
    /// 检测是否接送权限
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("queryIsTransfer")]
    public async Task<TransferEnum> QueryIsTransfer(QueryIsTransferInput input)
    {
        var key = $"IsTransfer:IsTransfer_{input.Id}";
        //var IsTransfer = await _redisClient.GetAsync<BoolEnum>($"{key}");
        var isExist = await _redisClient.ExistsAsync(key);
        var isTransfer = TransferEnum.否;
        if (isExist) return await _redisClient.GetAsync<TransferEnum>(key);

        if (await QueryStudentState(new QueryStudentStateInput() { Id = input.Id }))
        {
            isTransfer = await _studentRep.Context.Queryable<Student>()
                .Where(u => u.Id == input.Id)
                .Select(u => u.IsTransfer)
                .ClearFilter()
                .FirstAsync();
            if (isTransfer == TransferEnum.仅科二 || isTransfer == TransferEnum.仅科三)
            {
                bool isExamPassed = await CheckExamPassedAsync(input.Id, isTransfer == TransferEnum.仅科二 ? Subject.科目二 : Subject.科目三);
                isTransfer = isExamPassed ? TransferEnum.否 : TransferEnum.是; // 根据是否通过考试来设置 IsTransfer  
            }
        }
        await _redisClient.SetAsync(key, (int)isTransfer, Extensions.GetCurDay().lastTime.Subtract(DateTime.Now));
        return isTransfer;
    }

    /// <summary>
    /// 检查考试是否通过
    /// </summary>
    /// <param name="studentId"></param>
    /// <param name="subject"></param>
    /// <returns></returns>    
    private async Task<bool> CheckExamPassedAsync(long studentId, Subject subject)
    {
        return await _examRep.IsExistsAsync(e => e.StudentId == studentId && e.Subject == subject && e.State == ExamState.合格);
    }

    /// <summary>
    /// 检测是否预约练车权限
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("queryStudentState")]
    public async Task<bool> QueryStudentState(QueryStudentStateInput input)
    {
        var key = $"StudentState:StudentState_{input.Id}";
        var isExist = await _redisClient.ExistsAsync(key);
        var studentState = false;
        //var studentState = await _redisClient.GetAsync<bool>($"{key}");
        if (isExist) return await _redisClient.GetAsync<bool>(key);
        var student = await _studentRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        if (student.State == StudentState.在训)
        {
            studentState = true;
        }
        await _redisClient.SetAsync(key, studentState, Extensions.GetCurDay().lastTime.Subtract(DateTime.Now));

        return studentState;
    }

    /// <summary>
    /// 检验是否为认证用户
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("queryIsSysOauthUser")]
    public async Task<bool> QueryIsSysOauthUser(QueryIsSysOauthUserInput input)
    {
        var key = $"IsSysOauthUser:IsSysOauthUser_{input.OpenId}";
        //var isSysOauthUser = await _redisClient.GetAsync<bool>($"{key}");
        var isExist = await _redisClient.ExistsAsync(key);
        if (isExist) return await _redisClient.GetAsync<bool>(key); 
        var isSysOauthUser = await _sysOauthUserRep.AnyAsync(u => u.Openid == input.OpenId && u.IsDeleted == false);
        await _redisClient.SetAsync(key, isSysOauthUser, Extensions.GetCurDay().lastTime.Subtract(DateTime.Now));      
        return isSysOauthUser;
    }
}


