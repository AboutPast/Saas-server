using Furion.DatabaseAccessor;
using Magic.Application;
using Magic.Application.Entity;
using Magic.Core.Util;

/// <summary>
/// 学员分教练
/// </summary>
[ApiDescriptionSettings("Application", Name = "studentallocate", Order = 100)]
public class StudentAllocateService : IStudentAllocateService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<StudentAllocate> _studentAllocateRep;
    private readonly SqlSugarRepository<Student> _studentRep;
    private readonly SqlSugarRepository<SysUser> _sysUserRep;
    private readonly SqlSugarRepository<SysOauthUser> _sysOauthUserRep;
    private readonly SqlSugarRepository<StudentAllocate_Setting> _studentAllocate_SettingRep;
    private readonly SqlSugarRepository<Exam> _examRep;
    private readonly SqlSugarRepository<StudentAddress> _studentAddressRep;

    public StudentAllocateService(
        SqlSugarRepository<StudentAllocate> sqlSugarRep,
        SqlSugarRepository<Student> studentRep,
        SqlSugarRepository<SysUser> sysUserRep,
        SqlSugarRepository<SysOauthUser> sysOauthUserRep,
        SqlSugarRepository<StudentAllocate_Setting> studentAllocate_SettingRep,
        SqlSugarRepository<Exam> examRep,
        SqlSugarRepository<StudentAddress> studentAddressRep
    )
    {
        _studentAllocateRep = sqlSugarRep;
        _studentRep = studentRep;
        _sysUserRep = sysUserRep;
        _sysOauthUserRep = sysOauthUserRep;
        _studentAllocate_SettingRep = studentAllocate_SettingRep;
        _examRep = examRep;
        _studentAddressRep = studentAddressRep;
    }

    /// <summary>
    /// 增加分配记录
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/studentallocate/add")]
    public async Task AddStudentAllocate(List<StudentAllocate> input)
    {
        var studentAllocate = input.Adapt<List<StudentAllocate>>();
        var x = await _studentAllocateRep
            .Context.Storageable(studentAllocate)
            .WhereColumns(r => new
            {
                r.StudentId,
                r.Subject,
                r.DeviceType
            })
            .ToStorageAsync();
        await x.AsInsertable.ExecuteCommandAsync();

        var inserList = x.InsertList.Select(u => u.Item).ToList();
        await UpdateStudent(inserList, true);
    }

    /// <summary>
    /// 更新学员信息
    /// </summary>
    /// <param name="studentAllocate"></param>
    ///  <param name="isAllocate"></param>
    /// <returns></returns>
    private async Task UpdateStudent(List<StudentAllocate> studentAllocate, bool isAllocate)
    {
        var subjectToStudentIds = new Dictionary<string, List<long>>
        {
            { "SimulateKm2Allocate", new List<long>() },
            { "SimulateKm3Allocate", new List<long>() },
            { "Km2Allocate", new List<long>() },
            { "Km3Allocate", new List<long>() }
        };

        foreach (var item in studentAllocate)
        {
            if (item.Subject == Subject.科目二 && item.DeviceType == 0) subjectToStudentIds["SimulateKm2Allocate"].Add(item.StudentId);
            if (item.Subject == Subject.科目三 && item.DeviceType == 0) subjectToStudentIds["SimulateKm3Allocate"].Add(item.StudentId);
            if (item.Subject == Subject.科目二 && item.DeviceType == 1) subjectToStudentIds["Km2Allocate"].Add(item.StudentId);
            if (item.Subject == Subject.科目三 && item.DeviceType == 1) subjectToStudentIds["Km3Allocate"].Add(item.StudentId);
        }

        HashSet<long> studentIds = new HashSet<long>(); // 使用 HashSet 以确保唯一性  
        foreach (var item in subjectToStudentIds)
        {
            studentIds.UnionWith(item.Value);   
        }
        var students = await _studentRep.Context.Queryable<Student>()
            .Where(u => studentIds.Contains(u.Id))
            .ToListAsync();

        foreach (var student in students)
        {
            if (subjectToStudentIds["SimulateKm2Allocate"].Contains(student.Id)) student.SimulateKm2Allocate = isAllocate;
            if (subjectToStudentIds["SimulateKm3Allocate"].Contains(student.Id)) student.SimulateKm3Allocate = isAllocate;
            if (subjectToStudentIds["Km2Allocate"].Contains(student.Id)) student.Km2Allocate = isAllocate;
            if (subjectToStudentIds["Km3Allocate"].Contains(student.Id)) student.Km3Allocate = isAllocate;
        }
        await _studentRep.UpdateAsync(students);
    }

    /// <summary>
    /// 删除分配记录
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/studentallocate/delete")]
    public async Task DeleteStudentAllocate(DeleteStudentAllocateInput input)
    {
        var studentAllocate = await _studentAllocateRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        await _studentAllocateRep.DeleteAsync(studentAllocate);
        await UpdateStudent(new List<StudentAllocate> { studentAllocate }, false);
    }

    /// <summary>
    /// 获取分配信息
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/studentallocate/detail")]
    public async Task<dynamic> GetStudentAllocate([FromQuery] QueryStudentAllocateInput input)
    {
        return await _studentAllocateRep.FirstOrDefaultAsync(u => u.Id == input.Id);
    }

    /// <summary>
    /// 获取学生未分配列表
    /// </summary>
    /// <param name="input"></param>
    [HttpGet("/studentallocate/list")]
    public async Task<object> QueryStudentAllocatePageList([FromQuery] StudentAllocateInput input)
    {
        var student = await _studentRep.Queryable
            .LeftJoin<StudentAddress>((s, sa) => sa.StudentId == s.Id)
/*            .Where(
                (s, sa) =>
                    SqlFunc
                        .Subqueryable<StudentAllocate>()
                        .Where(sa =>
                            sa.StudentId == s.Id
                            && sa.Subject == input.Subject
                            && sa.DeviceType == input.DeviceType
                        )
                        .NotAny()
            )*/
            .Where((s, sa) => s.State == StudentState.在训)
            .WhereIF(input.Subject == Subject.科目二 && input.DeviceType == 0, (s, sa) => s.SimulateKm2Allocate == false)
            .WhereIF(input.Subject == Subject.科目三 && input.DeviceType == 0, (s, sa) => s.SimulateKm3Allocate == false)
            .WhereIF(input.Subject == Subject.科目二 && input.DeviceType == 1, (s, sa) => s.Km2Allocate == false)
            .WhereIF(input.Subject == Subject.科目三 && input.DeviceType == 1, (s, sa) => s.Km3Allocate == false)
            .WhereIF(input.ExamOneState != null, (s, sa) => s.ExamOneState == input.ExamOneState)
            .WhereIF(input.ExamTwoState != null, (s, sa) => s.ExamTwoState == input.ExamTwoState)
            .WhereIF(input.ExamThreeState != null,(s, sa) => s.ExamThreeState == input.ExamThreeState)
            .WhereIF(input.ExamFourState != null, (s, sa) => s.ExamFourState == input.ExamFourState)
            .WhereIF(!string.IsNullOrEmpty(input.ExamType), (s, sa) => s.ExamType == input.ExamType)
            .WhereIF(!string.IsNullOrEmpty(input.SearchValue),(s, sa) =>s.Name.Contains(input.SearchValue)|| s.CardId.Contains(input.SearchValue)|| s.Phone.Contains(input.SearchValue))
            .WhereIF(input.OrgId != null, (s, sa) => s.OrgId == input.OrgId)
            .WhereIF(input.BeginDate != null,(s, sa) => s.SignDate >= input.BeginDate.Value.Date)
            .WhereIF(input.EndDate != null,(s, sa) => s.SignDate < input.EndDate.Value.Date.AddDays(1))
            .WhereIF(input.ExamDate.HasValue && input.Subject == Subject.科目二,(s, sa) => s.ExamTwoDate == input.ExamDate)
            .WhereIF(input.ExamDate.HasValue && input.Subject == Subject.科目三,(s, sa) => s.ExamThreeDate == input.ExamDate)
            .WhereIF(input.IsBookExam && input.Subject == Subject.科目二,(s, sa) => s.ExamTwoDate >= DateTime.Now.Date)
            .WhereIF(input.IsBookExam && input.Subject == Subject.科目三,(s, sa) => s.ExamThreeDate >= DateTime.Now.Date)
            .WhereIF(!string.IsNullOrEmpty(input.StreetTown),(s, sa) =>sa.StreetTown.Contains(input.StreetTown)|| sa.Site.Contains(input.StreetTown)|| sa.PickupLocation.Contains(input.StreetTown))
            .OrderByDescending((s, sa) => s.Id)
            .Distinct()
            .Select(
                (s, sa) =>
                    new QueryAllocateOutPut()
                    {
                        Name = s.Name,
                        CreatedTime = s.CreatedTime,
                        StudentId = s.Id,
                        IsAllocate = input.IsAllocate,
                        CardId = s.CardId,
                        Phone = s.Phone,
                        ExamType = s.ExamType,
                        OrgId = s.OrgId,
                        Sex = s.Sex,
                        ExamOneState = s.ExamOneState,
                        ExamTwoState = s.ExamTwoState,
                        ExamThreeState = s.ExamThreeState,
                        ExamFourState = s.ExamFourState,
                        SignDate = s.SignDate,
                        ExamDate = input.Subject == Subject.科目二 ? s.ExamTwoDate : s.ExamThreeDate,
                        //StreetTown = sa.Site == "无" ? $"{sa.StreetTown}{sa.PickupLocation}" : $"{sa.StreetTown}{sa.Site}{sa.PickupLocation}",
                        StreetTown = SqlFunc.IIF(sa.Site == "无", sa.StreetTown + sa.PickupLocation, sa.StreetTown + sa.Site + sa.PickupLocation)
                    }
        )
            .ToPagedListAsync(input.PageNo, input.PageSize);
        return student.XnPagedResult();
    }

    /// <summary>
    /// 新获取学生未分配列表(未完成)
    /// </summary>
    /// <param name="input"></param>
    [HttpGet("/studentallocate/list1")]
    public async Task<object> QueryStudentAllocatePageList1([FromQuery] StudentAllocateInput input)
    {
        var student = await _studentAllocateRep
            .Context.Queryable<Student>()
            .LeftJoin<StudentAddress>((s, sa) => sa.StudentId == s.Id)
            .Where(
                (s, sa) =>
                    SqlFunc
                        .Subqueryable<StudentAllocate>()
                        .Where(sa =>
                            sa.StudentId == s.Id
                            && sa.Subject == input.Subject
                            && sa.DeviceType == input.DeviceType
                        )
                        .NotAny()
            )
            .WhereIF(input.ExamOneState != null, (s, sa) => s.ExamOneState == input.ExamOneState)
            .WhereIF(input.ExamTwoState != null, (s, sa) => s.ExamTwoState == input.ExamTwoState)
            .WhereIF(
                input.ExamThreeState != null,
                (s, sa) => s.ExamThreeState == input.ExamThreeState
            )
            .WhereIF(input.ExamFourState != null, (s, sa) => s.ExamFourState == input.ExamFourState)
            .WhereIF(!string.IsNullOrEmpty(input.ExamType), (s, sa) => s.ExamType == input.ExamType)
            .WhereIF(
                !string.IsNullOrEmpty(input.SearchValue),
                (s, sa) =>
                    s.Name.Contains(input.SearchValue)
                    || s.CardId.Contains(input.SearchValue)
                    || s.Phone.Contains(input.SearchValue)
            )
            .WhereIF(input.OrgId != null, (s, sa) => s.OrgId == input.OrgId)
            .WhereIF(input.BeginDate != null, (s, sa) => s.SignDate >= input.BeginDate.Value.Date)
            .WhereIF(input.EndDate != null, (s, sa) => s.SignDate < input.EndDate.Value.Date.AddDays(1))
            .WhereIF(
                input.ExamDate.HasValue && input.Subject == Subject.科目二,
                (s, sa) => s.ExamTwoDate == input.ExamDate
            )
            .WhereIF(
                input.ExamDate.HasValue && input.Subject == Subject.科目三,
                (s, sa) => s.ExamThreeDate == input.ExamDate
            )
            .WhereIF(
                input.IsBookExam && input.Subject == Subject.科目二,
                (s, sa) => s.ExamTwoDate >= DateTime.Now.Date
            )
            .WhereIF(
                input.IsBookExam && input.Subject == Subject.科目三,
                (s, sa) => s.ExamThreeDate >= DateTime.Now.Date
            )
            .WhereIF(
                !string.IsNullOrEmpty(input.StreetTown),
                (s, sa) =>
                    sa.StreetTown.Contains(input.StreetTown)
                    || sa.Site.Contains(input.StreetTown)
                    || sa.PickupLocation.Contains(input.StreetTown)
            )
            .OrderByDescending((s, sa) => s.Id)
            .Distinct()
            .Select(
                (s, sa) =>
                    new QueryAllocateOutPut()
                    {
                        Name = s.Name,
                        CreatedTime = s.CreatedTime,
                        StudentId = s.Id,
                        IsAllocate = input.IsAllocate,
                        CardId = s.CardId,
                        Phone = s.Phone,
                        ExamType = s.ExamType,
                        OrgId = s.OrgId,
                        Sex = s.Sex,
                        ExamOneState = s.ExamOneState,
                        ExamTwoState = s.ExamTwoState,
                        ExamThreeState = s.ExamThreeState,
                        ExamFourState = s.ExamFourState,
                        SignDate = s.SignDate,
                        ExamDate = input.Subject == Subject.科目二 ? s.ExamTwoDate : s.ExamThreeDate,
                        StreetTown = sa.StreetTown + sa.Site + sa.PickupLocation,
                    }
            )
            .ToPagedListAsync(input.PageNo, input.PageSize);
        return student.XnPagedResult();
    }

    /// <summary>
    /// 导出学生未分配列表
    /// </summary>
    /// <param name="input"></param>
    [HttpGet("/unassigned/export")]
    public async Task<dynamic> UnassignedExport([FromQuery] StudentAllocateInput input)
    {
        var student = await _studentAllocateRep
            .Context.Queryable<Student>()
            .LeftJoin<StudentAddress>((s, sa) => sa.StudentId == s.Id)
            .LeftJoin<SysOrg>((s, sa, o) => o.Id == s.OrgId)
/*            .Where(
                (s, sa) =>
                    SqlFunc
                        .Subqueryable<StudentAllocate>()
                        .Where(sa =>
                            sa.StudentId == s.Id
                            && sa.Subject == input.Subject
                            && sa.DeviceType == input.DeviceType
                        )
                        .NotAny()
            )*/
            .Where((s, sa, o) => s.State == StudentState.在训)
            .WhereIF(input.Subject == Subject.科目二 && input.DeviceType == 0, (s, sa, o) => s.SimulateKm2Allocate == false)
            .WhereIF(input.Subject == Subject.科目三 && input.DeviceType == 0, (s, sa, o) => s.SimulateKm3Allocate == false)
            .WhereIF(input.Subject == Subject.科目二 && input.DeviceType == 1, (s, sa, o) => s.Km2Allocate == false)
            .WhereIF(input.Subject == Subject.科目三 && input.DeviceType == 1, (s, sa, o) => s.Km3Allocate == false)
            .WhereIF(input.ExamOneState != null, (s, sa, o) => s.ExamOneState == input.ExamOneState)
            .WhereIF(input.ExamTwoState != null, (s, sa, o) => s.ExamTwoState == input.ExamTwoState)
            .WhereIF(input.ExamThreeState != null, (s, sa, o) => s.ExamThreeState == input.ExamThreeState)
            .WhereIF(input.ExamFourState != null, (s, sa, o) => s.ExamFourState == input.ExamFourState)
            .WhereIF(!string.IsNullOrEmpty(input.ExamType), (s, sa, o) => s.ExamType == input.ExamType)
            .WhereIF(!string.IsNullOrEmpty(input.SearchValue), (s, sa, o) => s.Name.Contains(input.SearchValue) || s.CardId.Contains(input.SearchValue) || s.Phone.Contains(input.SearchValue))
            .WhereIF(input.OrgId != null, (s, sa, o) => s.OrgId == input.OrgId)
           .WhereIF(input.BeginDate != null, (s, sa) => s.SignDate >= input.BeginDate.Value.Date)
            .WhereIF(input.EndDate != null, (s, sa) => s.SignDate < input.EndDate.Value.Date.AddDays(1))
            .WhereIF(input.ExamDate.HasValue && input.Subject == Subject.科目二, (s, sa, o) => s.ExamTwoDate == input.ExamDate)
            .WhereIF(input.ExamDate.HasValue && input.Subject == Subject.科目三, (s, sa, o) => s.ExamThreeDate == input.ExamDate)
            .WhereIF(input.IsBookExam && input.Subject == Subject.科目二, (s, sa, o) => s.ExamTwoDate >= DateTime.Now.Date)
            .WhereIF(input.IsBookExam && input.Subject == Subject.科目三, (s, sa, o) => s.ExamThreeDate >= DateTime.Now.Date)
            .WhereIF(!string.IsNullOrEmpty(input.StreetTown), (s, sa, o) => sa.StreetTown.Contains(input.StreetTown) || sa.Site.Contains(input.StreetTown) || sa.PickupLocation.Contains(input.StreetTown))
            .OrderByDescending((s, sa, o) => s.Id)
            .Distinct()
            .Select(
                (s, sa, o) =>
                    new UnassignedExportOutput()
                    {
                        Name = s.Name,
                        Phone = s.Phone,
                        ExamType = s.ExamType,
                        Org = o.Name,
                        Sex = s.Sex,
                        ExamDate = input.Subject == Subject.科目二 ? s.ExamTwoDate : s.ExamThreeDate,
                        StreetTown = sa.StreetTown + sa.Site + sa.PickupLocation,
                    }
            )
            .ToListAsync();
        if (!student.Any())
            throw Oops.Bah("没有数据");
        var memoryStream = new MemoryStream();
        memoryStream.SaveAs(student);
        memoryStream.Seek(0, SeekOrigin.Begin);
        return await Task.FromResult(
            new FileStreamResult(
                memoryStream,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
            )
            {
                FileDownloadName = "未分配学生记录.xlsx"
            }
        );
    }

    /// <summary>
    /// 更新分配信息
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/studentallocate/edit")]
    public async Task UpdateStudentAllocate(UpdateStudentAllocateInput input)
    {
        var allocate = await _studentAllocateRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        if (allocate == null)
            throw Oops.Bah(ErrorCode.A0001);

        var coach = await _studentAllocateRep
            .Context.Queryable<SysUser>()
            .FirstAsync(r => r.Id == allocate.CoachId);
        var coachName = coach != null ? coach.Name : allocate.CoachId.ToString();
        input.Remark = allocate.Remark + $"由教练【{coachName}】更换过来，{input.Remark}；";
        var studentAllocate = input.Adapt<StudentAllocate>();
        await _studentAllocateRep
            .AsUpdateable(studentAllocate)
            .IgnoreColumns(ignoreAllNullColumns: true)
            .ExecuteCommandAsync();
    }

    /// <summary>
    /// 获取教练列表
    /// </summary>
    /// <returns></returns>
    [HttpPost("/studentallocate/getCoachList")]
    public async Task<dynamic> GetCoachList(UserInput input)
    {
        var searchValue = input.SearchValue;
        var users = await _sysUserRep
            .Context.Queryable<SysUser, SysOrg>(
                (u, o) =>
                    new JoinQueryInfos(
                        JoinType.Inner,
                        u.OrgId == o.Id
                    )
            )
            .WhereIF(
                !string.IsNullOrWhiteSpace(searchValue),
                (u, o) =>
                    u.Account.Contains(input.SearchValue.Trim())
                    || u.Name.Contains(input.SearchValue.Trim())
                    || u.Phone.Contains(input.SearchValue.Trim())
            )
            .WhereIF(
                input.OrgId > 0,
                (u, o) => u.OrgId == input.OrgId || o.Pids.Contains(input.OrgId.ToString())
            )
            .WhereIF(
                Enum.IsDefined(typeof(CommonStatus), input.SearchStatus),
                (u, o) => u.Status == input.SearchStatus
            )
            .WhereIF(
                input.ExamTypes != null && input.ExamTypes.Length > 0,
                u =>
                    u.Id
                    == SqlFunc
                        .Subqueryable<SysUserExamType>()
                        .Where(s => s.UserId == u.Id && input.ExamTypes.Contains(s.ExamType))
                        .Select(s => s.UserId)
            )
            .WhereIF(
                input.TeachCourses != null,
                u =>
                    u.Id
                    == SqlFunc
                        .Subqueryable<SysUserTeachCourse>()
                        .Where(s => s.UserId == u.Id && input.TeachCourses.Contains(s.TeachCourse))
                        .Select(s => s.UserId)
            )
            .Where(
                (u, o) =>
                    u.AdminType == AdminType.None
                    && u.IsCoach
                    && !u.IsDeleted
                    && u.Status == CommonStatus.ENABLE
            )
            .Select(u => new GetCoachListOutput
            {
                ExamTypes = SqlFunc
                    .Subqueryable<SysUserExamType>()
                    .Where(z => z.UserId == u.Id)
                    .SelectStringJoin(z => z.ExamType, ","),
                TeachCourses = SqlFunc
                    .Subqueryable<SysUserTeachCourse>()
                    .Where(z => z.UserId == u.Id)
                    .SelectStringJoin(z => z.TeachCourse, ","),
                Name = u.Name,
                Email = u.Email,
                Phone = u.Phone,
                Tel = u.Tel,
                Status = u.Status,
                //TenantId = u.TenantId,
                Id = u.Id,
/*                StudentCount = SqlFunc
                    .Subqueryable<StudentAllocate>()
                    .Where(s => s.CoachId == u.Id)
                    .Count()*/
            })
            //.ToDataFilter("u", "Id", FilterType.User)
            .ToPagedListAsync(input.PageNo, input.PageSize);

        HashSet<long> userIds = new HashSet<long>(); // 使用 HashSet 以确保唯一性  
        foreach (var item in users.Items)
        {
            userIds.Add(item.Id);
        }

        var studentCountList = await _studentAllocateRep.Context.Queryable<StudentAllocate>()
            .LeftJoin<Student>((sa, s) => s.Id == sa.StudentId)
            .Where((sa, s) => s.State == StudentState.在训)
            .Where((sa, s) => userIds.Contains(sa.CoachId))
            .GroupBy((sa, s) => sa.CoachId)
            .Select((sa, s) => new
            {
                CoachId = sa.CoachId,
                StudentCount = SqlFunc.AggregateCount(s.Id)
            })
            .ToListAsync();
        foreach (var item in users.Items)
        {
            var studnetCount = studentCountList.Find(u => u.CoachId == item.Id)?.StudentCount;
            if (studnetCount is null) continue;
            item.StudentCount = (int)studnetCount;
        }
        return users.XnPagedResult();
    }

    /// <summary>
    /// 获取分教练列表
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/studentallocate/getAllocateList")]
    public async Task<object> QueryAllocatePageList([FromQuery] QueryAllocatePageInput input)
    {
        /*        var allocate = await _studentAllocateRep.Context.Queryable<StudentAllocate>()
                    .InnerJoin<Student>((sa, s) => sa.StudentId == s.Id && (s.ExamFourState == null || s.ExamFourState == false))
                    .LeftJoin<SysUser>((sa, s, u) => u.Id == sa.CoachId)
                    .LeftJoin<SysOauthUser>((sa, s, u, su) => su.UserId == s.Id && su.IsDeleted == false)
                    .LeftJoin<ShiftStreetTown>((sa, s, u, su, st) => st.Id == su.StreetTown_Id)
                    .LeftJoin<ShiftSite>((sa, s, u, su, st, ss) => ss.Id == su.Site_Id)
                    .WhereIF(input.Subject != null, (sa, s, u, su, st, ss) => sa.Subject == input.Subject)
                    .WhereIF(input.DeviceType != null, (sa, s, u, su, st, ss) => sa.DeviceType == input.DeviceType)
                    .WhereIF(!string.IsNullOrEmpty(input.ExamType), (sa, s, u, su, st, ss) => s.ExamType == input.ExamType)
                    .WhereIF(input.OrgId != null, (sa, s, u, su, st, ss) => s.OrgId == input.OrgId)
                    .WhereIF(!string.IsNullOrEmpty(input.CoachName), (sa, s, u, su, st, ss) => u.Name.Contains(input.CoachName))
                    .WhereIF(!string.IsNullOrEmpty(input.SearchValue), (sa, s, u, su, st, ss) => s.Name.Contains(input.SearchValue) || s.CardId.Contains(input.SearchValue) || s.Phone.Contains(input.SearchValue))
                    .WhereIF(!string.IsNullOrEmpty(input.StreetTown), (sa, s, u, su, st, ss) => st.Name.Contains(input.StreetTown) || ss.Name.Contains(input.StreetTown) || su.PickupLocation.Contains(input.StreetTown))
                    .WhereIF(input.StartExamDate.HasValue && input.EndExamDate.HasValue, (sa, s, u, su, st, ss) =>
                    (sa.Subject == Subject.科目二 && s.ExamTwoDate >= input.StartExamDate && s.ExamTwoDate <= input.EndExamDate) ||
                    (sa.Subject == Subject.科目三 && s.ExamThreeDate >= input.StartExamDate && s.ExamThreeDate <= input.EndExamDate))
                    .OrderByDescending((sa, s, u, su, st, ss) => s.CreatedTime)
                    .Select((sa, s, u, su, st, ss) => new QueryAllocateListOutPut()
                    {

                        Name = s.Name,
                        CreatedTime = s.CreatedTime,
                        StudentId = s.Id,
                        IsAllocate = input.IsAllocate,
                        CardId = s.CardId,
                        Phone = s.Phone,
                        ExamType = s.ExamType,
                        OrgId = s.OrgId,
                        Sex = s.Sex,
                        ExamOneState = s.ExamOneState,
                        ExamTwoState = s.ExamTwoState,
                        ExamThreeState = s.ExamThreeState,
                        ExamFourState = s.ExamFourState,
                        ExamDate = sa.Subject == Subject.科目二 ? s.ExamTwoDate : s.ExamThreeDate,
                        SignDate = s.SignDate,
                        Id = sa.Id,
                        CoachId = sa.CoachId,
                        DeviceType = (int)sa.DeviceType,
                        CoachName = u.Name,
                        Subject = sa.Subject,
                        Remark = sa.Remark,
                        StreetTown = st.Name + ss.Name + su.PickupLocation
                    })
                    .ToPagedListAsync(input.PageNo, input.PageSize);
                return allocate.XnPagedResult();*/
        var allocate = await _studentAllocateRep
            .Context.Queryable<StudentAllocate>()
            .InnerJoin<Student>(
                (sa, s) =>
                    sa.StudentId == s.Id && (s.ExamFourState == null || s.ExamFourState == false)
            )
            .LeftJoin<SysUser>((sa, s, u) => u.Id == sa.CoachId)
            .LeftJoin<StudentAddress>((sa, s, u, sta) => sta.StudentId == s.Id)
            .WhereIF(input.Subject != null, (sa, s, u, sta) => sa.Subject == input.Subject)
            .WhereIF(input.DeviceType != null, (sa, s, u, sta) => sa.DeviceType == input.DeviceType)
            .WhereIF(
                !string.IsNullOrEmpty(input.ExamType),
                (sa, s, u, sta) => s.ExamType == input.ExamType
            )
            .WhereIF(input.OrgId != null, (sa, s, u, sta) => s.OrgId == input.OrgId)
            .WhereIF(
                !string.IsNullOrEmpty(input.CoachName),
                (sa, s, u, sta) => u.Name.Contains(input.CoachName)
            )
            .WhereIF(
                !string.IsNullOrEmpty(input.SearchValue),
                (sa, s, u, sta) =>
                    s.Name.Contains(input.SearchValue)
                    || s.CardId.Contains(input.SearchValue)
                    || s.Phone.Contains(input.SearchValue)
            )
            .WhereIF(
                !string.IsNullOrEmpty(input.StreetTown),
                (sa, s, u, sta) =>
                    sta.StreetTown.Contains(input.StreetTown)
                    || sta.Site.Contains(input.StreetTown)
                    || sta.PickupLocation.Contains(input.StreetTown)
            )
            .WhereIF(
                input.StartExamDate.HasValue && input.EndExamDate.HasValue,
                (sa, s, u, sta) =>
                    (
                        sa.Subject == Subject.科目二
                        && s.ExamTwoDate >= input.StartExamDate
                        && s.ExamTwoDate <= input.EndExamDate
                    )
                    || (
                        sa.Subject == Subject.科目三
                        && s.ExamThreeDate >= input.StartExamDate
                        && s.ExamThreeDate <= input.EndExamDate
                    )
            )
            .OrderByDescending((sa, s, u, sta) => s.CreatedTime)
            .Select(
                (sa, s, u, sta) =>
                    new QueryAllocateListOutPut()
                    {
                        Name = s.Name,
                        CreatedTime = s.CreatedTime,
                        StudentId = s.Id,
                        IsAllocate = input.IsAllocate,
                        CardId = s.CardId,
                        Phone = s.Phone,
                        ExamType = s.ExamType,
                        OrgId = s.OrgId,
                        Sex = s.Sex,
                        ExamOneState = s.ExamOneState,
                        ExamTwoState = s.ExamTwoState,
                        ExamThreeState = s.ExamThreeState,
                        ExamFourState = s.ExamFourState,
                        ExamDate = sa.Subject == Subject.科目二 ? s.ExamTwoDate : s.ExamThreeDate,
                        SignDate = s.SignDate,
                        Id = sa.Id,
                        CoachId = sa.CoachId,
                        DeviceType = (int)sa.DeviceType,
                        CoachName = u.Name,
                        Subject = sa.Subject,
                        Remark = sa.Remark,
                        StreetTown = sta.StreetTown + sta.Site + sta.PickupLocation
                    }
            )
            .ToPagedListAsync(input.PageNo, input.PageSize);
        return allocate.XnPagedResult();
    }

    /// <summary>
    /// 一键分配
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/studentallocate/onekeyAllocate")]
    public async Task<string> OneKeyAllocate(OneKeyAllocateInput input)
    {
        int successCount = 0;
        int failCount = 0;
        #region 可分配教练列表获取
        var coachList = new List<AllocateCoach>();
        var newAllcateList = new List<StudentAllocate>();
        string teachCourse = string.Empty;
        switch (input.Subject)
        {
            case Subject.科目二:
                teachCourse = input.DeviceType == 1 ? "1" : "2";
                break;
            case Subject.科目三:
                teachCourse = input.DeviceType == 1 ? "3" : "4";
                break;
        }

        if (input.CoachIds.Count() <= 0)
        {
            //全部教练
            coachList = await _sysUserRep
                .Context.Queryable<SysUser>()
                .Includes(u => u.SysUserExamTypes)
                .Includes(u => u.SysUserTeachCourses)
                .Where(u => u.IsCoach && u.Status == CommonStatus.ENABLE && !u.IsDeleted)
                .Select(u => new AllocateCoach()
                {
                    CoachId = u.Id,
                    Phone = u.Phone,
                    StudentCount = SqlFunc
                        .Subqueryable<StudentAllocate>()
                        .Where(s => s.CoachId == u.Id)
                        .Count(),
                    sysUserExamTypes = u.SysUserExamTypes,
                    sysUserTeachCourses = u.SysUserTeachCourses
                })
                .OrderBy(u => u.StudentCount)
                .ToListAsync();
        }
        else
        {
            //选中教练
            coachList = await _studentAllocateRep
                .Context.Queryable<SysUser>()
                .Includes(u => u.SysUserExamTypes)
                .Includes(u => u.SysUserTeachCourses)
                .Where(u =>
                    u.IsCoach
                    && u.Status == CommonStatus.ENABLE
                    && !u.IsDeleted
                    && input.CoachIds.Contains(u.Id)
                )
                .Select(u => new AllocateCoach()
                {
                    CoachId = u.Id,
                    Phone = u.Phone,
                    StudentCount = SqlFunc
                        .Subqueryable<StudentAllocate>()
                        .Where(s => s.CoachId == u.Id)
                        .Count(),
                    sysUserExamTypes = u.SysUserExamTypes,
                    sysUserTeachCourses = u.SysUserTeachCourses
                })
                .OrderBy(r => r.StudentCount)
                .ToListAsync();
        }
        //根据教学科目及设备类型过滤教练
        coachList = coachList
            .Where(r => r.sysUserTeachCourses.Select(s => s.TeachCourse).Contains(teachCourse))
            .ToList();
        // 将 List 对象中的教练 ID 提取出来，用于查询
        var coachIds = coachList.Select(c => c.CoachId).ToList();
        #endregion
        foreach (var item in input.StudentIds)
        {
            var newAllocate = new StudentAllocate()
            {
                StudentId = item,
                Subject = input.Subject,
                DeviceType = input.DeviceType,
            };
            var studnet = await _studentRep.FirstOrDefaultAsync(r => r.Id == item);

            #region 科二、科三优先分配相同教练,同设备
            if (input.IsSameCoach)
            {
                var allocate = await _studentAllocateRep.FirstOrDefaultAsync(r =>
                    r.StudentId == item && r.DeviceType == input.DeviceType
                );
                if (allocate != null)
                {
                    int index = coachList.FindIndex(p =>
                        p.CoachId == allocate.CoachId
                        && p.sysUserExamTypes.Select(r => r.ExamType).Contains(studnet.ExamType)
                    );
                    if (index > -1)
                    {
                        newAllocate.CoachId = allocate.CoachId;
                        //分配数+1
                        coachList[index].StudentCount += 1;
                    }
                }
            }
            #endregion
            #region 介绍人为教练时优先分配
            if (newAllocate.CoachId <= 0 && input.IsInivter)
            {
                var inviter = await _studentRep.FirstOrDefaultAsync(r => r.Id == item);
                if (inviter != null)
                {
                    var coachInviter = await _studentAllocateRep
                        .Context.Queryable<SysUser>()
                        .Where(r => r.Phone == inviter.InviterTel)
                        .FirstAsync();
                    if (coachInviter != null)
                    {
                        int index = coachList.FindIndex(p =>
                            p.CoachId == coachInviter.Id
                            && p.sysUserExamTypes.Select(r => r.ExamType).Contains(studnet.ExamType)
                        );
                        if (index > -1)
                        {
                            newAllocate.CoachId = coachInviter.Id;
                            coachList[index].StudentCount += 1;
                        }
                    }
                }
            }
            #endregion


            #region  大于60岁的学员，分配给名下大龄在训学员较少的教练
            if (newAllocate.CoachId <= 0 && input.IsOlder)
            {
                var student = await _studentRep.FirstOrDefaultAsync(r => r.Id == item);
                if (
                    student != null
                    && student.Birthday != null
                    && student.Birthday > DateTime.Parse("1923-01-01")
                )
                {
                    var age = CommonUtil.CalculateAge((DateTime)student.Birthday);
                    if (age >= 60)
                    {
                        // 使用 GroupBy() 和 Avg() 方法计算学生的平均年龄，并按教练 ID 分组
                        var query = await _studentRep
                            .Context.Queryable<Student>()
                            .InnerJoin<StudentAllocate>(
                                (s, sa) =>
                                    s.Id == sa.StudentId
                                    && sa.Subject == input.Subject
                                    && sa.DeviceType == input.DeviceType
                            )
                            .Where((s, sa) => coachIds.Contains(sa.CoachId))
                            .GroupBy((s, sa) => s.CoachId)
                            .Select(s => new
                            {
                                CoachId = s.CoachId,
                                AverageAge = SqlFunc.AggregateAvg(
                                    SqlFunc.DateDiff(
                                        DateType.Year,
                                        (DateTime)s.Birthday,
                                        SqlFunc.GetDate()
                                    )
                                )
                            })
                            .OrderBy(s => s.AverageAge)
                            .FirstAsync();
                        if (query != null)
                        {
                            int index = coachList.FindIndex(p =>
                                p.CoachId == query.CoachId
                                && p.sysUserExamTypes.Select(r => r.ExamType)
                                    .Contains(studnet.ExamType)
                            );
                            if (index > -1)
                            {
                                newAllocate.CoachId = (long)query.CoachId;
                                coachList[index].StudentCount += 1;
                            }
                        }
                    }
                }
            }
            #endregion
            //分配给在训人数最少的教练
            if (newAllocate.CoachId <= 0)
            {
                int index = coachList.FindIndex(p =>
                    p.sysUserExamTypes.Select(r => r.ExamType).Contains(studnet.ExamType)
                );
                if (index > -1)
                {
                    newAllocate.CoachId = coachList[index].CoachId;
                    coachList[index].StudentCount += 1;
                }
            }
            if (newAllocate.CoachId > 0)
            {
                newAllcateList.Add(newAllocate);
                //按人数重新排序教练
                coachList = coachList.OrderBy(r => r.StudentCount).ToList();
                successCount += 1;
            }
            else
            {
                failCount += 1;
            }
        }
        var x = _studentAllocateRep
            .Context.Storageable(newAllcateList)
            .WhereColumns(it => new
            {
                it.StudentId,
                it.DeviceType,
                it.Subject
            }) //指定非主键为条件（这一列数据库要唯一，多个new {it.id,it.name}）
            .ToStorage();
        x.AsInsertable.ExecuteCommand();
        //重点看这一行更新要过滤掉实体主键
/*        x.AsUpdateable.IgnoreColumns(z => z.Id)
            .IgnoreColumns(ignoreAllNullColumns: true)
            .ExecuteCommand();*/

        await UpdateStudent(x.InsertList.Select(r => r.Item).ToList(), true);

        return $"分配成功{successCount}条数据，失败{failCount}条数据";
    }

    /// <summary>
    /// 导出分教练记录
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/studentallocate/export")]
    public async Task<IActionResult> ExportAllocate([FromQuery] QueryAllocatePageInput input)
    {
        /*        var allocate = await _studentAllocateRep.Context.Queryable<StudentAllocate>()
                .InnerJoin<Student>((sa, s) => sa.StudentId == s.Id && (s.ExamFourState == null || s.ExamFourState == false))
                .LeftJoin<SysUser>((sa, s, u) => u.Id == sa.CoachId)
                .LeftJoin<SysOauthUser>((sa, s, u, su) => su.UserId == s.Id && su.IsDeleted == false)
                .LeftJoin<ShiftStreetTown>((sa, s, u, su, st) => st.Id == su.StreetTown_Id)
                .LeftJoin<ShiftSite>((sa, s, u, su, st, ss) => ss.Id == su.Site_Id)
                .LeftJoin<SysOrg>((sa, s, u, su, st, ss, o) => o.Id == s.OrgId)
                .WhereIF(input.Subject != null, (sa, s, u, su, st, ss, o) => sa.Subject == input.Subject)
                .WhereIF(input.DeviceType != null, (sa, s, u, su, st, ss, o) => sa.DeviceType == input.DeviceType)
                .WhereIF(!string.IsNullOrEmpty(input.ExamType), (sa, s, u, su, st, ss, o) => s.ExamType == input.ExamType)
                .WhereIF(input.OrgId != null, (sa, s, u, su, st, ss, o) => s.OrgId == input.OrgId)
                .WhereIF(!string.IsNullOrEmpty(input.CoachName), (sa, s, u, su, st, ss, o) => u.Name.Contains(input.CoachName))
                .WhereIF(!string.IsNullOrEmpty(input.SearchValue), (sa, s, u, su, st, ss, o) => s.Name.Contains(input.SearchValue) || s.CardId.Contains(input.SearchValue) || s.Phone.Contains(input.SearchValue))
                .WhereIF(!string.IsNullOrEmpty(input.StreetTown), (sa, s, u, su, st, ss, o) => st.Name.Contains(input.StreetTown) || ss.Name.Contains(input.StreetTown) || su.PickupLocation.Contains(input.StreetTown))
                .WhereIF(input.StartExamDate.HasValue && input.EndExamDate.HasValue, (sa, s, u, su, st, ss, o) =>
                (sa.Subject == Subject.科目二 && s.ExamTwoDate >= input.StartExamDate && s.ExamTwoDate <= input.EndExamDate) ||
                (sa.Subject == Subject.科目三 && s.ExamThreeDate >= input.StartExamDate && s.ExamThreeDate <= input.EndExamDate))
                .OrderByDescending((sa, s, u, su, st, ss, o) => s.CreatedTime)
                .Select((sa, s, u, su, st, ss, o) => new AllocateExport()
                {
                    StudentName = s.Name,
                    StudentTel = s.Phone,
                    ExamType = s.ExamType,
                    ExamDate = sa.Subject == Subject.科目二 ? s.ExamTwoDate : s.ExamThreeDate,
                    OrgName = o.Name,
                    CoachName = u.Name,
                    Subject = sa.Subject,
                    DeviceType = (DeviceType)sa.DeviceType,
                    StreetTown = st.Name + ss.Name + su.PickupLocation
                })
                .ToListAsync();*/
        var allocate = await _studentAllocateRep
            .Context.Queryable<StudentAllocate>()
            .InnerJoin<Student>(
                (sa, s) =>
                    sa.StudentId == s.Id && (s.ExamFourState == null || s.ExamFourState == false)
            )
            .LeftJoin<SysUser>((sa, s, u) => u.Id == sa.CoachId)
            .LeftJoin<StudentAddress>((sa, s, u, sta) => sta.StudentId == s.Id)
            .LeftJoin<SysOrg>((sa, s, u, sta, o) => o.Id == s.OrgId)
            .WhereIF(input.Subject != null, (sa, s, u, sta, o) => sa.Subject == input.Subject)
            .WhereIF(
                input.DeviceType != null,
                (sa, s, u, sta, o) => sa.DeviceType == input.DeviceType
            )
            .WhereIF(
                !string.IsNullOrEmpty(input.ExamType),
                (sa, s, u, sta, o) => s.ExamType == input.ExamType
            )
            .WhereIF(input.OrgId != null, (sa, s, u, sta, o) => s.OrgId == input.OrgId)
            .WhereIF(
                !string.IsNullOrEmpty(input.CoachName),
                (sa, s, u, sta, o) => u.Name.Contains(input.CoachName)
            )
            .WhereIF(
                !string.IsNullOrEmpty(input.SearchValue),
                (sa, s, u, sta, o) =>
                    s.Name.Contains(input.SearchValue)
                    || s.CardId.Contains(input.SearchValue)
                    || s.Phone.Contains(input.SearchValue)
            )
            .WhereIF(
                !string.IsNullOrEmpty(input.StreetTown),
                (sa, s, u, sta, o) =>
                    sta.StreetTown.Contains(input.StreetTown)
                    || sta.Site.Contains(input.StreetTown)
                    || sta.PickupLocation.Contains(input.StreetTown)
            )
            .WhereIF(
                input.StartExamDate.HasValue && input.EndExamDate.HasValue,
                (sa, s, u, sta, o) =>
                    (
                        sa.Subject == Subject.科目二
                        && s.ExamTwoDate >= input.StartExamDate
                        && s.ExamTwoDate <= input.EndExamDate
                    )
                    || (
                        sa.Subject == Subject.科目三
                        && s.ExamThreeDate >= input.StartExamDate
                        && s.ExamThreeDate <= input.EndExamDate
                    )
            )
            .OrderByDescending((sa, s, u, sta, o) => s.CreatedTime)
            .Select(
                (sa, s, u, sta, o) =>
                    new AllocateExport()
                    {
                        StudentName = s.Name,
                        StudentTel = s.Phone,
                        ExamType = s.ExamType,
                        ExamDate = sa.Subject == Subject.科目二 ? s.ExamTwoDate : s.ExamThreeDate,
                        OrgName = o.Name,
                        CoachName = u.Name,
                        Subject = sa.Subject,
                        DeviceType = (DeviceType)sa.DeviceType,
                        StreetTown = sta.Site == "无" ? $"{sta.StreetTown}{sta.PickupLocation}" : $"{sta.StreetTown}{sta.Site}{sta.PickupLocation}"
                    }
            )
            .ToListAsync();

        if (!allocate.Any())
            throw Oops.Bah("没有数据");

        var memoryStream = new MemoryStream();
        memoryStream.SaveAs(allocate);
        memoryStream.Seek(0, SeekOrigin.Begin);
        return await Task.FromResult(
            new FileStreamResult(
                memoryStream,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
            )
            {
                FileDownloadName = "分教练记录.xlsx"
            }
        );
    }

    /// <summary>
    /// 批量删除
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/studentallocate/bulkdelete")]
    public async Task BulkDeleteAllocate(BulkDeleteAllocateInput input)
    {
        var studentAllocate = await _studentAllocateRep.Context.Queryable<StudentAllocate>()
            .Where(r => input.Ids.Contains(r.Id))
            .Select<StudentAllocate>()
            .ToListAsync();

        await _studentAllocateRep
            .Context.Deleteable<StudentAllocate>(r => input.Ids.Contains(r.Id))
            .ExecuteCommandAsync();

        await UpdateStudent(studentAllocate, false);
    }
}
