using FreeRedis;
using Furion.LinqBuilder;
using Magic.Application.Service.ShiftManagement.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;
using Serilog;
using System.Data;
using static Azure.Core.HttpHeader;
using static BaiduFace;
using Extensions = Magic.Core.Extensions;

/// <summary>
/// 学员大模拟器训练模块
/// </summary>
[ApiDescriptionSettings("Application", Name = "studentPassItem", Order = 100)]
public class StudentPassItemService : IStudentPassItemService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<StudentPassItem> _studentPassItemRep;  // 训练表仓储
    private readonly SqlSugarRepository<Student> _studentRep;
    private readonly SqlSugarRepository<PassItem> _passItemRep;
    //private readonly SqlSugarRepository<StudentDeductItem> _studentDeductItem;
    //private readonly SqlSugarRepository<StudentTrainning> _studentTrainningRep;
    private readonly SysConfigService _sysConfigService;
    private readonly ILogger<StudentPassItemService> _logger;
    private readonly IRedisClient _redisClient;

    public StudentPassItemService(SqlSugarRepository<StudentPassItem> studentPassItemRep,
        SqlSugarRepository<Student> studentRep,
        SqlSugarRepository<PassItem> passItemRep,
        ILogger<StudentPassItemService> logger,
        //SqlSugarRepository<StudentDeductItem> studentDeductItem,
        //SqlSugarRepository<StudentTrainning> studentTrainningRep, 
        SysConfigService sysConfigService,
        IRedisClient redisClient)
    {
        _studentPassItemRep = studentPassItemRep;
        _studentRep = studentRep;
        _passItemRep = passItemRep;
        //_studentDeductItem = studentDeductItem;
        //_studentTrainningRep = studentTrainningRep;
        _logger = logger;
        _sysConfigService = sysConfigService;
        _redisClient = redisClient;
    }

    /// <summary>
    /// 新增学员大模拟器训练记录
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/studentpassitem/add")]
    [StudentApi]
    public async Task<dynamic> AddStudentPassItem(AddStudentPassItemInput input)
    {
        var passItem = await _passItemRep.FirstOrDefaultAsync(r => r.ProjectCategory == input.ProjectCategory && r.ProjectName == input.ProjectName);
        if (passItem == null) 
        {
            _logger.LogWarning("不存在该训练项目 {0}", JSON.Serialize(input));
            throw Oops.Bah("不存在该训练项目"); 
        }

        var item = input.Adapt<StudentPassItem>();

        if (item.EndTime > DateTime.Now.AddHours(1) || item.StartTime < DateTime.Now.AddDays(-1))
        {
            _logger.LogWarning("模拟器训练时间异常 {0}", JSON.Serialize(input));
        }

        // 确保 endTime 不早于 startTime  
        if (item.EndTime < item.StartTime)
        {
            _logger.LogWarning("模拟器训练结束时间小于开始时间 {0}", JSON.Serialize(input));
            item.EndTime = item.StartTime;
        }

        item.IsPass = input.Score >= passItem.PassScore;
        item.TrainTime = item.EndTime.Subtract(item.StartTime);
        item.DeduceList = JSON.Serialize(item.DeduceList);
        var loginUser = UserManager.GetLoginUser();
        item.StudentId = loginUser.UserId;
        item.DeviceId = loginUser.DeviceId;
        await _studentPassItemRep.InsertAsync(item);
        return null;
    }

    ///// <summary>
    ///// 新增学员练习记录
    ///// </summary>
    ///// <param name="input"></param>
    ///// <returns></returns>
    //[HttpPost("/studentpassitem/add")]
    //public async Task<dynamic> AddStudentPassItem(AddStudentPassItemInput input)
    //{

    //    var studentPassItem = input.Adapt<StudentPassItem>();
    //    //计算练习时间
    //    var startTime = studentPassItem.StartTime;
    //    var endTime = studentPassItem.EndTime;

    //    // 确保 endTime 不早于 startTime  
    //    if (endTime < startTime)
    //    {
    //        endTime = startTime;
    //    }
    //    var trainTime = endTime - startTime;
    //    studentPassItem.TrainTime = trainTime;
    //    #region 判断是否合格
    //    var passItem = await _passItemRep.FirstOrDefaultAsync(r => r.ProjectCategory == input.ProjectCategory && r.ProjectName == input.ProjectName);
    //    if (passItem == null) { throw Oops.Bah("不存在该训练项目"); }
    //    studentPassItem.IsPass = input.Score >= passItem.PassScore;
    //    #endregion
    //    var passitemEntity = await _studentPassItemRep.InsertReturnEntityAsync(studentPassItem);

    //    if (input.DeduceItemList != null)
    //    {
    //        await AddDeduceItem(input, passitemEntity.Id);
    //    }
    //    var studentTrainning = await _studentTrainningRep.FirstOrDefaultAsync(r => r.StudentId == input.StudentId && r.DeviceType == input.DeviceType);
    //    if (studentTrainning == null)
    //    {
    //        studentTrainning = new StudentTrainning()
    //        {
    //            StudentId = input.StudentId,
    //            DeviceType = input.DeviceType,
    //            IsOnline = true,
    //            ProjectCategory = input.ProjectCategory,
    //            ProjectName = input.ProjectName,
    //            SceneName = input.SceneName
    //        };
    //    }

    //    double oneDayInMinutes = 24 * 60;

    //    if (input.ProjectCategory.Contains("基础"))
    //    {
    //        studentTrainning.JcxlTime += trainTime;
    //        studentTrainning.JcxlPracticeCount += 1;

    //        // 计算超出的天数（如果有的话）  
    //        double totalMinutes = studentTrainning.JcxlTime.TotalMinutes;
    //        int extraDays = (int)(totalMinutes / oneDayInMinutes); // 转换为整数天数  

    //        // 更新培训时间和天数  
    //        studentTrainning.JcxlTime = TimeSpan.FromMinutes(totalMinutes % oneDayInMinutes);
    //        studentTrainning.JcxlDay += extraDays;
    //    }
    //    else if (input.ProjectCategory.Contains("科目二"))
    //    {
    //        studentTrainning.Km2Time += trainTime;
    //        studentTrainning.Km2PracticeCount += 1;

    //        // 计算超出的天数（如果有的话）  
    //        double totalMinutes = studentTrainning.Km2Time.TotalMinutes;
    //        int extraDays = (int)(totalMinutes / oneDayInMinutes); // 转换为整数天数  

    //        // 更新培训时间和天数  
    //        studentTrainning.Km2Time = TimeSpan.FromMinutes(totalMinutes % oneDayInMinutes);
    //        studentTrainning.Km2Day += extraDays;
    //    }
    //    else if (input.ProjectCategory.Contains("科目三"))
    //    {
    //        studentTrainning.Km3Time += trainTime;
    //        studentTrainning.Km3PracticeCount += 1;

    //        // 计算超出的天数（如果有的话）  
    //        double totalMinutes = studentTrainning.Km3Time.TotalMinutes;
    //        int extraDays = (int)(totalMinutes / oneDayInMinutes); // 转换为整数天数  

    //        // 更新培训时间和天数  
    //        studentTrainning.Km3Time = TimeSpan.FromMinutes(totalMinutes % oneDayInMinutes);
    //        studentTrainning.Km3Day += extraDays;
    //    }
    //    var x = await _studentTrainningRep.Context.Storageable(studentTrainning)
    //        .WhereColumns(it => new { it.StudentId, it.DeviceType })
    //        .ToStorageAsync();
    //    await x.AsInsertable.ExecuteCommandAsync(); //执行插入
    //    await x.AsUpdateable.IgnoreColumns(it => it.Id).IgnoreColumns(ignoreAllNullColumns: true).ExecuteCommandAsync(); //执行更新　
    //    return await GetPassItemList(new PassItemInput() { DeviceType = input.DeviceType, ProjectCategory = input.ProjectCategory, ProjectName = input.ProjectName, StudentId = input.StudentId });
    //}

    //private async Task AddDeduceItem(AddStudentPassItemInput input, long passItemId)
    //{
    //    var deductList = new List<StudentDeductItem>();
    //    foreach (var item in input.DeduceItemList)
    //    {
    //        var deduct = new StudentDeductItem()
    //        {
    //            DeductItem = item.DeductItem,
    //            DeductPoint = item.DeductPoint,
    //            CreatedTime = DateTime.Now,
    //            PassItemId = passItemId,
    //            ProjectCategory = input.ProjectCategory,
    //            ProjectName = input.ProjectName,
    //            StudentId = input.StudentId,
    //            DeviceType = input.DeviceType
    //        };
    //        deductList.Add(deduct);
    //    }
    //    //添加扣分记录明细
    //    await _studentDeductItem.Context.Insertable(deductList).ExecuteCommandAsync();
    //}

    /// <summary>
    /// 删除学员练习记录
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/studentpassitem/delete")]
    public async Task DeleteStudentPassItem(DeleteStudentPassItemInput input)
    {
        var studentPassItem = await _studentPassItemRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        await _studentPassItemRep.DeleteAsync(studentPassItem);
    }

    /// <summary>
    /// 学员练习单行明细
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/studentpassitem/detail")]
    public async Task<dynamic> GetStudentPassItemData([FromQuery] QueryStudentPassItemInput input)
    {
        return await _studentPassItemRep.FirstOrDefaultAsync(u => u.Id == input.Id);
    }
    /// <summary>
    /// 学员模拟器训练明细列表
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/studentpassitem/list")]
    [StudentApi]
    public async Task<object> QueryStudentPassItemPageList([FromQuery] StudentPassItemInput input)
    {
        var query = _studentPassItemRep.Queryable;

        if (input.Name.IsNullOrEmpty() == false)
        {
            long studentId;

            if (input.Name.IsPhone())
            {
                studentId = await _studentRep.Where(o => o.Phone == input.Name).Select(o => o.Id).FirstAsync();
            }
            else
            {
                studentId = await _studentRep.Where(o => o.Name == input.Name).Select(o => o.Id).FirstAsync();
            }

            if (studentId > 0)
            {
                query = query.Where(o => o.StudentId == studentId);
            }
        }

        var studentPassItem = await query.WhereIF(input.IsPass != null, st => st.IsPass == input.IsPass)
         .WhereIF(!string.IsNullOrEmpty(input.ProjectCategory), st => st.ProjectCategory == input.ProjectCategory)
         .WhereIF(!string.IsNullOrEmpty(input.ProjectName), st => st.ProjectName == input.ProjectName)
         .WhereIF(input.StartTime != DateTime.MinValue && input.EndTime != DateTime.MinValue, st => st.CreatedTime > input.StartTime && st.CreatedTime < input.EndTime)
         .OrderByDescending(st => st.Id)
         .ToPagedListAsync(input.PageNo, input.PageSize);

        return studentPassItem.XnPagedResult();
    }

    ///// <summary>
    ///// 学员培训明细报表
    ///// </summary>
    ///// <param name="input"></param>
    ///// <returns></returns>
    //[HttpGet("/studentpassitem/conclusion")]
    //public async Task<object> QueryStudentPassItemconclusion([FromQuery] StudentPassItemInput input)
    //{
    //    input.StartTime = input.StartTime == DateTime.MinValue ? Extensions.GetCurMonthFirstDay() : input.StartTime;
    //    input.EndTime = input.EndTime == DateTime.MinValue ? Extensions.GetCurMonthLastDay() : input.EndTime;

    //    var studentPassItem = await _studentPassItemRep.Context.Queryable<StudentPassItem, Student>((st, s) => st.StudentId == s.Id)
    //     //.InnerJoin<Student>((st, s) => st.StudentId == s.Id)//多个条件用&&
    //     .WhereIF(!string.IsNullOrEmpty(input.Name), (st, s) => s.Name.Contains(input.Name))
    //     .WhereIF(input.IsPass != null, (st, s) => st.IsPass == input.IsPass)
    //     .WhereIF(!string.IsNullOrEmpty(input.ProjectCategory), (st, s) => st.ProjectCategory.Contains(input.ProjectCategory))
    //     .WhereIF(!string.IsNullOrEmpty(input.ProjectName), (st, s) => st.ProjectName.Contains(input.ProjectName))
    //     .Where((st, s)=> st.CreatedTime>input.StartTime && st.CreatedTime < input.EndTime)
    //     //.Where(st => st.DeviceType == input.DeviceType)
    //     .OrderBy((st, s) => st.CreatedTime)
    //     .Select((st, s) => new { st.ProjectCategory, st.ProjectName, st.IsPass, st.StartTime, st.EndTime, st.SceneName, st.StudentId, st.TrainTime, st.Id, s.Name, s.ExamType })
    //     .ToListAsync();
    //    var projectStats = studentPassItem
    //        .GroupBy(x => x.ProjectName)
    //        .Select(g => new 
    //        {
    //            ProjectName = g.Key,
    //            TotalCount = g.Count(),
    //            FalseCount = g.Count(st => !st.IsPass),
    //            PassRate = ((double)g.Count(st => st.IsPass) / g.Count() * 100).ToString("0.##"),
    //        })
    //        .ToList();
    //    var ids = studentPassItem.Select(st => st.StudentId).Distinct().Count();
    //    return new
    //    {
    //        projectStats,
    //        headcount = ids,
    //        StartTime = input.StartTime.ToString(CommonConst.DateFormat),
    //        EndTime = input.EndTime.ToString(CommonConst.DateFormat),
    //        TotalCount = studentPassItem.Count,
    //    };
    //}



    ///// <summary>
    ///// 更新学员培训记录
    ///// </summary>
    ///// <param name="input"></param>
    ///// <returns></returns>
    //[NonAction]
    //public async Task UpdateStudentPassItem(UpdateStudentPassItemInput input)
    //{
    //    var isExist = await _studentPassItemRep.AnyAsync(u => u.Id == input.Id);
    //    if (!isExist) throw Oops.Bah(ErrorCode.A0001);

    //    var studentPassItem = input.Adapt<StudentPassItem>();
    //    await _studentPassItemRep.AsUpdateable(studentPassItem).IgnoreColumns(ignoreAllNullColumns: true).ExecuteCommandAsync();
    //}
    ///// <summary>
    ///// 保存学员训练记录
    ///// </summary>
    ///// <param name="input"></param>
    ///// <returns></returns>
    //[HttpPost("/studentpassitem/save")]
    //public async Task SaveStudentPassItem(AddStudentPassItemInput input)
    //{
    //    //判断学生记录是否存在
    //    var isStudentExist = await _studentRep.AnyAsync(u => u.Id == input.StudentId);
    //    if (!isStudentExist) throw Oops.Bah(ErrorCode.A0001);

    //    var passItem = await _studentPassItemRep.FirstOrDefaultAsync(u => u.StudentId == input.StudentId && u.ProjectName == input.ProjectName && u.SceneName == input.SceneName);
    //    var studentPassItem = input.Adapt<StudentPassItem>();
    //    if (passItem is not null)
    //    {
    //        await _studentPassItemRep.AsUpdateable(studentPassItem).IgnoreColumns(ignoreAllNullColumns: true).ExecuteCommandAsync();
    //    }
    //    else
    //    {
    //        await _studentPassItemRep.InsertAsync(studentPassItem);
    //    }

    //}
    ///// <summary>
    ///// 创建登录二维码Id
    ///// </summary>
    ///// <param name="input"></param>
    ///// <returns></returns>
    //[HttpGet("studentpassitem/createqrid")]
    //public async Task<dynamic> CreateStudentSeesion([FromQuery] CreateQRIdInput input)
    //{
    //    Guid qrId = Guid.NewGuid();
    //    PassItemLoginRedis passItemLoginRedis = new PassItemLoginRedis() { QRId = qrId.ToString(), DeviceCode = input.DeviceCode, DeviceType = input.DeviceType, IsLogin = false };
    //    await _redisClient.SetAsync(input.DeviceCode, passItemLoginRedis, 600);
    //    return qrId;
    //}
    ///// <summary>
    ///// 学生使用手机号登录
    ///// </summary>
    ///// <param name="input"></param>
    ///// <returns></returns>
    //[HttpPost("studentpassitem/logindevice")]
    //public async Task<dynamic> LoginSutdent(LoginStudentInput input)
    //{
    //    var student = await _studentRep.FirstOrDefaultAsync(u => u.Phone == input.Phone);
    //    if (student == null) throw Oops.Bah(ErrorCode.A0001);
    //    if (_redisClient.Exists(student.Id.ToString())) throw Oops.Bah("该手机号已登录");
    //    //校验通过次数
    //    /*        var passCount = await _passItemRep.Context.Queryable<PassItem>().Where(u => u.ProjectName == "考试模式").Select(u => u.PassCount).FirstAsync();
    //            if (student.km3PracticeCount > passCount) throw Oops.Bah("此账号已通关");
    //    */ 
    //    var session = Guid.NewGuid().ToString();
    //    var studentRes = new StudentLogninResult()
    //    {
    //        Id = student.Id,
    //        Name = student.Name,
    //        ExamType = student.ExamType,
    //        Phone = student.Phone,
    //        IsRegistFace = !string.IsNullOrEmpty(student.Face),
    //        CardId = student.CardId,
    //        jcxlNeedPass = (bool)student.jcxlNeedPass,
    //        km2NeedPass = (bool)student.km2NeedPass,
    //        km3NeedPass = (bool)student.km3NeedPass,
    //        jcxlXcTime = student.jcxlXcTime,
    //        km2XcTime = student.km2XcTime,
    //        km3XcTime = student.km3XcTime,
    //        Recnum = student.Recnum,
    //    };
    //    var loginResult = new LoginStudentOutput()
    //    {
    //        SessionId = session,
    //        StudentInfo = studentRes,
    //    };
    //    var LoginRedis = new PassItemLoginRedis();

    //    //扫码登录SignalR
    //    if (input.IsQRLogin)
    //    {
    //        await _hubContext.Clients.Group(input.DeviceCode).SendAsync("GetLoginState", loginResult);
    //    }

    //    LoginRedis.IsLogin = true;
    //    LoginRedis.SessionId = session;
    //    await _redisClient.SetAsync(input.DeviceCode, LoginRedis, 90);
    //    var studentTrainning = new StudentTrainning()
    //    {
    //        StudentId = student.Id,
    //        DeviceType = input.DeviceType,
    //        SessionId = session,
    //        IsOnline = true,
    //    };
    //    var train = await _studentTrainningRep.FirstOrDefaultAsync(r => r.StudentId == student.Id && r.DeviceType == input.DeviceType);
    //    if (train != null)
    //    {
    //        train.SessionId = session;
    //        train.IsOnline = true;
    //        await _studentTrainningRep.UpdateAsync(train);
    //    }
    //    else
    //    {
    //        await _studentTrainningRep.InsertAsync(studentTrainning);
    //    }

    //    //await _studentRep.UpdateAsync(student);
    //    PassItemStudentLoginInfo passItemLoginRedis = new PassItemStudentLoginInfo() { SessionId = session, DeviceCode = input.DeviceCode, DeviceType = input.DeviceType, StudentId = student.Id };
    //    await _redisClient.SetAsync(student.Id.ToString(), passItemLoginRedis, 90);
    //    await _redisClient.SetAsync(session, passItemLoginRedis, 90);
    //    return loginResult;
    //}

    ///// <summary>
    ///// 延长session有效期
    ///// </summary>
    ///// <returns></returns>
    //[HttpPost("studentpassitem/heartbeatsession")]
    //public async Task<bool> SetSlidingSession(StudentSessionSliding input)
    //{
    //    if (!await _redisClient.ExistsAsync(input.SessionId))
    //        throw Oops.Bah("登录信息已过期");
    //    await _redisClient.ExpireAsync(input.SessionId, 90);
    //    var loginInfo = _redisClient.Get<PassItemStudentLoginInfo>(input.SessionId);
    //    await _redisClient.ExpireAsync(loginInfo.StudentId.ToString(), 90);
    //    await _redisClient.ExpireAsync(loginInfo.DeviceCode, 90);
    //    return true;
    //}
    /// <summary>
    /// 查询设备登录状态(轮询)
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    //[HttpGet("studentpassitem/getloginstate")]
    //public async Task<dynamic> GetLoginState([FromQuery] PassItemLoginState input)
    //{
    //    if (!RedisServer.StudentSession.Exists(input.DeviceCode)) throw Oops.Bah("二维码失效，请刷新");
    //    var LoginRedis = await RedisServer.StudentSession.GetAsync<PassItemLoginRedis>(input.DeviceCode);
    //    var loginResult = new CheckLoginOutput();
    //    if (LoginRedis.IsLogin)
    //    {
    //        var studentItem = await RedisServer.StudentSession.GetAsync<PassItemStudentLoginInfo>(LoginRedis.SessionId);
    //        var student = await _studentRep.FirstOrDefaultAsync(u => u.Id == studentItem.StudentId);
    //        var session = studentItem.SessionId;
    //        loginResult.IsLogin = true;
    //        loginResult.SessionId = session;
    //        loginResult.StudentInfo = student.Adapt<Student>();
    //    }
    //    else
    //    {
    //        loginResult.IsLogin = false;
    //    }
    //    return loginResult;
    //}

    //    /// <summary>
    //    /// 获取学员通关项目
    //    /// </summary>
    //    /// <param name="input"></param>
    //    /// <returns></returns>
    //    [HttpGet("studentpassitem/getstudentpassitem")]
    //    public async Task<PassItemList> GetPassItemList([FromQuery] PassItemInput input)
    //    {
    //        var student = await _studentRep.FirstOrDefaultAsync(r => r.Id == input.StudentId);
    //        if (student == null) { throw Oops.Bah("学员信息不存在 "); }
    //        var isC2 = student.ExamType.Equals("C2");
    //        string c2Filter = isC2 ? " where C2NotNeedPass<>1" : "";
    //        var itemList = await _studentPassItemRep.Context.SqlQueryable<PassItemInfo>($@"select a.projectCategory,a.projectName,a.sort,ifnull(c.PassedCount,0)>=a.PassCount as IsPass,c.PassedCount as PassCount,c.TotalCount  
    //from passitem a left join 
    //(select projectCategory,ProjectName, sum(case when IsPass=1 then 1 else 0 end) as PassedCount,count(1) as TotalCount from studentpassitem where studentid={input.StudentId} and DeviceType={input.DeviceType} group by projectCategory,ProjectName)C
    //on a.ProjectName=c.ProjectName {c2Filter} order by a.sort").ToListAsync();
    //        //itemList = itemList.WhereIF(!student.jcxlNeedPass, r => r.ProjectCategory != "基础训练").WhereIF(!student.km2NeedPass, r => r.ProjectCategory != "科目二训练").WhereIF(!student.km3NeedPass, r => r.ProjectCategory != "科目三训练").ToList();
    //        itemList[0].IsUnLock = true;//默认第一关解锁
    //        var nextItemUnLock = itemList[0].IsPass;
    //        int sort = 1;
    //        itemList[0].Sort = sort;
    //        for (int i = 0; i < itemList.Count; i++)
    //        {
    //            if (i > 0)
    //            {
    //                sort += 1;
    //                itemList[i].Sort = sort;
    //                itemList[i].IsUnLock = nextItemUnLock;
    //                nextItemUnLock = itemList[i].IsPass;//通关解锁下一关
    //            }
    //        }
    //        var result = new PassItemList()
    //        {
    //            StudentId = input.StudentId,
    //            DeviceType = input.DeviceType,
    //            ExamType = student.ExamType,
    //            JCXLNeedPass = (bool)student.jcxlNeedPass,
    //            KM2NeedPass = (bool)student.km2NeedPass,
    //            KM3NeedPass = (bool)student.km3NeedPass,
    //            PassItemInfoList = itemList
    //        };
    //        return result;
    //    }
    ///// <summary>
    ///// 登出客户端
    ///// </summary>
    ///// <param name="input"></param>
    ///// <returns></returns>
    //[HttpPost("studentpassitem/logout")]
    //[StudentApi]
    //public async Task LogoutAsync(StudentSessionSliding input)
    //{
    //    //var loginInfo = _redisClient.Get<PassItemStudentLoginInfo>(input.SessionId);
    //    //var studentId = loginInfo.StudentId;
    //    //await _redisClient.DelAsync(studentId.ToString(), input.SessionId, loginInfo.DeviceCode);

    //    //var studentTrainning = new StudentTrainning()
    //    //{
    //    //    StudentId = loginInfo.StudentId,
    //    //    DeviceType = loginInfo.DeviceType,
    //    //    IsOnline = false,
    //    //};
    //    var studentTrainning = new StudentTrainning()
    //    {
    //        StudentId = UserManager.UserId,
    //        DeviceType = input.DeviceType,
    //        IsOnline = false,
    //    };
    //    var x = await _studentTrainningRep.Context.Storageable(studentTrainning).WhereColumns(r => new { r.StudentId, r.DeviceType }).ToStorageAsync();
    //    x.AsInsertable.ExecuteCommand();//不存在插入
    //    //x.AsUpdateable.IgnoreColumns(x => x.Id).IgnoreColumns(ignoreAllNullColumns: true).ExecuteCommand();//存在更新
    //    x.AsUpdateable.UpdateColumns(x => x.IsOnline).ExecuteCommand();
    //}
    ///// <summary>
    ///// 更新学员当前练习场景
    ///// </summary>
    ///// <param name="input"></param>
    ///// <returns></returns>
    //[HttpPost("studentpassitem/updateSceneName")]
    //public async Task UpdateStudentScene(StudentSceneInput input)
    //{
    //    var studentTrainning = new StudentTrainning()
    //    {
    //        StudentId = input.StudentId,
    //        DeviceType = input.DeviceType,
    //        IsOnline = true,
    //        SceneName = input.SceneName,
    //        ProjectCategory = input.ProjectCategory,
    //        ProjectName = input.ProjectName,
    //    };
    //    var train = await _studentTrainningRep.FirstOrDefaultAsync(r => r.StudentId == input.StudentId && r.DeviceType == input.DeviceType);
    //    if (train != null)
    //    {
    //        train.StudentId = input.StudentId;
    //        train.DeviceType = input.DeviceType;
    //        train.IsOnline = true;
    //        train.SceneName = input.SceneName;
    //        train.ProjectCategory = input.ProjectCategory;
    //        train.ProjectName = input.ProjectName;
    //        await _studentTrainningRep.UpdateAsync(train);
    //    }
    //    else
    //    {
    //        await _studentTrainningRep.InsertAsync(studentTrainning);
    //    }
    //    //await _studentTrainningRep.Context.Storageable(studentTrainning).WhereColumns(r => new { r.StudentId, r.DeviceType }).ExecuteCommandAsync();
    //}
    ///// <summary>
    ///// 获取扣分详情
    ///// </summary>
    ///// <returns></returns>
    //[HttpGet("studentpassitem/deductList")]
    //public dynamic GetDeductList([FromQuery] DeductListInput input)
    //{
    //    return _studentDeductItem.Context.Queryable<StudentDeductItem>().Where(r => r.PassItemId == input.StudentPassItemId).ToList();
    //}
    ///// <summary>
    ///// 获取练习列表
    ///// </summary>
    ///// <param name="input"></param>
    ///// <returns></returns>
    //[HttpGet("studentpassitem/trainlist")]
    //public async Task<dynamic> GetTrainList([FromQuery] StudentTrainningInput input)
    //{
    //    var trainlist = await _studentTrainningRep.Context.Queryable<StudentTrainning>()
    //     .InnerJoin<Student>((st, s) => st.StudentId == s.Id)//多个条件用&&
    //     .WhereIF(!string.IsNullOrEmpty(input.Name), (st, s) => s.Name.Contains(input.Name))
    //     .Where(st => st.DeviceType == input.DeviceType)
    //     .OrderBy((st, s) => st.CreatedTime)
    //     .Select((st, s) => new
    //     {
    //         st.ProjectCategory,
    //         st.ProjectName,
    //         st.SceneName,
    //         st.StudentId,
    //         st.Id,
    //         s.Name,
    //         s.ExamType,
    //         st.DeviceType,
    //         st.JcxlPracticeCount,
    //         JcxlTime = st.JcxlDay == 0 ? st.JcxlTime.ToString() : $"{st.JcxlDay}:{st.JcxlTime}",
    //         st.Km2PracticeCount,
    //         Km2Time = st.Km2Day == 0 ? st.Km2Time.ToString() : $"{st.Km2Day}:{st.Km2Time}",
    //         st.Km3PracticeCount,
    //         Km3Time = st.Km3Day == 0 ? st.Km3Time.ToString() : $"{st.Km3Day}:{st.Km3Time}",
    //         st.IsOnline
    //     })
    //     .ToPagedListAsync(input.PageNo, input.PageSize);

    //    return trainlist.XnPagedResult();
    //}
    //    /// <summary>
    //    /// 获取个人训练报表
    //    /// </summary>
    //    /// <param name="input"></param>
    //    /// <returns></returns>
    //    [HttpGet("studentpassitem/trainreport")]
    //    public async Task<dynamic> GetStudentTrainReport([FromQuery] StudentTrainReportInput input)
    //    {
    //        var studentPassRate = await _studentRep.Context.SqlQueryable<StudentPassRate>($@"select s.Id as StudentId,s.Name,s.Phone,sp.StartTime,sp.totalTrainTime,sp.passRate from student s
    //left join (select Max(studentId) as StudentId,MIN(StartTime) as StartTime,SEC_TO_TIME(SUM(TIME_TO_SEC(trainTime))) as totalTrainTime,sum(case when IsPass=1 then 1 else 0 end)*100/count(*) as passRate
    //  from studentpassitem where studentid={input.StudentId} and ProjectCategory='{input.ProjectCategory}' and deviceType={input.DeviceType})sp 
    //on s.id=sp.StudentId where s.Id={input.StudentId}").FirstAsync();
    //        var student = await _studentRep.FirstOrDefaultAsync(r => r.Id == input.StudentId);
    //        if (student == null) { throw Oops.Bah("学员信息不存在 "); }
    //        var isC2 = student.ExamType.Equals("C2");
    //        string c2Filter = isC2 ? " and C2NotNeedPass<>1" : "";
    //        var trainRecords = await _passItemRep.Context.SqlQueryable<TrainRecord>($@"select c.studentid,a.projectName,c.TrainTime,ifnull(c.PassedCount,0)>=a.PassCount as IsPass,c.PassedCount as PassCount,c.TotalCount as TrainCount,
    //case when c.TotalCount<=0 then 0 else c.PassedCount*100/TotalCount end as PassRate
    //from passitem a left join 
    //(select studentid,projectCategory,ProjectName, sum(case when IsPass=1 then 1 else 0 end) as PassedCount,count(1) as TotalCount,SEC_TO_TIME(SUM(TIME_TO_SEC(trainTime))) as TrainTime from studentpassitem 
    //where projectCategory='{input.ProjectCategory}' and studentid={input.StudentId} and DeviceType={input.DeviceType} 
    //group by studentid,projectCategory,ProjectName)C
    //on a.ProjectName=c.ProjectName where c.studentid='{input.StudentId}' {c2Filter} order by a.sort").ToListAsync();
    //        var deductList = await _studentDeductItem.Context.Queryable<StudentDeductItem>()
    //            .GroupBy(x => new { x.DeductItem, x.ProjectName })
    //            .Where(x => x.StudentId == input.StudentId && x.ProjectCategory == input.ProjectCategory && x.DeviceType == input.DeviceType)
    //            .Select(x => new { ProjectName = x.ProjectName, ErrorName = x.DeductItem, ErrorCount = SqlFunc.AggregateCount(x.DeductItem) })
    //            .OrderBy(x => x.ErrorCount, OrderByType.Desc)
    //            .ToListAsync();//查询要优化
    //        var StudentTrainReportOutput = new StudentTrainReportOutput()
    //        {
    //            studentPassRate = studentPassRate,
    //            trainRecords = trainRecords, 
    //            trainErrAnalies = deductList.Adapt<List<TrainErrAnaly>>()
    //        };

    //        return StudentTrainReportOutput;
    //    }
    ///// <summary>
    ///// 定时清除训练在线状态
    ///// </summary>
    ///// <returns></returns>
    //[HttpGet("studentpassitem/cleartrainsession")]
    //public async Task ClearTrainingSession()
    //{
    //    var onlineTrain = await _studentTrainningRep.Where(r => r.IsOnline).ToListAsync();
    //    foreach (var item in onlineTrain)
    //    {
    //        if (!await _redisClient.ExistsAsync(item.SessionId))
    //        {
    //            item.IsOnline = false;
    //            item.SessionId = null;
    //            await _studentTrainningRep.UpdateAsync(item);
    //        }
    //    }
    //}
    ///// <summary>
    ///// 设备是否可使用
    ///// </summary>
    ///// <param name="input"></param>
    ///// <returns></returns>
    //[HttpGet("studentpassitem/getdevicestate")]
    //public async Task<bool> GetDeviceState([FromQuery] DeviceStateInput input)
    //{
    //    var value = await _sysConfigService.GetConfigCache(input.SchoolName);
    //    bool.TryParse(value, out bool state);
    //    return state;
    //}
    ///// <summary>
    ///// 人脸登记
    ///// </summary>
    ///// <param name="input"></param>
    ///// <returns></returns>
    //[HttpPost("studentpassitem/saveface")]
    //public async Task<dynamic> SaveFace(SaveFaceInput input)
    //{
    //    string session = input.SessionId;

    //    string face = input.Face.Replace(' ', '+');
    //    if (!await _redisClient.ExistsAsync(input.SessionId))
    //        throw Oops.Bah("登录信息已过期");
    //    var loginInfo = _redisClient.Get<PassItemStudentLoginInfo>(input.SessionId);
    //    var student = await _studentRep.FirstOrDefaultAsync(r => r.Id == loginInfo.StudentId);

    //    if (student.Face != null)
    //        throw Oops.Bah("此手机号已经登记过人脸信息了");

    //    //百度云人脸检测
    //    //var isCheck = await new BaiduFace(_sysConfigService).CheckFace(face);
    //    //if (isCheck)
    //    //{
    //    student.Face = face;
    //    await _studentRep.UpdateAsync(student);
    //    //}
    //    //else
    //    //{ 
    //    //    return false;
    //    //}
    //    return true;
    //}
    ///// <summary>
    ///// 人脸识别对比
    ///// </summary>
    ///// <param name="input"></param>
    ///// <returns></returns>
    //[HttpPost("studentpassitem/compareface")]
    //public async Task<dynamic> CompareFace(SaveFaceInput input)
    //{
    //    string session = input.SessionId;

    //    string face = input.Face.Replace(' ', '+');
    //    if (!await _redisClient.ExistsAsync(input.SessionId))
    //        throw Oops.Bah("登录信息已过期");
    //    var loginInfo = _redisClient.Get<PassItemStudentLoginInfo>(input.SessionId);
    //    var student = await _studentRep.FirstOrDefaultAsync(r => r.Id == loginInfo.StudentId);

    //    if (student.Face == null)
    //        throw Oops.Bah("此手机号还未登记过人脸信息");

    //    string regFace = student.Face;

    //    //百度云人脸比对
    //    CompareFaceInput compareFaceInput = new CompareFaceInput() { Face1 = face, Face2 = regFace };
    //    bool isComparePass = true;//先默认返回true  //await new BaiduFace(_sysConfigService).CompareFace(compareFaceInput);
    //    return isComparePass;
    //}
    ///// <summary>
    ///// 检查人脸是否已登记
    ///// </summary>
    ///// <param name="input"></param>
    ///// <returns></returns>
    //[HttpGet("studentpassitem/checkfaceisreg")]
    //public async Task<bool> CheckFaceIsReg([FromQuery] FaceIsRegInput input)
    //{
    //    if (!await _redisClient.ExistsAsync(input.SessionId))
    //        throw Oops.Bah("登录信息已过期");
    //    var loginInfo = _redisClient.Get<PassItemStudentLoginInfo>(input.SessionId);
    //    var student = await _studentRep.FirstOrDefaultAsync(r => r.Id == loginInfo.StudentId);
    //    return !string.IsNullOrEmpty(student.Face);
    //}
}

