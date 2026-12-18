using FreeRedis;
using Magic.Application.Entity.Device;
using Magic.Application.Entity.Student;
using Magic.Application.Plugins.Dxjd;
using Magic.Application.Plugins.Dxjd.Dto;
using Magic.Application.Service.ShiftManagement.Dto;
using Magic.Core.SqlSugar;
using Microsoft.Extensions.Logging;
using StackExchange.Profiling.Internal;
using System.Collections.Generic;
using System.Text.Json;
using static Magic.Core.Util.CommonUtil;

/// <summary>
/// 学员管理
/// </summary>
[ApiDescriptionSettings("Application", Name = "student", Order = 100)]
public class StudentService : IStudentService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<Student> _studentRep; // 员工表仓储
    private readonly SqlSugarRepository<AllStudent> _allStudentRep;
    private readonly SqlSugarRepository<SysTenant> _tenantRep;
    private readonly SqlSugarRepository<TrainTimeLog> _trainTimeLogRep;
    private readonly SqlSugarRepository<TrainInventoryLog> _trainInventoryLogRep;
    private readonly IRedisClient _redisClient;
    private readonly SqlSugarRepository<SysOrg> _sysOrgRep;
    private readonly SqlSugarRepository<SysOauthUser> _sysOauthUserRep;
    private readonly ILogger<StudentService> _logger;
    private readonly DxjdJiShiApi _dxjdJiShiApi;
    private readonly SysDictTypeService _sysDictTypeService;
    private readonly ISysOrgService _sysOrgService;
    private readonly SqlSugarRepository<ClassConfiguration> _classConfigurationRep;
    private readonly IFinancialDetailsService _financialDetailsService;
    private readonly IZJYDFacialAccessService _ZJYDFacialAccessService;
    private readonly SqlSugarRepository<Accesspersonsync> _accesspersonsyncRep;
    private readonly IStudentAddressService _studentAddressService;
    private readonly SysConfigService _sysConfigService;
    private SysCacheService _sysCacheService;
    //private SysNoticeService _sysNoticeService;
    private readonly SysFileService _sysFileService;
    private readonly BaiduFace _baiduFace;

    public StudentService(
        SqlSugarRepository<ClassConfiguration> classConfigurationRep,
        SqlSugarRepository<Student> studentRep,
        SqlSugarRepository<AllStudent> allStudentRep,
        SqlSugarRepository<TrainTimeLog> trainTimeLogRep,
        SqlSugarRepository<TrainInventoryLog> trainInventoryLogRep,
        SqlSugarRepository<SysOrg> sysOrgRep,
        IRedisClient redisClient,
            DxjdJiShiApi dxjdJiShiApi,
        ILogger<StudentService> logger,
        SqlSugarRepository<SysTenant> tenantRep,
        SqlSugarRepository<SysOauthUser> sysOauthUserRep,
        SysDictTypeService sysDictTypeService,
        ISysOrgService sysOrgService,
        IFinancialDetailsService financialDetailsService,
        IZJYDFacialAccessService ZJYDFacialAccessService,
        SqlSugarRepository<Accesspersonsync> accesspersonsyncRep,
        IStudentAddressService studentAddressService,
        SysConfigService sysConfigService,
        SysCacheService sysCacheService,
        //SysNoticeService sysNoticeService,
        SysFileService sysFileService,
        BaiduFace baiduFace
    )
    {
        _studentRep = studentRep;
        _allStudentRep = allStudentRep;
        _sysOrgRep = sysOrgRep;
        _redisClient = redisClient;
        _sysOauthUserRep = sysOauthUserRep;
        _sysDictTypeService = sysDictTypeService;
        _sysOrgService = sysOrgService;
        _classConfigurationRep = classConfigurationRep;
        _financialDetailsService = financialDetailsService;
        _ZJYDFacialAccessService = ZJYDFacialAccessService;
        _accesspersonsyncRep = accesspersonsyncRep;
        _studentAddressService = studentAddressService;
        _sysConfigService = sysConfigService;
        _sysCacheService = sysCacheService;
        //_sysNoticeService = sysNoticeService;
        _sysFileService = sysFileService;
        _baiduFace = baiduFace;
        _tenantRep = tenantRep;
        _logger = logger;
        _trainTimeLogRep = trainTimeLogRep;
        _trainInventoryLogRep = trainInventoryLogRep;
        _dxjdJiShiApi = dxjdJiShiApi;
    }

    /// <summary>
    /// 新增档案
    /// </summary>
    /// <param name="input"></param>
    [HttpPost("/student/add")]
    public async Task AddStudent(AddStudentInput input)
    {
        if (!input.Phone.IsPhone())
            throw Oops.Bah("电话号码错误");
        var isExist = await _studentRep.AnyAsync(u =>
            u.CardId == input.CardId && u.ExamType == input.ExamType);
        if (isExist)
            throw Oops.Bah(
                $"{input.Name}（{input.CardId}）为老学员；{input.SignDate}，已报名（{input.ExamType}），不可报名相同车型"
            );
        decimal tuitionAmount = 0;
        foreach (var item in input.FinancialDetails)
        {
            tuitionAmount += item.Charges;
        }

        var studentData = input.Adapt<Student>();
        var mode = await _sysConfigService.GetConfigCache("PASS_THROUGH_MODE");

        if (bool.TryParse(mode, out var passMode) && passMode == false)
        {
            studentData.jcxlNeedPass = false;
            studentData.km2NeedPass = false;
            studentData.km3NeedPass = false;
        }

        //分教练初始化
        studentData.Km2Allocate = false;
        studentData.Km3Allocate = false;
        studentData.SimulateKm2Allocate = false;
        studentData.SimulateKm3Allocate = false;

        studentData.TuitionAmount = tuitionAmount;
        studentData.Id = YitIdHelper.NextId();


        var faceMode = await _sysConfigService.GetConfigCache("Baidu_Face");
        if ("true".Equals(faceMode))
        {
            if (!studentData.Avatar.IsNullOrWhiteSpace())
            {
                var img = await _sysFileService.DownloadFileBase64(studentData.Avatar.ParseToLong());
                var ruselt = await _baiduFace.UserAddAsync(img, "BASE64", "studentFace", studentData.Id.ToString());
                if (ruselt["error_code"] != null) 
                {
                    throw Oops.Bah("人脸数据添加失败");
                }
            }
        }

        var loginUser = UserManager.GetLoginUser();
        var tenant = _tenantRep.Where(o => o.Id == loginUser.TenantId).Select(o => new SysTenant
        {
            NewTrainTime = o.NewTrainTime,
            AutoOpenTrain = o.AutoOpenTrain
        }).First();

        if (tenant == null)
        {
            throw Oops.Bah("不存在此租户");
        }

        await _studentRep.InsertAsync(studentData);

        //添加学生接送地址
        var address = new AddStudentAddressInput()
        {
            SiteId = input.SiteId,
            Site = input.Site is null ? "" : input.Site,
            StreetTownId = input.StreetTownId,
            StreetTown = input.StreetTown is null ? "" : input.StreetTown,
            PickupLocation = input.PickupLocation is null ? "" : input.PickupLocation,
            StudentId = studentData.Id
        };
        await _studentAddressService.AddStudentAddress(address);

        //添加收支
        var detail = input.Adapt<AddFinancialDetailsInput>();
        detail.StudentId = studentData.Id;
        await _financialDetailsService.AddFinancialDetails(detail);

        //添加门禁权限
        /*        if (!string.IsNullOrEmpty(studentData.Avatar))
                {
                    await _ZJYDFacialAccessService.AddZJYDFacialAccess(
                        new AddZJYDFacialAccessInput
                        {
                            Source = 0,
                            DeviceId = input.DeviceId,
                            Id = new List<long> { studentData.Id }
                        }
                    );
                }*/
    }

    /// <summary>
    /// 新增学员-从国交平台拉取
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("student/addByGuoJiao")]
    public async Task AddByGuoJiao([FromBody] StudentAddByGuoJiaoInput input)
    {
        input.Name = input.Name.Trim();
        input.IdCard = input.IdCard.Replace("x", "X").Trim();
        var jishiInput = input.Adapt<PullGuoJiaoStudentDocumentInput>();
        var result = await _dxjdJiShiApi.PullGuoJiaoStudentDocument(jishiInput);

        if (!result.Success)
        {
            _logger.LogWarning("学员档案拉取失败 {0} {1}", result.Message, JSON.Serialize(input));
        }

        var student = await _studentRep.SingleAsync(o => o.Phone == result.Data.Mobile);
        var loginUser = UserManager.GetLoginUser();

        if (student == null)
        {
            student = new Student
            {
                Id = YitIdHelper.NextId(),
                Name = input.Name,
                Phone = result.Data.Mobile,
                CardId = result.Data.IdCard,
                Avatar = result.Data.Image,
                ExamType = result.Data.TopicType,
                TenantId = loginUser.TenantId,
                OrgId = input.OrgId,
                CreateOrgId = input.OrgId,
                PlatId = result.Data.PlatId,
                PlatSchoolId = result.Data.PlatSchoolId
            };

            await _studentRep.InsertAsync(student);
        }
        else
        {
            await _studentRep.AsUpdateable().Where(o => o.Id == student.Id).SetColumns(o => new Student
            {
                Name = input.Name,
                CardId = result.Data.IdCard,
                Avatar = result.Data.Image,
                ExamType = result.Data.TopicType,
                TenantId = loginUser.TenantId,
                OrgId = input.OrgId,
                CreateOrgId = input.OrgId,
                PlatId = result.Data.PlatId,
                PlatSchoolId = result.Data.PlatSchoolId
            }).ExecuteCommandAsync();
        }
    }

    /// <summary>
    /// 删除学员记录
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/student/delete")]
    public async Task DeleteStudent(DeleteStudentInput input)
    {
        var student = await _studentRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        var studentWechatany = await _sysOauthUserRep.AnyAsync(u => u.UserId == input.Id && u.IsDeleted == false);
        if (studentWechatany)
        {
            var studentWechat = await _sysOauthUserRep.FirstOrDefaultAsync(u =>
                u.UserId == input.Id && u.IsDeleted == false
            );
            studentWechat.IsDeleted = true;
            await _sysOauthUserRep.UpdateAsync(studentWechat);

            var isSysOauthUserKey = $"IsSysOauthUser:IsSysOauthUser_{studentWechat.Openid}";
            await _redisClient.DelAsync(isSysOauthUserKey);
        }
        await _allStudentRep.DeleteAsync(input.Id);
        student.IsDeleted = true;
        var faceMode = await _sysConfigService.GetConfigCache("Baidu_Face");
        if ("true".Equals(faceMode))
        {
            if (!student.Avatar.IsNullOrWhiteSpace())
            {
                var img = await _sysFileService.DownloadFileBase64(student.Avatar.ParseToLong());
                await _baiduFace.UserDeleteAsync("studentFace", student.Id.ToString());
            }
        }
        await _studentRep.UpdateAsync(student);
    }

    /// <summary>
    /// 获取学生信息
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/student/detail")]
    public async Task<QueryStudentOutput> GetStudentData([FromQuery] QueryStudentInput input)
    {
        // 查询学生信息
        var result = await _studentRep.Queryable
            .Select<QueryStudentOutput>()
            .FirstAsync(u => u.Id == input.Id);

        // 查询访问人员信息
        var accessperson = await _accesspersonsyncRep.FirstOrDefaultAsync(u =>
            u.SourceId == input.Id
        );
        if (accessperson != null)
        {
            result.DeviceId = JSON.Deserialize<List<long>>(accessperson.DeviceId);
        }

        // 获取学生地址信息
        var studentAddress = await _studentAddressService.GetStudentAddress(
            new GetStudentAddressInput { StudentId = input.Id }
        );
        if (studentAddress != null)
        {
            result.StreetTownId = studentAddress.StreetTownId;
            result.SiteId = studentAddress.SiteId;
            result.PickupLocation = studentAddress.PickupLocation;
        }

        return result;
    }

    /// <summary>
    /// 获取学生信息
    /// </summary>
    /// <returns></returns>
    [HttpGet("/student/detailAndTrain")]
    [StudentApi]
    public async Task<StudentOutput> GetDetailAndTrain()
    {
        var loginUser = UserManager.GetLoginUser();

        if (loginUser.DeviceId == 0)
        {
            throw Oops.Bah("非学员登录");
        }

        var student = await _studentRep.SingleAsync(o => o.Id == loginUser.UserId);

        if (student == null || student.State != StudentState.在训)
        {
            throw Oops.Bah("不存在此学员或非在训");
        }

        var trainTempFree = await _tenantRep.Where(o => o.Id == loginUser.TenantId).Select(o => o.TrainTempFree).FirstAsync();
        var canJiShi = await _studentRep.Context.Queryable<Device>().Where(o => o.Id == loginUser.DeviceId).Select(o => o.CanJiShi).FirstAsync();

        if (canJiShi == false)
        {
            student.PlatId = null;
            student.PlatSchoolId = null;
        }

        return new StudentOutput
        {
            Student = student,
            TrainTempFree = trainTempFree
        };
    }

    /// <summary>
    /// 获取学生档案列表
    /// </summary>
    /// <param name="input"></param>
    [HttpGet("/student/list")]
    public async Task<PageResult<Student>> QueryStudentPageList([FromQuery] QueryStudentListInput input)
    {
        var loginUser = UserManager.GetLoginUser();
        var query = _studentRep.Queryable;

        if (!input.SearchValue.IsNullOrWhiteSpace())
        {
            switch (loginUser.AdminType)
            {
                case AdminType.SuperAdmin:
                case AdminType.XwjxUser:
                    {
                        if (input.SearchValue.IsPhone())
                        {
                            var tenantIds = await _allStudentRep.Where(o => o.Phone == input.SearchValue).Select(o => o.TenantId).Distinct().ToListAsync();

                            if (tenantIds.Count == 0)
                            {
                                return new PageResult<Student>();
                            }

                            var stus = new List<Student>();

                            foreach (var tenantId in tenantIds)
                            {
                                var scope = SqlSugarFactory.GetClient(nameof(Student), tenantId);
                                var studentList = await scope.Queryable<Student>().Where(o => o.Phone == input.SearchValue).ToListAsync();
                                stus.AddRange(studentList);
                            }

                            return new PageResult<Student>
                            {
                                PageNo = 1,
                                PageSize = input.PageSize,
                                TotalPage = 1,
                                TotalRows = stus.Count,
                                Rows = stus
                            };
                        }
                        else if (long.TryParse(input.SearchValue, out var id))
                        {
                            var s = await _allStudentRep.Where(o => o.Id == id).FirstAsync();

                            if (s == null)
                            {
                                return new PageResult<Student>();
                            }

                            var scope = SqlSugarFactory.GetClient(nameof(Student), s.TenantId);
                            var student = await scope.Queryable<Student>().Where(o => o.Id == id).FirstAsync();
                            return new PageResult<Student>
                            {
                                PageNo = 1,
                                PageSize = 1,
                                TotalPage = 1,
                                TotalRows = 1,
                                Rows = new List<Student> { student }
                            };
                        }
                        else
                        {
                            var tenantIds = await _allStudentRep.Where(o => o.Name == input.SearchValue).Select(o => o.TenantId).Distinct().ToListAsync();

                            if (tenantIds.Count == 0)
                            {
                                return new PageResult<Student>();
                            }

                            var stus = new List<Student>();

                            foreach (var tenantId in tenantIds)
                            {
                                var scope = SqlSugarFactory.GetClient(nameof(Student), tenantId);
                                var studentList = await scope.Queryable<Student>().Where(o => o.Name == input.SearchValue).ToListAsync();
                                stus.AddRange(studentList);
                            }

                            return new PageResult<Student>
                            {
                                PageNo = 1,
                                PageSize = input.PageSize,
                                TotalPage = 1,
                                TotalRows = stus.Count,
                                Rows = stus
                            };
                        }
                    }
                case AdminType.Agent:
                    {
                        if (input.SearchValue.IsPhone())
                        {
                            var tenantIds = await _allStudentRep.Queryable
                                .InnerJoin<AgentTenant>((o, a) => o.TenantId == a.TenantId)
                                .Where((o, a) => o.Phone == input.SearchValue && a.UserId == loginUser.UserId).Select(o => o.TenantId).Distinct().ToListAsync();

                            if (tenantIds.Count == 0)
                            {
                                return new PageResult<Student>();
                            }

                            var stus = new List<Student>();

                            foreach (var tenantId in tenantIds)
                            {
                                var scope = SqlSugarFactory.GetClient(nameof(Student), tenantId);
                                var studentList = await scope.Queryable<Student>().Where(o => o.Phone == input.SearchValue).ToListAsync();
                                stus.AddRange(studentList);
                            }

                            return new PageResult<Student>
                            {
                                PageNo = 1,
                                PageSize = input.PageSize,
                                TotalPage = 1,
                                TotalRows = stus.Count,
                                Rows = stus
                            };
                        }
                        else if (long.TryParse(input.SearchValue, out var id))
                        {
                            var s = await _allStudentRep.Queryable
                                .InnerJoin<AgentTenant>((o, a) => o.TenantId == a.TenantId)
                                .Where((o, a) => o.Id == id && a.UserId == loginUser.UserId).FirstAsync();

                            if (s == null)
                            {
                                return new PageResult<Student>();
                            }

                            var scope = SqlSugarFactory.GetClient(nameof(Student), s.TenantId);
                            var student = await scope.Queryable<Student>().Where(o => o.Id == id).FirstAsync();
                            return new PageResult<Student>
                            {
                                PageNo = 1,
                                PageSize = 1,
                                TotalPage = 1,
                                TotalRows = 1,
                                Rows = new List<Student> { student }
                            };
                        }
                        else
                        {
                            var tenantIds = await _allStudentRep.Queryable
                                .InnerJoin<AgentTenant>((o, a) => o.TenantId == a.TenantId)
                                .Where((o, a) => o.Name == input.SearchValue && a.UserId == loginUser.UserId).Select(o => o.TenantId).Distinct().ToListAsync();

                            if (tenantIds.Count == 0)
                            {
                                return new PageResult<Student>();
                            }

                            var stus = new List<Student>();

                            foreach (var tenantId in tenantIds)
                            {
                                var scope = SqlSugarFactory.GetClient(nameof(Student), tenantId);
                                var studentList = await scope.Queryable<Student>().Where(o => o.Name == input.SearchValue).ToListAsync();
                                stus.AddRange(studentList);
                            }

                            return new PageResult<Student>
                            {
                                PageNo = 1,
                                PageSize = input.PageSize,
                                TotalPage = 1,
                                TotalRows = stus.Count,
                                Rows = stus
                            };
                        }
                    }
                default:
                    {
                        if (input.SearchValue.IsPhone())
                        {
                            query = query.Where(o => o.Phone == input.SearchValue);
                        }
                        else if (long.TryParse(input.SearchValue, out var id))
                        {
                            query = query.Where(o => o.Id == id);
                        }
                        else
                        {
                            query = query.Where(o => o.Name == input.SearchValue);
                        }
                    }
                    break;
            }
        }

        var students = await query
            .IgnoreColumns("Face")
            .WhereIF(input.CardId != null, r => r.CardId == input.CardId)
            .WhereIF(input.BeginDate != null, r => r.CreatedTime >= input.BeginDate.Value.Date)
            .WhereIF(input.EndDate != null, r => r.CreatedTime < input.EndDate.Value.Date.AddDays(1))
            .OrderByDescending(u => u.Id)
            .ToPagedListAsync(input.PageNo, input.PageSize);
        return students.XnPagedResult();
    }

    /// <summary>
    /// 更新学生信息
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/student/edit")]
    public async Task UpdateStudent(UpdateStudentInput input)
    {
        var isExist = await _studentRep.AnyAsync(u => u.Id == input.Id);
        if (!isExist)
            throw Oops.Bah(ErrorCode.A0001);

        // 排除自己并且判断与其他是否相同
        isExist = await _studentRep.AnyAsync(u =>
            (u.CardId == input.CardId && u.ExamType == input.ExamType && u.Id != input.Id)
        );
        if (isExist)
            throw Oops.Bah(
                $"{input.Name}（{input.CardId}）为老学员；{input.SignDate}，已报名（{input.ExamType}），不可报名相同车型"
            );
        var oldstudent = await _studentRep.FirstOrDefaultAsync(u=>u.Id == input.Id);

        var student = input.Adapt<Student>();
        await _studentRep
            .AsUpdateable(student)
            .IgnoreColumns(ignoreAllNullColumns: true)
            .ExecuteCommandAsync();

        // 修改电话，删除小程序的认证
        UpdateSysOauthUser(new List<Student> { student });
        DeleteStudentCache(new List<Student> { student });
        //修改学生接送地址
        var address = new StudentAddressInput()
        {
            SiteId = input.SiteId,
            Site = input.Site is null ? "" : input.Site,
            StreetTownId = input.StreetTownId,
            StreetTown = input.StreetTown is null ? "" : input.StreetTown,
            PickupLocation = input.PickupLocation is null ? "" : input.PickupLocation,
            StudentId = input.Id
        };
        var isAny = await _studentAddressService.StudentAddressAny(input.Id);
        if (isAny)
        {
            await _studentAddressService.UpdateStudentAddress(
                address.Adapt<UpdateStudentAddressInput>()
            );
        }
        else
        {
            await _studentAddressService.AddStudentAddress(address.Adapt<AddStudentAddressInput>());
        }

        /*        //添加门禁权限
                if (!string.IsNullOrEmpty(student.Avatar))
                {
                    await _ZJYDFacialAccessService.AddZJYDFacialAccess(
                        new AddZJYDFacialAccessInput
                        {
                            Source = 0,
                            DeviceId = input.DeviceId,
                            Id = new List<long> { student.Id }
                        }
                    );
                }*/
    }

    /// <summary>
    /// 导出学生信息
    /// </summary>
    /// <returns></returns>
    [HttpGet("/student/export")]
    public async Task<IActionResult> ExportStudent([FromQuery] QueryStudentListInput input)
    {
        var query = _studentRep.Queryable;

        if (!input.SearchValue.IsNullOrWhiteSpace())
        {
            if (input.SearchValue.IsPhone())
            {
                query = query.Where(o => o.Phone == input.SearchValue);
            }
            else if (long.TryParse(input.SearchValue, out var id))
            {
                query = query.Where(o => o.Id == id);
            }
            else
            {
                query = query.Where(o => o.Name == input.SearchValue);
            }
        }

        var students = await query
            .IgnoreColumns("Face")
            .WhereIF(input.CardId != null, r => r.CardId == input.CardId)
            .WhereIF(input.BeginDate != null, r => r.CreatedTime >= input.BeginDate.Value.Date)
            .WhereIF(input.EndDate != null, r => r.CreatedTime < input.EndDate.Value.Date.AddDays(1))
            .ToListAsync();
        if (!students.Any())
            throw Oops.Bah("没有数据");
        //foreach (var student in students)
        //{
        //    student.StudentType = studentTypeDict.FirstOrDefault(u => u.Code == student?.StudentType)?.Value;
        //    student.ExamType=examTypeDict.FirstOrDefault(u => u.Code == student?.ExamType)?.Value;
        //    student.TuitionType = tuitiontypeDict.FirstOrDefault(u => u.Code == student?.TuitionType)?.Value;
        //}
        var memoryStream = new MemoryStream();
        memoryStream.SaveAs(students);
        memoryStream.Seek(0, SeekOrigin.Begin);
        return await Task.FromResult(
            new FileStreamResult(
                memoryStream,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
            )
            {
                FileDownloadName = "学员档案.xlsx"
            }
        );
    }

    /// <summary>
    /// 导入学员信息
    /// </summary>
    /// <param name="file"></param>
    /// <returns></returns>
    [HttpPost("/student/import")]
    public async Task ImportStudent(IFormFile file)
    {
        var path = Path.Combine(Path.GetTempPath(), $"{YitIdHelper.NextId()}.xlsx");
        using (var stream = File.Create(path))
        {
            await file.CopyToAsync(stream);
        }

        #region 旧方法
        /*var rows = MiniExcel.Query(path); // 解析

        // 跳过标题行
        rows = rows.Skip(1).ToList();
        var studentList=new List<Student>();
        string errMsg = string.Empty;
        foreach (var row in rows)
        {
            string orgName = row.N;
            string cardId = row.B;
            if (string.IsNullOrEmpty(cardId)) continue;
            //此处若导入报错，请检查导入Excel类型与数据库字段类型是否一致
            var org = _sysOrgRep.FirstOrDefault(r => r.Name == orgName);
            if (org == null)
            {
                throw Oops.Bah($"不存在门店名【{orgName}】");
            }
            var student = new Student()
            {
                Name = row.A,
                CardId = row.B,
                Phone = row.C,
                Sex =row.D,
                Birthday = row.E,//容易转换报错
                Email = row.F,
                Address = row.G,
                StudentType = (int)(StudentType)Enum.Parse(typeof(StudentType), row.H),
                OrgId=org.Id,
                TuitionAmount= Magic.Core.Extensions.ParseToDecimal(row.M),//注意表格格式，数值转换报错
                ExamType = row.I,
                Inviter=row.J,
                InviterTel=row.K
            };
            studentList.Add(student);
        }*/
        #endregion
        var rows = MiniExcel.Query<ImportStudentInput>(path).ToList(); // 解析

        var studentList = new List<Student>();
        string errMsg = string.Empty;
        var studentTypeDict = _sysDictTypeService.GetDictDataList(CommonConst.DICT_STUDENTTYPE);
        var examTypeDict = _sysDictTypeService.GetDictDataList(CommonConst.DICT_EXAMTYPE);
        var tuitiontypeDict = _sysDictTypeService.GetDictDataList(CommonConst.DICT_TUITIONTYPE);
        var orgList = await _sysOrgRep.Context.Queryable<SysOrg>().Where(u => u.IsDeleted == false).ToListAsync();
        var classList = await _classConfigurationRep.Context.Queryable<ClassConfiguration>().Where(u => u.IsDeleted == false).ToListAsync();
        // 导入数据特殊处理
        for (int i = 0; i < rows.Count; i++)
        {
            var currentRow = rows[i];

            if (string.IsNullOrEmpty(currentRow.CardId) && string.IsNullOrEmpty(currentRow.Phone) && string.IsNullOrEmpty(currentRow.ExamType)) continue;
            if (string.IsNullOrEmpty(currentRow.CardId))
                throw Oops.Bah($"第{i + 2}行记录错误，身份证不能为空");
            //必填字段判断
            if (string.IsNullOrEmpty(currentRow.Phone))
                throw Oops.Bah($"第{i + 2}行记录错误，联系电话不能为空");
            if (string.IsNullOrEmpty(currentRow.ExamType))
                throw Oops.Bah($"第{i + 2}行记录错误，考试车型不能为空");
            if (string.IsNullOrEmpty(currentRow.OrgName))
                throw Oops.Bah($"第{i + 2}行记录错误，门店名不能为空");
            //此处若导入报错，请检查导入Excel类型与数据库字段类型是否一致

            /*            var org =
                            _sysOrgRep.FirstOrDefault(r => r.Name == currentRow.OrgName)
                            ?? throw Oops.Bah($"第{i + 2}行记录错误，不存在门店名【{currentRow.OrgName}】");*/
            var org =
                 orgList.FirstOrDefault(r => r.Name == currentRow.OrgName)
                 ?? throw Oops.Bah($"第{i + 2}行记录错误，不存在门店名【{currentRow.OrgName}】");
            currentRow.OrgId = org.Id;
            #region 处理性别和出生日期
            if (currentRow.CardId.Length == 18 || currentRow.CardId.Length == 15)
            {
                if (currentRow.Sex == null)
                {
                    TransResult<string> sexResult = GetSexByCardId(currentRow.CardId);
                    if (sexResult.IsSuccess)
                    {
                        currentRow.Sex = sexResult.Result;
                    }
                }

                if (string.IsNullOrEmpty(currentRow.Sex))
                {
                    throw Oops.Bah($"第{i + 2}行记录错误，身份证号码错误，性别获取失败");
                }

                if (currentRow.Birthday == null)
                {
                    TransResult<DateTime> birthResult = GetBirthByCardId(currentRow.CardId);
                    if (birthResult.IsSuccess)
                    {
                        currentRow.Birthday = birthResult.Result;
                    }
                }

                if (!currentRow.Birthday.HasValue)
                {
                    throw Oops.Bah($"第{i + 2}行记录错误，身份证号码错误，出生日期获取失败");
                }
            }
            #endregion

            #region 处理班型
            if (!string.IsNullOrEmpty(currentRow.ClassName))
            {
                var classDetail = classList.FirstOrDefault(u => u.Name == currentRow.ClassName)
                    ?? throw Oops.Bah($"第{i + 2}行记录错误，班型配置中无【{currentRow.ClassName}】");
                currentRow.ClassId = classDetail.Id;
            }
            #endregion

            #region 枚举处理
            currentRow.StudentType = string.IsNullOrEmpty(currentRow.StudentTypeText)
                ? null
                : (StudentType)Enum.Parse(typeof(StudentType), currentRow.StudentTypeText);
            currentRow.SourceType = string.IsNullOrEmpty(currentRow.SourceTypeText)
                ? null
                : (StudentSourceTypeEnum)
                    Enum.Parse(typeof(StudentSourceTypeEnum), currentRow.SourceTypeText.Trim());
            currentRow.IsIssueCard = string.IsNullOrEmpty(currentRow.IsIssueCardText)
                ? null
                : (BoolEnum)Enum.Parse(typeof(BoolEnum), currentRow.IsIssueCardText);
            currentRow.State = (StudentState)Enum.Parse(typeof(StudentState), currentRow.StateText);
            currentRow.IsFaceSign = string.IsNullOrEmpty(currentRow.IsFaceSignText)
                ? null
                : (BoolEnum)Enum.Parse(typeof(BoolEnum), currentRow.IsFaceSignText);
            currentRow.IsTransfer = string.IsNullOrEmpty(currentRow.IsTransferText)
                ? TransferEnum.否
                : (TransferEnum)Enum.Parse(typeof(TransferEnum), currentRow.IsTransferText);
            #endregion

            var student = currentRow.Adapt<Student>();
            var mode = await _sysConfigService.GetConfigCache("PASS_THROUGH_MODE");

            if (bool.TryParse(mode, out var passMode) && passMode == false)
            {
                student.jcxlNeedPass = false;
                student.km2NeedPass = false;
                student.km3NeedPass = false;
            }

            student.Km2Allocate = false;
            student.Km3Allocate = false;
            student.SimulateKm2Allocate = false;
            student.SimulateKm3Allocate = false;
            studentList.Add(student);
        }
        /*var x = _studentRep.Context.Storageable(studentList)
            .SplitUpdate(it => it.Item.Id>0)//根据身份证判断学员数据，数据库存在更新
            .SplitInsert(it => it.Item.Id==0).ToStorage();//其余则插入
        x.AsUpdateable.ExecuteCommand();
        x.AsInsertable.ExecuteCommand();*/

        var loginUser = UserManager.GetLoginUser();
        await SynchronizationStudnet(file.FileName, studentList, loginUser.UserId);
    }

    /// <summary>
    /// 同步学生信息
    /// </summary>
    /// <param name="fileName"></param>
    /// <param name="studentList"></param>
    /// <param name="userId"></param>
    /// <returns></returns>
    private async Task SynchronizationStudnet(string fileName, List<Student> studentList, long userId)
    {
        var x = await _studentRep
            .Context.Storageable(studentList)
            .WhereColumns(it => new { it.CardId, it.ExamType }) //指定非主键为条件（这一列数据库要唯一，多个new {it.id,it.name}）
            .ToStorageAsync(); //将数据进行分组

        await x.AsInsertable.ExecuteCommandAsync();

        //电话修改删除小程序认证
        var updateList = x.UpdateList.Select(z => z.Item).ToList();
        await UpdateSysOauthUser(updateList);

        //重点看这一行更新要过滤掉实体主键
        await x.AsUpdateable.IgnoreColumns(z => z.Id)
            .IgnoreColumns(z => new { z.Km2Allocate, z.Km3Allocate, z.SimulateKm2Allocate, z.SimulateKm3Allocate })
            .IgnoreColumns(ignoreAllNullColumns: true)
            .ExecuteCommandAsync();

        ////发通知
        //await _sysNoticeService.FeedbackNotification(new FeedbackNotificationInput
        //{
        //    UserId = userId,
        //    Title = $"【{fileName}同步完成】",
        //    Content = $"添加{x.InsertList.Count}条数据。修改{x.UpdateList.Count}条数据。\n"
        //});
    }

    /// <summary>
    /// 电话修改删除小程序认证
    /// </summary>
    /// <param name="updateList"></param>
    private async Task UpdateSysOauthUser(List<Student> updateList)
    {
        if (!updateList.Any()) return;
        List<SysOauthUser> oauthList = new();
        List<Student> deleteList = new();
        foreach (var item in updateList)
        {
            var student = await _studentRep
                .Context.Queryable<Student>()
                .Where(u => u.CardId == item.CardId && u.Phone != item.Phone)
                .FirstAsync();
            if (student != null)
            {
                var oauthUser = await _sysOauthUserRep
                    .Context.Queryable<SysOauthUser>()
                    .Where(u => u.Phone == student.Phone)
                    .FirstAsync();
                if (oauthUser != null)
                {
                    oauthUser.IsDeleted = true;
                    oauthList.Add(oauthUser);
                    deleteList.Add(item);
                }
            }
        }
        await _sysOauthUserRep.UpdateAsync(oauthList);
        DeleteStudentCache(deleteList);
    }

    /// <summary>
    /// 导入模板下载
    /// </summary>
    /// <returns></returns>
    [HttpGet("/student/downloadtemplate")]
    public IActionResult DownLoadTemplate()
    {
        var filePath = Path.Combine(
            App.WebHostEnvironment.WebRootPath,
            CommonConst.IMPORTFILE_DIR,
            "学员导入模板.xls"
        );
        var fileName = HttpUtility.UrlEncode("学员导入模板.xls", Encoding.GetEncoding("UTF-8"));
        var result = new FileStreamResult(
            new FileStream(filePath, FileMode.Open),
            "application/octet-stream"
        )
        {
            FileDownloadName = fileName
        };
        return result;
    }

    /// <summary>
    /// 修改学员头像
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/student/updateAvatar")]
    public async Task UpdateAvatar(UploadStudentAvatarInput input)
    {
        var student = await _studentRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        var faceMode = await _sysConfigService.GetConfigCache("Baidu_Face");
        if ("true".Equals(faceMode))
        {
            if (input.Avatar ==0)
            {
                if (!student.Avatar.IsNullOrWhiteSpace())
                {
                    await _baiduFace.UserDeleteAsync("studentFace", student.Id.ToString());
                }
            }
            else 
            {
                if (student.Avatar.IsNullOrWhiteSpace())
                {
                    var img = await _sysFileService.DownloadFileBase64(input.Avatar);
                    await _baiduFace.UserAddAsync(img, "BASE64", "studentFace", student.Id.ToString());
                }
                else
                {
                    var img = await _sysFileService.DownloadFileBase64(input.Avatar);
                    await _baiduFace.UserUpdateAsync(img, "BASE64", "studentFace", student.Id.ToString());
                }
            }
        }
        if (input.Avatar == 0)
        {
            student.Avatar = "";
        }else {
            student.Avatar = input.Avatar.ToString();
        }
        await _studentRep
            .AsUpdateable(student)
            .UpdateColumns(u=> new {u.Avatar,u.UpdatedTime,u.UpdatedUserId,u.UpdatedUserName })
            .ExecuteCommandAsync();
    }

    /// <summary>
    /// 发放库存
    /// </summary>
    /// <returns></returns>
    [HttpPost("/student/openDeviceTrain")]
    public async Task OpenDeviceTrain(OpenDeviceTrainInput input)
    {
        var student = await _studentRep.SingleAsync(o => o.Id == input.Id);
        
        if (student == null || student.State != StudentState.在训)
        {
            throw Oops.Bah("不存在此学员或非在训");
        }

        if (student.TrainLeftMinute == -1)
        {
            throw Oops.Bah("无限时长无需发放库存");
        }

        var loginUser = UserManager.GetLoginUser();
        var tenant = await _tenantRep.SingleAsync(o => o.Id == loginUser.TenantId);

        if (tenant == null)
        {
            throw Oops.Bah("不存在此租户");
        }

        if (tenant.TrainInventory < 1)
        {
            throw Oops.Bah("当前无模拟库存");
        }

        try
        {
            await _tenantRep.Ado.BeginTranAsync();
            await _studentRep.Ado.BeginTranAsync();
            var success = await _tenantRep.AsUpdateable()
                .Where(o => o.Id == loginUser.TenantId && o.TrainInventory > 0)
                .SetColumns(o => new SysTenant
                {
                    TrainInventory = o.TrainInventory - 1
                })
                .ExecuteCommandAsync();//扣减驾校库存

            if (success < 1)
            {
                throw Oops.Bah("当前无模拟库存");
            }

            var log = await _trainInventoryLogRep.Where(o => o.TenantId == loginUser.TenantId && o.LeftInventory > 0)
                .OrderBy(o => o.Id).FirstAsync();

            if (log == null)
            {
                throw Oops.Bah("当前无模拟库存");
            }

            var success2 = await _trainInventoryLogRep.AsUpdateable()
                .Where(o => o.Id == log.Id && o.LeftInventory > 0)
                .SetColumns(o => new TrainInventoryLog
                {
                    LeftInventory = o.LeftInventory - 1
                })
                .ExecuteCommandAsync();//扣减驾校库存

            if (success2 < 1)
            {
                throw Oops.Bah("当前无模拟库存");
            }

            if (log.TrainMinute == -1)
            {
                student.TrainLeftMinute = -1;
                await _studentRep.AsUpdateable()
                .Where(o => o.Id == input.Id)
                .SetColumns(o => o.TrainLeftMinute, -1)
                .ExecuteCommandAsync();
            }
            else
            {
                student.TrainLeftMinute += log.TrainMinute;
                await _studentRep.AsUpdateable()
                .Where(o => o.Id == input.Id)
                .SetColumns(o => new Student
                {
                    TrainLeftMinute = o.TrainLeftMinute + log.TrainMinute
                })
                .ExecuteCommandAsync();
            }

            await _trainTimeLogRep.InsertAsync(new TrainTimeLog
            {
                AddMinute = student.TrainLeftMinute,
                StudentId = student.Id,
                TrainLeftMinute = student.TrainLeftMinute,
                Remark = "发放库存",
                TenantId = student.TenantId,
                CreatedTime = DateTime.Now,
                CreatedUserId = loginUser.UserId,
                CreatedUserName = student.Name,
                CreateOrgId = loginUser.OrgId,
                DeviceId = loginUser.DeviceId
            });
            await _studentRep.Ado.CommitTranAsync();
            await _tenantRep.Ado.CommitTranAsync();
            _logger.LogInformation("{0} 学员发放库存成功{1} {2}", tenant.Name, student.Name, student.Phone);
        }
        catch (Exception e)
        {
            await _studentRep.Ado.RollbackTranAsync();
            await _tenantRep.Ado.RollbackTranAsync();
            _logger.LogError(e, "{0} 学员发放库存失败{1} {2}", tenant.Name, student.Name, student.Phone);
        }
    }

    //[NonAction]
    //public Expression<Func<Student, bool>> GetHeadInfo(StudentHeadInfo studentHeadInfo)
    //{
    //    Expression<Func<Student, bool>> exp = u => true;
    //    switch (studentHeadInfo)
    //    {
    //        case StudentHeadInfo.全部:
    //            exp = u => true;
    //            break;
    //        case StudentHeadInfo.在训:
    //            exp = u => u.State == StudentState.在训;
    //            break;
    //        case StudentHeadInfo.毕业:
    //            exp = u => u.State == StudentState.毕业;
    //            break;
    //        case StudentHeadInfo.科一:
    //            exp = u =>
    //                (u.ExamOneState == false || u.ExamOneState == null) && u.ExamTwoState == null;
    //            break;
    //        case StudentHeadInfo.科二:
    //            exp = u =>
    //                (u.ExamTwoState == false || u.ExamTwoState == null)
    //                && u.ExamThreeState == null
    //                && u.ExamOneState == true;
    //            break;
    //        case StudentHeadInfo.科三:
    //            exp = u =>
    //                (u.ExamThreeState == false || u.ExamThreeState == null)
    //                && u.ExamFourState == null
    //                && u.ExamTwoState == true;
    //            break;
    //        case StudentHeadInfo.科四:
    //            exp = u =>
    //                (u.ExamFourState == false || u.ExamFourState == null)
    //                && u.ExamThreeState == true;
    //            break;
    //        case StudentHeadInfo.退学:
    //            exp = u => u.State == StudentState.退学;
    //            break;
    //        case StudentHeadInfo.其他:
    //            exp = u =>
    //                u.State != StudentState.退学
    //                && u.State != StudentState.在训
    //                && u.State != StudentState.毕业;
    //            break;
    //    }
    //    return exp;
    //}

    /// <summary>
    /// 删除小程序缓存
    /// </summary>
    /// <param name="deleteStudentCache"></param>
    private async Task DeleteStudentCache(List<Student> deleteStudentCache)
    {
        if (!deleteStudentCache.Any()) return;
        var keys = new List<string>();

        foreach (var item in deleteStudentCache)
        {
            var studentStateKey = $"StudentState:StudentState_{item.Id}";
            var isTransferKey = $"IsTransfer:IsTransfer_{item.Id}";
            keys.Add(studentStateKey);
            keys.Add(isTransferKey);
        }

        await _redisClient.DelAsync(keys.ToArray());
    }

    ///// <summary>
    ///// 登出大模拟器
    ///// </summary>
    ///// <param name="input"></param>
    ///// <returns></returns>
    //[HttpPost("student/logoutDevice")]
    //[StudentApi]
    //public async Task LogoutDevice(StudentSessionSliding input)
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
}
