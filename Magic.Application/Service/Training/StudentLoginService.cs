using Azure.Core;
using FreeRedis;
using Furion.DataEncryption;
using Furion.DataEncryption.Extensions;
using Furion.LinqBuilder;
using Hangfire;
using Magic.Application;
using Magic.Application.Entity;
using Magic.Application.Entity.Device;
using Magic.Application.Plugins.Dxjd;
using Magic.Application.Plugins.Dxjd.Dto;
using Magic.Application.Service.Training.Dto;
using Magic.Application.Util;
using Magic.Core.SqlSugar;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Diagnostics;

namespace Magic.Core.Service;

/// <summary>
/// 学员登录授权相关服务
/// </summary>
[ApiDescriptionSettings("Application", Name = "student", Order = 160)]
[AllowAnonymous]
public class StudentLoginService : IStudentLoginService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<AllStudent> _allStudentRep; // 所有学员表仓储
    private readonly SqlSugarRepository<SysTenant> _sysTenantRep;
    private readonly SqlSugarRepository<TrainInventoryLog> _trainInventoryLogRep;
    private readonly IHubContext<DeviceHub> _hubContext;
    private readonly ILogger<StudentLoginService> _logger;
    private readonly DxjdJiShiApi _dxjdJiShiApi;
    private readonly IpLocationService _ipLocationService;
    private static RootObject _proCitys;

    public StudentLoginService(SqlSugarRepository<AllStudent> allStudentRep,
        SqlSugarRepository<SysTenant> sysTenantRep,
        ILogger<StudentLoginService> logger,
        IpLocationService ipLocationService,
        SqlSugarRepository<TrainInventoryLog> trainInventoryLogRep,
        DxjdJiShiApi dxjdJiShiApi,
        IHubContext<DeviceHub> hubContext)
    {
        _allStudentRep = allStudentRep;
        _sysTenantRep = sysTenantRep;
        _hubContext = hubContext;
        _logger = logger;
        _dxjdJiShiApi = dxjdJiShiApi;
        _ipLocationService = ipLocationService;
        _trainInventoryLogRep = trainInventoryLogRep;
    }

    /// <summary>
    /// 学员扫码模拟器在APP已登录通知
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("student/appLoggedIn")]
    public async Task<string> AppLoggedIn([FromBody] StudentAppLoggedInInput input)
    {
        try
        {
            input.Mobile = input.Mobile.ToAESDecrypt(CommonConst.AesKey);
        }
        catch (Exception)
        {
            throw Oops.Bah("请加密登录");
        }

        if (input.Mobile.IsPhone() == false)
        {
            throw Oops.Bah("请输入正确的加密手机号");
        }

        _logger.LogDebug("appLoggedIn {0}", JSON.Serialize(input));
        var accessToken = await LoginSuccess("AppLoggedIn", input);
        return accessToken;
    }

    private async Task<string> LoginSuccess(string type, StudentAppLoggedInInput input)
    {
        var tenant = await _sysTenantRep.Where(o => o.Id == input.TenantId).Select(o => new SysTenant
        {
            Id = o.Id,
            Name = o.Name,
            NewTrainTime = o.NewTrainTime,
            TrainTempFree = o.TrainTempFree,
            AutoOpenTrain = o.AutoOpenTrain,
            TrainInventory = o.TrainInventory,
            PlatSchoolId = o.PlatSchoolId
        }).FirstAsync();

        if (tenant == null)
        {
            throw Oops.Bah("不存在此租户");
        }

        if (input.PlatSchoolId.IsNullOrEmpty())
        {
            //非jp5学员登录允许登录-后台录入的如教练和测试人员
        }
        else if (tenant.PlatSchoolId.IsNullOrEmpty() == false && CommonConst.TestPhones.Contains(input.Mobile) == false)
        {
            if (tenant.PlatSchoolId.Contains(input.PlatSchoolId) == false)
            {
                _logger.LogWarning("串号{0} {1}", JSON.Serialize(input), JSON.Serialize(tenant));
                throw Oops.Bah("只允许{0}学员登录，若有误请联系工作人员", tenant.Name);
            }
        }

        var user = _allStudentRep.Queryable
            .WhereIF(input.TenantId > 0, m => m.TenantId == input.TenantId).First(u =>
                u.Phone == input.Mobile);
        var tdb = SqlSugarFactory.GetClient(nameof(Student), input.TenantId);
        var loginUser = UserManager.GetLoginUser();
        var device = await tdb.Queryable<Device>().SingleAsync(o => o.Id == input.DeviceId);

        if (device == null)
        {
            _logger.LogWarning("登录不存在此模拟器{0}", JSON.Serialize(input));
            throw Oops.Bah("不存在此模拟器");
        }

        if (device.TenantId != input.TenantId)
        {
            throw Oops.Bah("登录的模拟器不属于此驾校");
        }

        var student = tdb.Queryable<Student>().First(o => o.Phone == input.Mobile);

        if (user == null)
        {
            if (student == null)
            {
                if (input.PlatId.IsNullOrEmpty() && type == "JiShiLoggedIn")
                {
                    throw Oops.Bah("请联系驾校后台录入学员再登录");
                }

                student = new Student
                {
                    Id = YitIdHelper.NextId(),
                    Name = input.Name,
                    Phone = input.Mobile,
                    CardId = input.IdCard,
                    Avatar = input.Image,
                    ExamType = input.TopicType,
                    TenantId = input.TenantId,
                    OrgId = input.OrgId,
                    CreateOrgId = input.OrgId,
                    PlatId = input.PlatId,
                    PlatSchoolId = input.PlatSchoolId
                };

                await InitTrainLeftMinute(input, tenant, tdb, student);
                student = await tdb.Insertable(student).ExecuteReturnEntityAsync();
            }
            else
            {
                student.Name = input.Name;
                student.CardId = input.IdCard;
                student.Avatar = input.Image;
                student.ExamType = input.TopicType;
                student.TenantId = input.TenantId;
                student.OrgId = input.OrgId;

                if (input.PlatId.IsNullOrEmpty())
                {
                    input.PlatId = student.PlatId; //选错地区会导致拉不动学员，从数据库补充platId回去
                    input.PlatSchoolId = student.PlatSchoolId;
                }
                else
                {
                    student.PlatId = input.PlatId;
                    student.PlatSchoolId = input.PlatSchoolId;
                }
                
                await InitTrainLeftMinute(input, tenant, tdb, student);
                await tdb.Updateable(student).ExecuteCommandAsync();
            }

            user = student.Adapt<AllStudent>();
            await _allStudentRep.InsertAsync(user);
        }
        else
        {
            var addMinute = await InitTrainLeftMinute(input, tenant, tdb, student);

            if (addMinute || input.PlatId != student.PlatId)
            {
                if (input.PlatId.IsNullOrEmpty())
                {
                    input.PlatId = student.PlatId; //选错地区会导致拉不动学员，从数据库补充platId回去
                    input.PlatSchoolId = student.PlatSchoolId;
                }
                else
                {
                    student.PlatId = input.PlatId;
                    student.PlatSchoolId = input.PlatSchoolId;
                }

                await tdb.Updateable(student).ExecuteCommandAsync();
            }
        }

        int expiredTime = 24 * 60;
        var accessToken = JWTEncryption.Encrypt(new Dictionary<string, object>
        {
            {ClaimConst.CLAINM_USERID, user.Id},
            {ClaimConst.TENANT_ID, input.TenantId},
            {ClaimConst.CLAINM_ACCOUNT, user.Phone},
            {ClaimConst.CLAINM_NAME, user.Name},
            {ClaimConst.CLAINM_ADMINTYPE, AdminType.Student},
            {ClaimConst.CLAINM_TENANT_NAME, tenant.Name },
            {ClaimConst.CLAINM_OrgId, input.OrgId},
            {ClaimConst.CLAINM_DeviceId, input.DeviceId}
        }, expiredTime);

        if (tenant.TrainTempFree > DateTime.Now)
        {
            student.TrainLeftMinute = -1;
        }
        
        _logger.LogDebug("{0} {1} {2} {3}", type, accessToken, JSON.Serialize(input), student.TrainLeftMinute);
        await _hubContext.Clients.Group(input.DeviceId.ToString()).SendAsync("LoggedIn", accessToken, input, student.TrainLeftMinute, student);
        return accessToken;
    }
    
    /// <summary>
    /// 初始化学员的训练剩余时长
    /// </summary>
    /// <param name="input"></param>
    /// <param name="tenant"></param>
    /// <param name="tdb"></param>
    /// <param name="student"></param>
    /// <returns></returns>
    private async Task<bool> InitTrainLeftMinute(StudentAppLoggedInInput input, SysTenant tenant, SqlSugarScope tdb, Student student)
    {
        if (student.TrainLeftMinute < 0)
        {
            return false;
        }

        if (student.TrainLeftMinute > 0)
        {
            var notEndTrains = await tdb.Queryable<TrainTimeLog>()
            .Where(o => (o.DeviceId == input.DeviceId || o.CreatedUserName == student.Name) && o.EndTime != null && o.TrainTime == null)
            .ToListAsync();

            if (notEndTrains.Count > 0)
            {
                _logger.LogWarning("未登出{0} {1}", JSON.Serialize(notEndTrains), JSON.Serialize(input));

                foreach (var item in notEndTrains)
                {
                    await TrainEnd(item, tdb); //模拟器开始训练时，自动把之前未结束的训练结束了
                    BackgroundJob.Enqueue<StudentLoginService>(x => x.BuChuan(item.TenantId.Value, item.StudentId, item.Iat));
                }

                if (notEndTrains.Any(o => o.StudentId == student.Id))
                {
                    student.TrainLeftMinute = await tdb.Queryable<Student>().Where(o => o.Id == student.Id)
                        .Select(o => o.TrainLeftMinute).FirstAsync();//登录时自动结算该模拟器未结束的训练
                }
            }

            return false;
        }

        if (tenant.NewTrainTime > 0)
        {
            var hasAddMinute = await tdb.Queryable<TrainTimeLog>().AnyAsync(o => o.StudentId == student.Id);

            if (hasAddMinute == false) //未享受新人福利的并且未充值过的可以享受新人福利
            {
                student.TrainLeftMinute = tenant.NewTrainTime.Value;
                await tdb.Insertable(new TrainTimeLog
                {
                    AddMinute = tenant.NewTrainTime.Value,
                    StudentId = student.Id,
                    Remark = "新人赠送训练时长",
                    CreatedUserId = student.Id,
                    CreatedUserName = student.Name,
                    CreateOrgId = input.OrgId,
                    TenantId = input.TenantId,
                    DeviceId = input.DeviceId,
                    TrainLeftMinute = tenant.NewTrainTime.Value
                }).ExecuteCommandAsync();
                return true;
            }
        }

        if (tenant.AutoOpenTrain && tenant.TrainInventory > 0)
        {
            var hasKuCun = await tdb.Queryable<TrainTimeLog>().AnyAsync(o => o.StudentId == student.Id && o.Remark == "发放库存");

            if (hasKuCun)
            {
                return false; //每个学员只能自动发放一次库存
            }

            try
            {
                await _sysTenantRep.Ado.BeginTranAsync();
                await tdb.Ado.BeginTranAsync();

                var result = await _sysTenantRep.AsUpdateable()
        .Where(o => o.Id == input.TenantId && o.TrainInventory > 0)
        .SetColumns(o => new SysTenant
        {
            TrainInventory = o.TrainInventory - 1
        })
        .ExecuteCommandAsync();//扣减驾校库存

                if (result > 0)
                {
                    var log = await _trainInventoryLogRep.Where(o => o.TenantId == tenant.Id && o.LeftInventory > 0)
                    .OrderBy(o => o.Id).FirstAsync();

                    if (log != null)
                    {
                        var success = await _trainInventoryLogRep.AsUpdateable()
                        .Where(o => o.Id == log.Id && o.LeftInventory > 0)
                        .SetColumns(o => new TrainInventoryLog
                        {
                            LeftInventory = o.LeftInventory - 1
                        })
                        .ExecuteCommandAsync();//扣减驾校库存

                        if (success > 0)
                        {
                            if (log.TrainMinute == -1)
                            {
                                student.TrainLeftMinute = -1;
                                await tdb.Updateable<Student>()
                                .Where(o => o.Id == student.Id)
                                .SetColumns(o => o.TrainLeftMinute, -1)
                                .ExecuteCommandAsync();
                            }
                            else
                            {
                                student.TrainLeftMinute += log.TrainMinute;
                                await tdb.Updateable<Student>()
                                .Where(o => o.Id == student.Id)
                                .SetColumns(o => new Student
                                {
                                    TrainLeftMinute = o.TrainLeftMinute + log.TrainMinute
                                })
                                .ExecuteCommandAsync();
                            }

                            await tdb.Insertable(new TrainTimeLog
                            {
                                AddMinute = log.TrainMinute,
                                StudentId = student.Id,
                                TrainLeftMinute = student.TrainLeftMinute,
                                Remark = "发放库存",
                                TenantId = input.TenantId,
                                CreatedTime = DateTime.Now,
                                CreatedUserName = student.Name,
                                CreateOrgId = input.OrgId,
                                DeviceId = input.DeviceId
                            }).ExecuteCommandAsync();
                            await _sysTenantRep.Ado.CommitTranAsync();
                            await tdb.Ado.CommitTranAsync();
                            return true;
                        }
                    }
                }

                await _sysTenantRep.Ado.RollbackTranAsync();
                await tdb.Ado.RollbackTranAsync();
            }
            catch (Exception)
            {
                await _sysTenantRep.Ado.RollbackTranAsync();
                await tdb.Ado.RollbackTranAsync();
            }
        }

        return false;
    }

    /// <summary>
    /// 用户登录
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("student/login")]
    public async Task<string> Login([FromBody] StudentLoginInput input)
    {
        _logger.LogDebug("student/login {0}", input.Mobile);
        input.Mobile = input.Mobile.ToAESDecrypt(CommonConst.AesKey);

        if (input.Mobile.IsPhone() == false)
        {
            throw Oops.Bah("请输入正确的加密手机号");
        }

        var user = _allStudentRep.Queryable
            .First(u =>
                u.Phone == input.Mobile);

        if (user == null)
        {
            throw Oops.Oh("不存在此学员 {0}", input.Mobile);
        }

        var tenantName = _sysTenantRep.Where(o => o.Id == user.TenantId).Select(o => o.Name).First();

        if (tenantName.IsNullOrEmpty())
        {
            throw Oops.Bah("不存在此租户");
        }

        int expiredTime = 24 * 60;
        var accessToken = JWTEncryption.Encrypt(new Dictionary<string, object>
        {
            {ClaimConst.CLAINM_USERID, user.Id},
            {ClaimConst.TENANT_ID, user.TenantId},
            {ClaimConst.CLAINM_ACCOUNT, input.Mobile},
            {ClaimConst.CLAINM_NAME, user.Name},
            {ClaimConst.CLAINM_ADMINTYPE, AdminType.Student},
            {ClaimConst.CLAINM_TENANT_NAME, tenantName },
            {ClaimConst.CLAINM_OrgId, user.OrgId},
            {ClaimConst.CLAINM_DeviceId, input.DeviceId}
        }, expiredTime);

        return accessToken;
    }

    /// <summary>
    /// 学员登录-计时平台登录
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("student/jiShiLogin")]
    public async Task<string> JsShiLogin([FromBody] StudentJiShiLoginInput input)
    {
        input.Name = input.Name.Trim();
        input.IdCard = input.IdCard.Replace("x", "X").Trim();
        var jishiInput = input.Adapt<PullGuoJiaoStudentDocumentInput>();
        var result = await _dxjdJiShiApi.PullGuoJiaoStudentDocument(jishiInput);

        if (!result.Success)
        {
            _logger.LogWarning("学员档案拉取失败 {0} {1}", result.Message, JSON.Serialize(input));
            //throw Oops.Bah("学员档案拉取失败 {0}", result.Message);
            var tdb = SqlSugarFactory.GetClient(nameof(Student), input.TenantId);
            var student = tdb.Queryable<Student>().First(o => o.CardId == input.IdCard && o.Name == input.Name && o.State == StudentState.在训);
            if (student == null) throw Oops.Bah("不存在此学员或非在训");

            result.Data = new PullGuoJiaoStudentDocumentOutput
            {
                Image = student.Avatar,
                Mobile = student.Phone,
                TopicType = student.ExamType,
                Name = student.Name,
                IdCard = student.CardId
            };
        }

        var accessToken = await LoginSuccess("JiShiLoggedIn", new StudentAppLoggedInInput
        {
            DeviceId = input.DeviceId,
            OrgId = input.OrgId,
            TenantId = input.TenantId,
            Name = result.Data.Name,
            IdCard = result.Data.IdCard,
            Image = result.Data.Image,
            Mobile = result.Data.Mobile,
            TopicType = result.Data.TopicType,
            PlatId = result.Data.PlatId,
            PlatSchoolId = result.Data.PlatSchoolId,
            PlatSchoolName = result.Data.PlatSchoolName
        });
        return accessToken;
    }

    /// <summary>
    /// 学员登录-自由登录
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("student/freeLogin")]
    public async Task<string> FreeLogin([FromBody] StudentFreeLoginInput input)
    {
        if (input.Phone.IsPhone() == false)
        {
            throw Oops.Bah("请输入正确的手机号");
        }

        input.Name = input.Name.Trim();
        

        var accessToken = await LoginSuccess("FreeLoggedIn", new StudentAppLoggedInInput
        {
            DeviceId = input.DeviceId,
            OrgId = input.OrgId,
            TenantId = input.TenantId,
            Name = input.Name,
            Mobile = input.Phone
        });

        return accessToken;
    }

    /// <summary>
    /// 根据IP获取省市
    /// </summary>
    /// <returns></returns>
    [HttpGet("getCity")]
    public object GetCity(string ip = null)
    {
        if (ip.IsNullOrEmpty())
        {
            ip = App.HttpContext.GetRemoteIpAddressToIPv4();
        }
        
        var region = _ipLocationService.Locate(ip);

        return new
        {
            Ip = ip,
            region.Province,
            region.City
        };
    }

    /// <summary>
    /// 根据IP获取省市
    /// </summary>
    /// <returns></returns>
    [HttpGet("getCityWithId")]
    public object GetCityWithId()
    {
        var ip = App.HttpContext.GetRemoteIpAddressToIPv4();
        var (Province, City) = _ipLocationService.Locate(ip);
        var provinceId = string.Empty;
        var cityId = string.Empty;

        if (_proCitys == null)
        {
            var path = Path.Combine(
                App.HostEnvironment.ContentRootPath,
                "wwwroot",
                "data",
                "distGolData.js"
            );

            _proCitys = JSON.Deserialize<RootObject>(File.ReadAllText(path));
        }

        if (Province.IsNullOrEmpty())
        {
            provinceId = "340000"; //默认选中安徽滁州
            cityId = "341100";
        }
        else
        {
            var p = _proCitys.prov.Find(o => o.dv.Contains(Province));

            if (p == null)
            {
                _logger.LogWarning("未找到省{0} {1} {2}", ip, Province, City);
                provinceId = "340000"; //默认选中安徽滁州
                cityId = "341100";
            }
            else
            {
                provinceId = p.did;
                var pPre = p.did.Substring(0, 2);
                //string city;

                //switch (City) //处理部分城市名称不一致的情况
                //{
                //    //case "海东市":
                //    //    city = "海东地区";
                //    //    break;
                //    default:
                //        city = City;
                //        break;
                //}

                var c = _proCitys.city.Find(o => o.did.StartsWith(pPre) && o.dv.Contains(City));

                if (c == null)
                {
                    _logger.LogWarning("未找到市{0} {1} {2}", ip, Province, City);
                    c = _proCitys.city.First(o => o.did.StartsWith(pPre));
                }

                cityId = c.did;
            }
        }

        return new
        {
            Ip = ip,
            Province,
            City,
            Pid = provinceId,
            Cid = cityId
        };
    }

    /// <summary>
    /// 计时数据上传
    /// </summary>
    [HttpPost("/jishi/upload/buchuan")]
    public async Task UploadBuChuan(UploadTrainRecordBuChuanInput input)
    {
        var uInput = input.Adapt<UploadTrainRecordInput>();
        var result = await _dxjdJiShiApi.UploadTrainRecord(uInput);

        if (!result.Success)
        {
            _logger.LogError("上传计时培训数据失败 {0} {1}", result.Message, JSON.Serialize(input));
            //throw Oops.Bah("上传计时培训数据失败 {0}", result.Message);
        }

        var scope = SqlSugarFactory.GetClient(nameof(JiShiLog), input.TenantId);
        var name = await scope.Queryable<Student>().Where(o => o.Id == input.UserId)
            .Select(o => o.Name).FirstAsync();

        if (string.IsNullOrEmpty(name))
        {
            throw Oops.Bah("不存在此学员");
        }

        var log = new JiShiLog
        {
            DeviceId = input.DeviceId,
            //StartTime = input.StartTicks.ToDateTime(),
            //EndTime = input.EndTicks.ToDateTime(),
            StartTicks = input.StartTicks,
            EndTicks = input.EndTicks,
            Latitude = input.Latitude,
            Longitude = input.Longitude,
            Status = result.Success ? 1 : 2,
            Subject = input.Subject,
            StudentId = input.UserId,
            TrainMileage = input.TrainMileage,
            TenantId = input.TenantId,
            CreateOrgId = input.OrgId,
            CreatedTime = DateTime.Now,
            CreatedUserId = input.UserId,
            CreatedUserName = name,
            Iat = input.Iat
        };

        if (!input.TrainDetailUrl.IsNullOrEmpty())
        {
            var start = input.TrainDetailUrl.LastIndexOf('/') + 1;
            var id = input.TrainDetailUrl.Substring(start).Replace(".txt", "");
            log.DetailId = long.Parse(id);
        }
        var signList = input.SignList.Select(o => o.PhotoUrl.Substring(o.PhotoUrl.LastIndexOf('/') + 1));
        var sysFileRep = App.GetRequiredService<SqlSugarRepository<SysFile>>();
        var ids = await sysFileRep.Where(o => signList.Contains(o.FileObjectName)).Select(o => o.Id).ToListAsync();
        log.SignList = string.Join(',', ids);
        await scope.Insertable<JiShiLog>(log).ExecuteCommandAsync();
    }

    /// <summary>
    /// 计时数据补传
    /// </summary>
    [HttpPost("/jishi/buchuan")]
    public async Task<string> BuChuan(long tenantId, long userId, int iat)
    {
        var scope = SqlSugarFactory.GetClient(nameof(JiShiLog), tenantId);
        var hasJiShi = await scope.Queryable<JiShiLog>().AnyAsync(o => o.Iat == iat && o.StudentId == userId);

        if (hasJiShi)
        {
            return "已存在此计时无需重复上传";
        }

        var log = await scope.Queryable<TrainTimeLog>().FirstAsync(o => o.StudentId == userId && o.Iat == iat);

        if (log == null)
        {
            return "不存在此计时";
        }

        if (log.TrainTime == null)
        {
            return "训练未结束并结算";
        }

        if (log.TrainTime.Value.TotalMinutes < 8)
        {
            return "训练时间小于8分钟不上传";
        }

        var user = new LoginUser
        {
            UserId = userId,
            iat = iat
        };

        var redisClient = App.GetService<IRedisClient>();
        var key = CommonConst.CacheJishiKey(user);
        var input = await redisClient.GetAsync<UploadTrainRecordBuChuanInput>(key);

        if (input == null)
        {
            return "缓存未找到此计时";
        }

        input.Imei = await scope.Queryable<Device>().Where(o => o.Id == input.DeviceId).Select(o => o.DeviceNo).FirstAsync();

        if (input.Imei.IsNullOrEmpty())
        {
            return "未找到此模拟器";
        }

        input.EndTicks = log.EndTime.Value.ToTimestamp();
        var imgKey = CommonConst.CacheJishiImageKey(user);
        var imgs = await redisClient.GetAsync<Dictionary<string, long>>(imgKey);

        if (imgs == null || imgs.Count == 0)
        {
            _logger.LogWarning("补传失败无图片 {0}", JSON.Serialize(input));
            return "此计时未上传图片";
        }

        var findJiShi = await scope.Queryable<JiShiLog>().Where(o => o.DeviceId == input.DeviceId && o.Latitude > 0).OrderByDescending(o => o.Id).FirstAsync();

        if (findJiShi != null)
        {
            input.Longitude = findJiShi.Longitude;
            input.Latitude = findJiShi.Latitude;
        }
        else
        {
            input.Longitude = 113.266001;
            input.Latitude = 23.131701;
        }

        foreach (var item in imgs)
        {
            input.SignList.Add(new SignListPhoto
            {
                PhotoUrl = item.Key,
                Type = 3,
                Ticks = item.Value
            });
        }

        var firstImg = input.SignList[0];
        firstImg.Type = 1;

        if (firstImg.Ticks < input.StartTicks)
        {
            firstImg.Ticks = input.StartTicks;
        }

        if (input.SignList.Count == 1)
        {
            input.SignList.Add(new SignListPhoto
            {
                PhotoUrl = firstImg.PhotoUrl,
                Type = 2,
                Ticks = input.EndTicks
            });
        }
        else
        {
            var lastImg = input.SignList.Last();

            if (lastImg.PhotoUrl.Contains("SignOut"))
            {
                lastImg.Type = 2;

                if (lastImg.Ticks > input.EndTicks)
                {
                    lastImg.Ticks = input.EndTicks;
                }
            }
            else
            {
                input.SignList.Add(new SignListPhoto
                {
                    PhotoUrl = firstImg.PhotoUrl,
                    Type = 2,
                    Ticks = input.EndTicks,
                    LiveBody = 3,
                    MatchResult = 3
                });
            }
        }

        var minutes = (input.EndTicks - input.StartTicks) / 60000;
        var random = new Random();

        if (input.SigninCode.IsNullOrEmpty())
        {
            var ticks = input.StartTicks;
            var minuteInput = new AddJiShiMinuteInput
            {
                DataVersion = 1,
                Imei = input.Imei,
                StartTicks = input.StartTicks,
                TrainDetail = new List<TrainDetailDto>()
            };

            for (int i = 0; i < minutes; i++)
            {
                ticks += 60000;//每分钟一条分钟学时
                var speed = random.Next(0, 120000);

                minuteInput.TrainDetail.Add(new TrainDetailDto
                {
                    ms = speed + random.Next(10, 1000),
                    ml = speed / 60,
                    sp = speed,
                    es = speed / 36,
                    ac = 1,
                    dr = 0,
                    em = 0,
                    eo = 0,
                    eh = 50,
                    gt = ticks
                });

            }

            input.TrainMileage = minuteInput.TrainDetail.Sum(o => o.ml);
            input.TrainDetailUrl = await AddJiShiMinute2(minuteInput);
        }
        else if (input.SignoutCode.IsNullOrEmpty())
        {
            _logger.LogWarning("缺广东签退码{0}", JSON.Serialize(input));
            return "缺少广东签退码";
        }
        else
        {
            var speed = random.Next(100, 90000);
            input.TrainMileage = (int)(speed * minutes);
        }

        _logger.LogInformation("补传计时{0}", JSON.Serialize(input));
        input.Iat = iat;
        await UploadBuChuan(input);
        return "";
    }

    /// <summary>
    /// 自动补传最近1天未正常结束的训练
    /// </summary>
    /// <returns></returns>
    public async Task AutoCompleteTrain()
    {
        var tenants = await _sysTenantRep.Where(o => o.Type == TenantTypeEnum.School).ToListAsync();
        var beginTime = DateTime.Now.AddDays(-1);

        foreach (var item in tenants)
        {
            var scope = SqlSugarFactory.GetClient(nameof(JiShiLog), item.Id);
            var unCompleteTrains = await scope.Queryable<TrainTimeLog>().Where(o => o.CreatedTime > beginTime && o.EndTime != null && o.TrainTime == null).ToListAsync();

            foreach (var train in unCompleteTrains)
            {
                if (DateTime.Now.Subtract(train.EndTime.Value).TotalMinutes > 2)
                {
                    await TrainEnd(train, scope);
                    await BuChuan(item.Id, train.StudentId, train.Iat);
                }            
            }
        }
    }

    private async Task TrainEnd(TrainTimeLog train, SqlSugarScope scope)
    {
        var student = await scope.Queryable<Student>().FirstAsync(o => o.Id == train.StudentId);
        if (student == null) return;
        train.TrainTime = train.EndTime.Value.Subtract(train.StartTime.Value);
        var trainTempFree = await _sysTenantRep.Where(o => o.Id == train.TenantId).Select(o => o.TrainTempFree).FirstAsync();

        if (trainTempFree > train.StartTime)
        {
            train.TrainLeftMinute = student.TrainLeftMinute;
        }
        else if (student.TrainLeftMinute == 0)
        {
            return;
        }
        else
        {
            if (student.TrainLeftMinute > 0)
            {
                train.AddMinute = -(int)train.TrainTime.Value.TotalMinutes;
                train.TrainLeftMinute = student.TrainLeftMinute + train.AddMinute;

                if (train.TrainLeftMinute < 0)
                {
                    train.AddMinute = -student.TrainLeftMinute;
                    train.TrainLeftMinute = 0;
                }

                student.TrainLeftMinute = train.TrainLeftMinute;
                await scope.Updateable(student)
                .UpdateColumns(nameof(Student.TrainLeftMinute))
                .ExecuteCommandAsync();
            }
            else
            {
                train.AddMinute = 0;
                train.TrainLeftMinute = -1;
            }
        }

        await scope.Updateable<TrainTimeLog>(train).ExecuteCommandAsync();
    }

    /// <summary>
    /// 解密计时分钟数据文件
    /// </summary>
    [HttpGet("/jiShiMinute/decrypt")]
    public async Task<AddJiShiMinuteInput> DecryptJiShiMinute(string url = null, long id = 0, DateTime? createTime = null)
    {
        if (url.IsNullOrEmpty())
        {
            if (id < 1 || createTime == null)
            {
                return null;
            }

            url = $"JiShiMinute{createTime.Value.Year}/{id}.txt";
        }
        else
        {
            url = url.Replace(CommonConst.ApiHost, string.Empty).TrimStart('/');
        }

        var bytes = File.ReadAllBytes(Path.Combine(App.WebHostEnvironment.WebRootPath, url));
        var str = new Aes256GcmGzipEncryptionService(CommonConst.JiShiAesKey).DecryptAndUncompress(bytes);
        return JSON.Deserialize<AddJiShiMinuteInput>(str);
    }

    /// <summary>
    /// 添加计时分钟数据（上传）
    /// </summary>
    [HttpPost("/jiShiMinute/add")]
    public async Task<string> AddJiShiMinute(AddJiShiMinuteInput input)
    {
        if (input.StartTicks == 0)
        {
            input.StartTicks = input.TrainDetail[0].gt;
        }

        var ml = input.TrainDetail[0].ml;

        for (int i = 1; i < input.TrainDetail.Count; i++) //由于模拟器里程错误的叠加了，还原数据
        {
            var detail = input.TrainDetail[i];
            var trueMl = detail.ml - ml;
            ml = detail.ml;
            detail.ml = Math.Abs(trueMl);
        }

        return await AddJiShiMinute2(input);
    }

    private async Task<string> AddJiShiMinute2(AddJiShiMinuteInput input)
    {
        // 1. 将输入转为JSON字符串
        var jsonString = JsonConvert.SerializeObject(input);

        // 2. 进行AES加密
        var encryptedString = new Aes256GcmGzipEncryptionService(CommonConst.JiShiAesKey).CompressAndEncrypt(jsonString);

        // 3. 每年一个文件夹存放分钟学时
        var dirName = "JiShiMinute" + DateTime.Now.Year;
        var savePath = Path.Combine(App.WebHostEnvironment.WebRootPath, dirName);

        if (!Directory.Exists(savePath))
        {
            Directory.CreateDirectory(savePath);
        }

        // 6. 生成文件名并保存
        var fileName = $"{YitIdHelper.NextId()}.txt";
        var filePath = Path.Combine(savePath, fileName);
        await File.WriteAllBytesAsync(filePath, encryptedString);
        return $"{CommonConst.ApiHost}/{dirName}/{fileName}";
    }
}