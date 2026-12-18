using FreeRedis;
using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Furion.FriendlyException;
using Furion.LinqBuilder;
using Magic.Application;
using Magic.Application.Entity;
using Magic.Application.Entity.BusManagement;
using Magic.Application.Entity.Foreigntudents;
using Magic.Application.Entity.Prebook;
using Magic.Application.Entity.ShiftManagement;
using Magic.Application.Entity.Student;
using Magic.Application.Enum;
using Magic.Application.Service.Wechat;
using Magic.Application.Service.Wechat.Dto;
using Magic.Core;
using Magic.Core.Entity;
using Magic.Core.Service;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;

/// <summary>
/// 我的页面
/// </summary>
[ApiDescriptionSettings("MiniProgram", Name = "Mepage")]
[AllowAnonymous]
public class MepageService : IMepageService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<Student> _studentRep;
    private readonly SqlSugarRepository<SysUser> _sysUserRep;
    private readonly SqlSugarRepository<SysOauthUser> _sysOauthUserRep;
    private readonly SqlSugarRepository<ShiftAppointmentRecords> _shiftAppointmentRecordsRep;
    private readonly SqlSugarRepository<StudentAllocate> _studentAllocateRep;
    private readonly SqlSugarRepository<ShiftSchedulingRecords> _shiftSchedulingRecordsRep;
    private readonly SqlSugarRepository<BusAppointmentRecords> _busAppointmentRecordsRep;
    private readonly SqlSugarRepository<ForeignStudents> _foreignStudentsRep;
    private readonly SqlSugarRepository<SysFile> _sysFileInfoRep;
    private readonly SqlSugarRepository<PreAppointment> _preAppointmentRep;
    //private readonly ISysFileService _sysFileService;
    private readonly SqlSugarRepository<Exam> _examRep;
    private readonly IRedisClient _redisClient;

    public MepageService(SqlSugarRepository<Student> studentRep,
        SqlSugarRepository<SysUser> sysUserRep,
        SqlSugarRepository<SysOauthUser> sysOauthUserRep,
        SqlSugarRepository<ShiftAppointmentRecords> shiftAppointmentRecordsRep,
        SqlSugarRepository<StudentAllocate> studentAllocateRep,
        SqlSugarRepository<ShiftSchedulingRecords> shiftSchedulingRecordsRep,
        SqlSugarRepository<BusAppointmentRecords> busAppointmentRecordsRep,
        SqlSugarRepository<ForeignStudents> foreignStudentsRep,
        SqlSugarRepository<SysFile> sysFileInfoRep,
        SqlSugarRepository<PreAppointment> preAppointmentRep,
        //ISysFileService sysFileService,
        SqlSugarRepository<Exam> examRep,
        IRedisClient redisClient)
    {
        _studentRep = studentRep;
        _sysUserRep = sysUserRep;
        _sysOauthUserRep = sysOauthUserRep;
        _shiftAppointmentRecordsRep = shiftAppointmentRecordsRep;
        _studentAllocateRep = studentAllocateRep;
        _shiftSchedulingRecordsRep = shiftSchedulingRecordsRep;
        _busAppointmentRecordsRep = busAppointmentRecordsRep;
        _foreignStudentsRep = foreignStudentsRep;
        _sysFileInfoRep = sysFileInfoRep;
        _preAppointmentRep = preAppointmentRep;
        //_sysFileService = sysFileServikce;
        _examRep = examRep;
        _redisClient = redisClient;
    }

    /// <summary>
    /// 验证身份
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("verification")]
    public async Task<dynamic> Verification(VerificationInput input)
    {

        var isSysOauthUserKey = $"IsSysOauthUser:IsSysOauthUser_{input.OpenId}";
        await _redisClient.DelAsync(isSysOauthUserKey);

        if (input.Identity == 1)
        {
            var student = await _studentRep.FirstOrDefaultAsync(u => u.Name == input.Name.Trim()
            && u.CardId == input.CardId.Trim() && u.Phone == input.Phone.Trim()) ?? throw Oops.Bah("查无此人");
            var openid = await _sysOauthUserRep.FirstOrDefaultAsync(u => u.Phone == input.Phone && u.Openid == input.OpenId && u.IsDeleted == false);
            var sysOauthUser = new SysOauthUser()
            {
                UserType = 1,
                UserId = student.Id,
                IsTransfer = student.IsTransfer,
            };
            await _sysOauthUserRep.AsUpdateable(sysOauthUser)
                .UpdateColumns(u => new { u.UserType, u.UserId, u.IsTransfer })
                .Where(u => u.Openid == openid.Openid).ExecuteCommandAsync();
            var verificationOutput = new VerificationOutput() { UserId = student.Id, UserType = 1 };
            return verificationOutput;
        }
        if (input.Identity == 2)
        {
            var coach = await _sysUserRep.Where(u => u.Name == input.Name.Trim() && u.CardId == input.CardId.Trim()
            && u.Phone == input.Phone.Trim() && u.IsCoach == true).ClearFilter().FirstAsync() ?? throw Oops.Bah("查无此人");
            var openid = await _sysOauthUserRep.FirstOrDefaultAsync(u => u.Phone == input.Phone && u.Openid == input.OpenId && u.IsDeleted == false);
            await _sysOauthUserRep.AsUpdateable(new SysOauthUser() { UserType = 2, UserId = coach.Id })
                .UpdateColumns(u => new { u.UserType, u.UserId })
                .Where(u => u.Openid == openid.Openid).ExecuteCommandAsync();
            var verificationOutput = new VerificationOutput() { UserId = coach.Id, UserType = 2 };
            return verificationOutput;
        }
        else
        {
            throw Oops.Bah("认证失败");
        }
    }

    /// <summary>
    /// 接送预约查询
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("queryAppointment")]
    public async Task<object> QueryAppointment([FromQuery] QueryAppointmentInput input)
    {
        if (input.Status == 0)//取消
        {
            List<CancelAppointmentOutput> queryAppointmentOutputs = new();
            var shiftAppointments = await _shiftAppointmentRecordsRep.Context
                .Queryable<ShiftAppointmentRecords, CancellationAppointment, ShiftStreetTown, ShiftSite>
                ((sa, c, st, ss) => sa.Student_Id == input.Id && sa.Status == (int)PickupEnum.Cancel && c.AppointmentId == sa.Id)
                .LeftJoin<ShiftSchedulingRecords>((sa, c, st, ss, sr) => sr.Id == sa.Records_Id)
                .Where((sa, c, st, ss, sr) => sa.AppointmentDate.Date > DateTime.Now.Date.AddDays(-14))
                .Where((sa, c, st, ss, sr) => st.Id == sa.StreetTown_Id && ss.Id == sa.Site_Id)
                .OrderByDescending((sa, c, st, ss, sr) => sa.AppointmentDate)
                .Select((sa, c, st, ss, sr) => new CancelAppointmentOutput
                {
                    Id = sa.Id,
                    Cause = c.Cause,
                    AppointmentDate = sa.AppointmentDate.ToString(CommonConst.DateFormat),
                    AppointmentTime = sa.AppointmentTime.ToString("HH:mm"),
                    PickupLocation = st.Name + ss.Name + sa.PickupLocation
                })
                .ClearFilter()
                .ToListAsync();
            queryAppointmentOutputs.AddRange(shiftAppointments);
            var busAppointments = await _busAppointmentRecordsRep.Context
                .Queryable<BusAppointmentRecords, BusSchedulingRecords, BusStops, CancellationAppointment>
                ((ba, bs, b, c) => bs.Id == ba.BusScheduling_Id && b.Id == ba.Stop_Id && c.AppointmentId == ba.Id)
                .Where((ba, bs, b, c) => ba.Student_Id == input.Id && ba.Status == (int)PickupEnum.Cancel)
                .Where((ba, bs, b, c) => ba.BusAppointmentDate.Date > DateTime.Now.Date.AddDays(-14))
                .OrderByDescending((ba, bs, b, c) => ba.BusAppointmentDate)
                .Select((ba, bs, b, c) => new CancelAppointmentOutput
                {
                    Id = ba.Id,
                    Cause = c.Cause,
                    AppointmentDate = ba.BusAppointmentDate.ToString(CommonConst.DateFormat),
                    AppointmentTime = b.StopTime.ToString("HH:mm"),
                    PickupLocation = b.Stop
                })
                .ClearFilter()
                .ToListAsync();
            queryAppointmentOutputs.AddRange(busAppointments);
            //return queryAppointmentOutputs.OrderByDescending(x => x.AppointmentDate).ToList().Skip((input.PageNo - 1) * input.PageSize).Take(input.PageSize);
            return queryAppointmentOutputs.AsQueryable().OrderByDescending(x => x.AppointmentDate).PageResult(input.PageNo, input.PageSize);
        }
        if (input.Status == 1)//已预约
        {
            List<QueryAppointmentOutput> queryAppointmentOutputs = new();
            var shiftAppointments = await _shiftAppointmentRecordsRep.Context
                .Queryable<ShiftAppointmentRecords, ShiftSchedulingRecords, CarInfo, ShiftStreetTown, ShiftSite>
                ((sa, sr, c, st, ss) => sa.Student_Id == input.Id && sa.Status != (int)PickupEnum.Cancel && sr.Id == sa.Records_Id
                && c.Id == sr.Car_Id && sa.Records_Id != 0)
                .Where((sa, sr, c, st, ss) => sa.AppointmentDate.Date > DateTime.Now.AddDays(-14).Date)
                .Where((sa, sr, c, st, ss) => st.Id == sa.StreetTown_Id && ss.Id == sa.Site_Id)
                .OrderByDescending((sa, sr, c, st, ss) => sa.AppointmentDate)
                .Select((sa, sr, c, st, ss) => new QueryAppointmentOutput
                {
                    Type = 0, //代表日常接送
                    Id = sa.Id,
                    Status = sa.Status,
                    CarNumber = c.CarNumber,
                    AppointmentDate = sa.AppointmentDate.ToString(CommonConst.DateFormat),
                    AppointmentTime = sa.AppointmentTime.ToString("HH:mm"),
                    PickupLocation = st.Name + ss.Name + sa.PickupLocation
                })
                .ClearFilter()
                .ToListAsync();
            queryAppointmentOutputs.AddRange(shiftAppointments);
            var busAppointments = await _busAppointmentRecordsRep.Context
                .Queryable<BusAppointmentRecords, BusSchedulingRecords, BusStops, CarInfo>
                ((ba, bs, b, c) => ba.Student_Id == input.Id && ba.Status != (int)PickupEnum.Cancel && bs.Id == ba.BusScheduling_Id
                && b.Id == ba.Stop_Id && c.Id == bs.Car_Id)
                .Where((ba, bs, b, c) => ba.BusAppointmentDate.Date > DateTime.Now.AddDays(-14).Date)
                .OrderByDescending((ba, bs, b, c) => ba.BusAppointmentDate)
                .Select((ba, bs, b, c) => new QueryAppointmentOutput
                {
                    Type = 1,//代表大巴接送
                    Id = ba.Id,
                    Status = ba.Status,
                    CarNumber = c.CarNumber,
                    AppointmentDate = ba.BusAppointmentDate.ToString(CommonConst.DateFormat),
                    AppointmentTime = b.StopTime.ToString("HH:mm"),
                    PickupLocation = b.Stop
                })
                .ClearFilter()
                .ToListAsync();
            queryAppointmentOutputs.AddRange(busAppointments);
            //return queryAppointmentOutputs.OrderByDescending(x => x.AppointmentDate).ToList().Skip((input.PageNo - 1) * input.PageSize).Take(input.PageSize);
            return queryAppointmentOutputs.AsQueryable().OrderByDescending(x => x.AppointmentDate).PageResult(input.PageNo, input.PageSize);
        }
        if (input.Status == 2)//待处理
        {
            return await _shiftAppointmentRecordsRep.Context
                .Queryable<ShiftAppointmentRecords, ShiftStreetTown, ShiftSite>((sa, st, ss) => sa.Student_Id == input.Id && sa.Records_Id == 0 && sa.Status == (int)PickupEnum.Booking)
                .Where((sa, st, ss) => st.Id == sa.StreetTown_Id && ss.Id == sa.Site_Id)
                .OrderByDescending((sa, st, ss) => sa.AppointmentDate)
                .Select((sa, st, ss) => new
                {
                    sa.Id,
                    AppointmentDate = sa.AppointmentDate.ToString(CommonConst.DateFormat),
                    AppointmentTime = sa.AppointmentTime.ToString("HH:mm"),
                    PickupLocation = st.Name + ss.Name + sa.PickupLocation
                })
                .ClearFilter()
                .ToListAsync();
        }
        else
        {
            throw Oops.Bah(ErrorCode.D1011);
        }
    }

    /// <summary>
    /// 接送预约详情
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("getAppointmentDetail")]
    public async Task<dynamic> AppointmentDetail([FromQuery] AppointmentDetailInput input)
    {
        var shiftAppointment = await _shiftAppointmentRecordsRep.Where(u => u.Id == input.Id).Select(u => u.Id).FirstAsync();
        if (shiftAppointment != 0)
        {
            var shiftappointment = await _shiftAppointmentRecordsRep.Context
               .Queryable<ShiftAppointmentRecords, ShiftAppointmentRules, Student, ShiftStreetTown, ShiftSite>
               ((sa, sr, s, sst, ss) => s.Id == sa.Student_Id && sr.Id == sa.Rules_Id
               && sst.Id == sa.StreetTown_Id && ss.Id == sa.Site_Id)
               .Where((sa, sr, s, sst, ss) => sa.Id == input.Id)
               .Select((sa, sr, s, sst, ss) => new
               {
                   sa.Records_Id,
                   s.Name,
                   s.Phone,
                   sa.TransferType,
                   StreetTownName = sst.Name,
                   ShiftSiteName = ss.Name,
                   sa.PickupLocation,
                   sa.Destination,
                   AppointmentDate = sa.AppointmentDate.ToString(CommonConst.DateFormat),
                   AppointmentTime = sa.AppointmentTime.ToString("HH:mm"),
                   sr.CancelAppointmentTime
               })
               .ClearFilter()
               .FirstAsync();
            var shiftScheduling = await _shiftSchedulingRecordsRep.Context
                .Queryable<ShiftSchedulingRecords, CarInfo, SysUser>((ss, ci, su) => ci.Id == ss.Car_Id
                && su.Id == ss.Coach_Id)
                .Where((ss, ci, su) => ss.Id == shiftappointment.Records_Id)
                .Select((ss, ci, su) => new
                {
                    ci.CarNumber,
                    su.Name,
                    su.Phone,
                    ci.UseType
                })
                .ClearFilter()
                .FirstAsync();
            var Output = new AppointmentDetailOutput()
            {
                AppointmentDetail = shiftappointment.Adapt<ShiftAppointmentDetail>(),
                SchedulingDetail = shiftScheduling.Adapt<ShiftSchedulingDetail>(),
            };
            return Output;
        }
        var busAppointment = await _busAppointmentRecordsRep.Where(u => u.Id == input.Id).Select(u => u.Id).FirstAsync();
        if (busAppointment != 0)
        {

            var busappointment = await _busAppointmentRecordsRep.Context
               .Queryable<BusAppointmentRecords, BusSchedulingRecords, Student, BusRoutes, BusStops>((ba, bs, s, br, b) => bs.Id == ba.BusScheduling_Id
               && s.Id == ba.Student_Id && br.Id == bs.Routes_Id && b.Id == ba.Stop_Id)
               .Where((ba, bs, s, br, b) => ba.Id == input.Id)
               .Select((ba, bs, s, br, b) => new
               {
                   ba.BusScheduling_Id,
                   s.Name,
                   s.Phone,
                   TransferType = br.BusType,
                   PickupLocation = b.Stop,
                   Destination = br.RouteName,
                   AppointmentDate = ba.BusAppointmentDate.ToString(CommonConst.DateFormat),
                   AppointmentTime = b.StopTime.ToString("HH:mm")
               })
               .ClearFilter()
               .FirstAsync();
            var busScheduling = await _shiftSchedulingRecordsRep.Context
               .Queryable<BusSchedulingRecords, BusRules, CarInfo, SysUser>((bs, br, ci, su) => ci.Id == bs.Car_Id
               && su.Id == bs.Coach_Id && br.Id == bs.Rules_Id)
               .Where((bs, br, ci, su) => bs.Id == busappointment.BusScheduling_Id)
               .Select((bs, br, ci, su) => new
               {
                   ci.CarNumber,
                   su.Name,
                   su.Phone,
                   ci.UseType,
                   br.CancelAppointmentTime
               })
               .ClearFilter()
               .FirstAsync();
            var Output = new AppointmentDetailOutput()
            {
                AppointmentDetail = busappointment.Adapt<ShiftAppointmentDetail>(),
                SchedulingDetail = busScheduling.Adapt<ShiftSchedulingDetail>(),
            };
            Output.AppointmentDetail.CancelAppointmentTime = busScheduling.CancelAppointmentTime;
            return Output;
        }
        else
        {
            throw Oops.Bah(ErrorCode.D1011);
        }
    }

    /// <summary>
    /// 教练点击爽约
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("coachModifiesStatus")]
    public async Task CoachModifiesStatus(CoachModifiesStatusInput input)
    {
        var status = (int)PickupEnum.NoShow;
        var islimited = 1;
        var shiftapp = await _shiftAppointmentRecordsRep.AnyAsync(u => u.Id == input.Id);
        var busapp = await _busAppointmentRecordsRep.AnyAsync(u => u.Id == input.Id);
        var preapp = await _preAppointmentRep.AnyAsync(u => u.Id == input.Id);
        if (shiftapp)
        {
            await _shiftAppointmentRecordsRep.AsUpdateable(new ShiftAppointmentRecords() { Status = status, IsLimited = islimited })
                .UpdateColumns(u => new
                {
                    u.IsLimited,
                    u.Status,
                })
                .Where(u => u.Id == input.Id)
                .ExecuteCommandAsync();
        }
        if (busapp)
        {
            await _busAppointmentRecordsRep.AsUpdateable(new BusAppointmentRecords() { Status = status, IsLimited = islimited })
                .UpdateColumns(u => new
                {
                    u.IsLimited,
                    u.Status,
                })
                .Where(u => u.Id == input.Id)
                .ExecuteCommandAsync();
        }
        if (preapp)
        {
            await _preAppointmentRep.AsUpdateable(new PreAppointment() { Status = status, IsLimited = islimited })
                .UpdateColumns(u => new
                {
                    u.IsLimited,
                    u.Status,
                })
                .Where(u => u.Id == input.Id)
                .ExecuteCommandAsync();
        }
    }

    /// <summary>
    /// 获取教练名字
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("getCoach")]
    public async Task<dynamic> GetCoach([FromQuery] GetCoachInput input)
    {
        var coach = await _studentAllocateRep.Context
             .Queryable<StudentAllocate, SysUser>((sa, s) =>
             sa.StudentId == input.Id && s.Id == sa.CoachId)
             .Where((sa, s) => sa.DeviceType == 1)
             .WhereIF(!input.Subject.IsNullOrZero(), (sa, s) => sa.Subject == input.Subject)
             .Select((sa, s) => new
             {
                 s.Id,
                 CoachName = s.Name,
                 CoachPhone = s.Phone,
                 sa.Subject
             })
             .ClearFilter()
             .ToArrayAsync();
        return coach;
    }

    /// <summary>
    /// 获取练习时间
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("getTrainingTime")]
    public async Task<dynamic> GetTrainingTime([FromQuery] GetTrainingTimeInput input)
    {
        var TrainingTime = await _studentRep.Context
           .Queryable<Student>()
           .Where(s => s.Id == input.Id)
           .Select(s => new
           {
               subject1 = 0,
               subject2 = s.km2XcTime,
               subject3 = s.km3XcTime,
               subject4 = 0
           })
           .ClearFilter()
           .ToArrayAsync();
        return TrainingTime;
    }

    /// <summary>
    /// 获取用户头像和昵称
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("getPersonalInfo")]
    public async Task<dynamic> GetPersonalInfo([FromQuery] GetPersonalInfoInput input)
    {
        var personalInfo = await _sysOauthUserRep.Where(u => u.UserId == input.UserId && u.IsDeleted == false)
            .Select(u => new PersonalInfo
            {
                NickName = u.NickName,
                Avatar = u.Avatar,
            })
            .ToArrayAsync();
        if (personalInfo == null)
        {
            throw Oops.Bah(ErrorCode.D1002);
        }
        return personalInfo;
    }

    /// <summary>
    /// 获取用户头像和昵称
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("getPersonalInfo2")]
    public async Task<dynamic> GetPersonalInfo2([FromQuery] GetPersonalInfoInput input)
    {
        var personalInfo = await _sysOauthUserRep.Where(u => u.UserId == input.UserId && u.IsDeleted == false)
            .Select(u => new PersonalInfo
            {
                NickName = u.NickName,
                Avatar = u.Avatar,
            })
            .FirstAsync() ?? throw Oops.Bah(ErrorCode.D1002);
        //获取头像链接
        var fileInfo = _sysFileInfoRep.Single(personalInfo.Avatar);
        var avatarurl = Path.Combine(fileInfo.FilePath, fileInfo.FileObjectName);
        personalInfo.Avatar = avatarurl;
        return personalInfo;
    }

    ///// <summary>
    ///// 上传图片
    ///// </summary>
    ///// <param name="file"></param>
    ///// <returns></returns>
    //[HttpPost("weChatUploadImage")]
    //public async Task<dynamic> WeChatUploadImage(IFormFile file)
    //{
    //    return await _sysFileService.UploadFileAvatar(file);
    //}

    /// <summary>
    /// 新增和修改昵称和头像
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("updatePersonalInfo")]
    public async Task UpdatePersonalInfo(UpdatePersonalInfoInput input)
    {
        var s = 0;//修改影响数
        var sysOauthUser = input.Adapt<SysOauthUser>();
        if (sysOauthUser.NickName != null)
        {
            var num = await _sysOauthUserRep.AsUpdateable(sysOauthUser)
                .UpdateColumns(u => u.NickName)
                .Where(u => u.UserId == input.UserId)
                .ExecuteCommandAsync();
            s += num;
        }
        if (sysOauthUser.Avatar != null)
        {
            var num = await _sysOauthUserRep.AsUpdateable(sysOauthUser)
               .UpdateColumns(u => u.Avatar)
               .Where(u => u.UserId == input.UserId)
               .ExecuteCommandAsync();
            s += num;
        }
        if (s == 0) { throw Oops.Bah("更新失败"); }
    }

    /// <summary>
    /// 获取用户姓名地址
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("getAddress")]
    public async Task<dynamic> GetAddress([FromQuery] GetAddressInput input)
    {
        if (input.UserType == "2")
        {
            /*            var address = await _sysOauthUserRep.Context.Queryable<SysOauthUser, ShiftStreetTown, ShiftSite, SysUser>((so, ss, s, su) => ss.Id == so.StreetTown_Id && s.Id == so.Site_Id)
                            .Where((so, ss, s, su) => su.Id == so.UserId)
                            .Where((so, ss, s, su) => so.UserId == input.UserId && so.IsDeleted == false)
                            .Select((so, ss, s, su) => new
                            {
                                su.Name,
                                StreetTown_Id = ss.Id,
                                StreetTown = ss.Name,
                                Site_Id = s.Id,
                                Site = s.Name,
                                so.PickupLocation
                            })
                            .ClearFilter()
                            .FirstAsync();
                        return address;*/
            var address = await _sysOauthUserRep.Context.Queryable<StudentAddress, SysUser>((sa, su) => su.Id == sa.StudentId)
                .Where((sa, su) => sa.StudentId == input.UserId)
                .Select((sa, su) => new
                {
                    su.Name,
                    StreetTown_Id = sa.Id,
                    StreetTown = sa.StreetTown,
                    Site_Id = sa.Id,
                    Site = sa.Site,
                    sa.PickupLocation
                })
                .ClearFilter()
                .FirstAsync();
            return address;
        }
        else
        {
            /*            var address = await _sysOauthUserRep.Context.Queryable<SysOauthUser, ShiftStreetTown, ShiftSite, Student>((so, ss, s, st) => ss.Id == so.StreetTown_Id && s.Id == so.Site_Id)
                            .Where((so, ss, s, st) => st.Id == so.UserId)
                            .Where((so, ss, s, st) => so.UserId == input.UserId && so.IsDeleted == false)
                            .Select((so, ss, s, st) => new
                            {
                                st.Name,
                                StreetTown_Id = ss.Id,
                                StreetTown = ss.Name,
                                Site_Id = s.Id,
                                Site = s.Name,
                                so.PickupLocation
                            })
                            .ClearFilter()
                            .FirstAsync();
                        return address;*/
            var address = await _sysOauthUserRep.Context.Queryable<StudentAddress, Student>((sa, s) => sa.StudentId == s.Id)
                .Where((sa, s) => sa.StudentId == input.UserId)
                .Select((sa, s) => new
                {
                    s.Name,
                    StreetTown_Id = sa.StreetTownId,
                    StreetTown = sa.StreetTown,
                    Site_Id = sa.SiteId,
                    Site = sa.Site,
                    sa.PickupLocation
                })
                .ClearFilter()
                .FirstAsync();
            return address;
        }
    }

    /// <summary>
    /// 获取验证信息
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("getVerificationInfo")]
    public async Task<dynamic> GetVerificationInfo([FromQuery] GetVerificationInfoInput input)
    {
        if (input.UserType == 1)
        {
            var verificationInfo = await _studentRep.Context.Queryable<Student>()
                .Where(s => s.Id == input.UserId)
                .Select(s => new
                {
                    s.Name,
                    s.CardId,
                    s.Phone
                })
                .ClearFilter()
                .FirstAsync();
            return verificationInfo;
        }
        if (input.UserType == 2)
        {
            var verificationInfo = await _studentRep.Context.Queryable<SysUser>()
                .Where(s => s.Id == input.UserId)
                .Select(s => new
                {
                    s.Name,
                    s.CardId,
                    s.Phone
                })
                .ClearFilter()
                .FirstAsync();
            return verificationInfo;
        }
        throw Oops.Bah(ErrorCode.D1011);
    }

    /// <summary>
    /// 获取同批学员
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("getConcurrentStudents")]
    public async Task<dynamic> GetConcurrentStudents([FromQuery] GetConcurrentStudentsInput input)
    {
        var examList = await _examRep.Context.Queryable<Exam>()
            .Where(u => u.StudentId == input.UserId)
            .Where(u => u.ExamDate.Date >= DateTime.Now.Date && u.State == ExamState.约考成功)
            .Where(u => u.Subject == Subject.科目二 || u.Subject == Subject.科目三)
            .OrderBy(u => u.ExamDate)
            .ClearFilter()
            .ToListAsync() ?? throw Oops.Bah("暂无考试记录");
        List<GetConcurrentStudentsOutput> output = new List<GetConcurrentStudentsOutput>();
        foreach (var exam in examList)
        {
            var coach = await _studentAllocateRep.Context.Queryable<StudentAllocate>()
                .Where(u => u.StudentId == input.UserId && u.Subject == exam.Subject && u.DeviceType == 1)
                .Select(u => new
                {
                    u.CoachId
                })
                .ClearFilter()
                .FirstAsync();
            if (coach == null) continue;
            var concurrentStudent = await _examRep.Context.Queryable<Exam>()
                .LeftJoin<Student>((ex, st) => st.Id == ex.StudentId)
                .LeftJoin<StudentAllocate>((ex, st, sa) => sa.StudentId == st.Id)
                .Where((ex, st, sa) => ex.ExamDate.Date == exam.ExamDate.Date && ex.Subject == exam.Subject && ex.StudentId != input.UserId)
                .Where((ex, st, sa) => sa.StudentId == ex.StudentId && sa.CoachId == coach.CoachId && sa.Subject == exam.Subject)
                .Select((ex, st, sa) => new ConcurrentStudents
                {
                    Id = ex.StudentId,
                    Name = st.Name
                })
                .ClearFilter()
                .ToListAsync();
            GetConcurrentStudentsOutput concurrentStudents = new()
            {
                Subject = exam.Subject,
                concurrentStudents = concurrentStudent
            };
            output.Add(concurrentStudents);
        }
        return output;
    }

    /// <summary>
    /// 查询外校学员
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("queryForeignStudets")]
    public async Task<dynamic> WechatQueryForeignStudets([FromQuery] WechatQueryForeignStudetsInput input)
    {
        if (input.Query.Length < 4 || input.Query.IsNullOrEmpty()) throw Oops.Bah("请输入完整查询信息");
        var name = input.Query.Substring(0, input.Query.Length - 4);
        var cardId = input.Query.Substring(input.Query.Length - 4, 4);
        var foreignStudents = await _foreignStudentsRep.Context.Queryable<ForeignStudents>()
            .WhereIF(!string.IsNullOrEmpty(name), u => u.Name.Contains(name))
            .WhereIF(!string.IsNullOrEmpty(cardId), u => u.CardId.Contains(cardId))
            .Select(u => new
            {
                u.Name,
                u.Sex,
                u.RegistrationDate,
                u.CardId,
                u.Address,
                u.Audit,
                u.CardPhoto
            })
            .ClearFilter()
            .FirstAsync();
        if (foreignStudents == null) throw Oops.Bah("查无此人！");
        string filepath = string.Empty;
        var fileInfo = await _sysFileInfoRep.FirstOrDefaultAsync(u => u.Id == foreignStudents.CardPhoto);
        if (fileInfo != null)
        {
            filepath = Path.Combine(fileInfo.FilePath, fileInfo.FileObjectName);
        }
        WechatQueryForeignStudetsOutput output = new WechatQueryForeignStudetsOutput()
        {
            Name = foreignStudents.Name,
            CardId = foreignStudents.CardId,
            Sex = foreignStudents.Sex,
            Date = foreignStudents.RegistrationDate,
            Address = foreignStudents.Address,
            Audit = foreignStudents.Audit == (int)AuditEnum.未通过 ? AuditEnum.未通过.ToString() : AuditEnum.通过.ToString(),
            CardPhotoUrl = filepath
        };
        return output;
    }

    /// <summary>
    /// 微信退出登录
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("WeChatSignOut")]
    public async Task WeChatSignOut(WeChatSignOutInput input)
    {
        await _sysOauthUserRep.AsUpdateable(new SysOauthUser { IsLogin = (int)BoolEnum.否 })
            .UpdateColumns(u => u.IsLogin)
            .Where(u => u.UserId == input.UserId)
            .ExecuteCommandAsync();
    }
}
