using FreeRedis;
using Furion.LinqBuilder;
using Magic.Application.Entity;
using Magic.Application.Plugins.Dxjd;
using Magic.Application.Plugins.Dxjd.Dto;
using Magic.Application.Service.Training.Dto;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using SqlSugar.Extensions;

namespace Magic.Application.Service.Training
{
    /// <summary>
    /// 计时日志管理
    /// </summary>
    [ApiDescriptionSettings("Application", Name = "JiShiLog")]
    public class JiShiLogService : IJiShiLogService, IDynamicApiController, ITransient
    {
        private readonly SqlSugarRepository<JiShiLog> _jiShiLogRep;
        private readonly SqlSugarRepository<SysFile> _sysFileRep;
        private readonly SqlSugarRepository<TrainTimeLog> _trainTimeLogRep;
        private readonly ISysFileService _sysFileService;
        private readonly SqlSugarRepository<Entity.Device.Device> _deviceRep;
        private readonly SqlSugarRepository<SysTenant> _sysTenantRep;
        private readonly SqlSugarRepository<Entity.Student.Student> _studentRep;
        private readonly ILogger<JiShiLogService> _logger;
        private readonly DxjdJiShiApi _dxjdJiShiApi;
        private readonly IHubContext<DeviceHub> _hubContext;
        private readonly IRedisClient _redisClient;

        public JiShiLogService(SqlSugarRepository<JiShiLog> jiShiLogRep,
            DxjdJiShiApi dxjdJiShiApi,
            SqlSugarRepository<SysFile> sysFileRep,
            ISysFileService sysFileService,
            SqlSugarRepository<TrainTimeLog> trainTimeLogRep,
            SqlSugarRepository<SysTenant> sysTenantRep,
            SqlSugarRepository<Entity.Device.Device> deviceRep,
            SqlSugarRepository<Entity.Student.Student> studentRep,
            IHubContext<DeviceHub> hubContext,
            IRedisClient redisClient,
            ILogger<JiShiLogService> logger)
        {
            _jiShiLogRep = jiShiLogRep;
            _logger = logger;
            _dxjdJiShiApi = dxjdJiShiApi;
            _sysFileRep = sysFileRep;
            _studentRep = studentRep;
            _hubContext = hubContext;
            _sysTenantRep = sysTenantRep;
            _deviceRep = deviceRep;
            _sysFileService = sysFileService;
            _trainTimeLogRep = trainTimeLogRep;
            _redisClient = redisClient;
        }

        /// <summary>
        /// 获取计时日志列表
        /// </summary>
        [HttpGet("/jiShiLog/get")]
        [StudentApi]
        public async Task<dynamic> GetJiShiLogAsync([FromQuery] GetJiShiLogInput input)
        {
            long studentId = 0;
            var loginUser = UserManager.GetLoginUser();

            if (loginUser.IsStudent)
            {
                studentId = loginUser.UserId;
            }
            else if (input.StudentName.IsNullOrEmpty() == false)
            {
                if (long.TryParse(input.StudentName, out studentId) == false)
                {
                    if (input.StudentName.IsPhone())
                    {
                        studentId = await _studentRep.Where(o => o.Phone == input.StudentName).Select(o => o.Id).FirstAsync();
                    }
                    else
                    {
                        studentId = await _studentRep.Where(o => o.Name == input.StudentName).Select(o => o.Id).FirstAsync();
                    }
                }
            }

            var logs = await _jiShiLogRep.Context.Queryable<JiShiLog>()
                .LeftJoin<Entity.Device.Device>((u, d) => u.DeviceId == d.Id)
                .WhereIF(studentId > 0, u => u.StudentId == studentId)
                .WhereIF(input.Subject.HasValue, u => u.Subject == input.Subject.Value)
                .WhereIF(input.Status.HasValue, u => u.Status == input.Status.Value)
                .WhereIF(!input.DateTime.IsNullOrZero(), u => u.CreatedTime.Value.Date == input.DateTime.Value.Date)
                .OrderByDescending(u => u.Id)
                .Select((u, d) => new JiShiLogOutput
                {
                    Id = u.Id,
                    DeviceId = u.DeviceId,
                    DetailId = u.DetailId,
                    CreatedTime = u.CreatedTime,
                    CreatedUserName = u.CreatedUserName,
                    SignList = u.SignList,
                    Status = u.Status,
                    StudentId = u.StudentId,
                    Subject = u.Subject,
                    TrainMileage = u.TrainMileage,
                    StartTicks = u.StartTicks,
                    EndTicks = u.EndTicks,
                    Iat = u.Iat,
                    DeviceName = d.DeviceName
                })
                .ToPagedListAsync(input.PageNo, input.PageSize);
            var result = logs.XnPagedResult();

            if (result.Rows.Count > 0)
            {
                List<long> sids = new List<long>();

                foreach (var item in result.Rows)
                {
                    if (item.StartTicks != null)
                    {
                        item.StartTime = item.StartTicks.Value.ToDateTime();
                        item.EndTime = item.EndTicks.Value.ToDateTime();
                    }

                    if (item.Status == 1 && sids.Contains(item.StudentId) == false)
                    {
                        sids.Add(item.StudentId);
                    }
                }

                if (sids.Count > 0)
                {
                    var students = await _studentRep.Where(o => sids.Contains(o.Id) && o.PlatSchoolId != null)
                        .Select(o => new
                        {
                            o.PlatSchoolId,
                            o.PlatId,
                            o.Id
                        })
                        .Distinct()
                        .ToListAsync();
                    var schoolIds = students.Select(o => o.PlatSchoolId).Distinct().ToList();

                    if (schoolIds.Count > 0)
                    {
                        if (schoolIds.Count > 1) //驾校数量大于1个时一个个去计时平台拉取数据，避免范围查找返回数量超过30个
                        {
                            foreach (var item in logs.Items)
                            {
                                if (item.Status == 1)
                                {
                                    var student = students.Find(o => o.Id == item.StudentId);

                                    if (student != null)
                                    {
                                        var jsInput = new TeachingLogQueryListInput
                                        {
                                            OwnSchoolIds = new List<string> { student.PlatSchoolId },
                                            StartTime = item.StartTicks,
                                            EndTime = item.StartTicks,
                                            Subject = input.Subject ?? 0,
                                            StudentId = student.PlatId
                                        };

                                        var jsResult = await _dxjdJiShiApi.TeachingLogQueryList(jsInput);

                                        if (jsResult.Success)
                                        {
                                            item.JsLog = jsResult.Data.list.Find(o => o.StartTime == item.StartTicks && o.EndTime == item.EndTicks && o.StudentName == item.CreatedUserName);
                                        }
                                        else
                                        {
                                            _logger.LogError("获取教学日志失败 {0} {1} {2}", jsResult.Message, JSON.Serialize(input), loginUser.TenantName);
                                        }
                                    }
                                }

                                if (item.JsLog == null)
                                {
                                    var signList = await _sysFileService.GetUrls(item.SignList);
                                    item.SignList = string.Join(",", signList);
                                }
                            }
                        }
                        else
                        {
                            var beginTime = result.Rows.Where(o => o.StartTicks != null).Min(o => o.StartTicks);
                            var endTime = result.Rows.Where(o => o.StartTicks != null).Max(o => o.StartTicks);

                            // 计时平台限制：StartTime 与 EndTime 的间隔不能超过3个月，否则返回 code:6「无效的查询条件」
                            // 本地数据跨度超过3个月时，按3个月一个窗口分段查询，最多4个窗口（约1年）
                            const long jsWindowMs = 90L * 24 * 60 * 60 * 1000;
                            var jsList = new List<TeachingLogItem>();
                            var jsSuccess = false;
                            var jsRows = 0;
                            string jsError = null;

                            if (beginTime == null || endTime == null)
                            {
                                jsSuccess = true;
                            }
                            else
                            {
                                var windowEnd = endTime.Value;
                                var windowCount = 0;

                                while (windowEnd >= beginTime.Value && windowCount < 4)
                                {
                                    var windowStart = Math.Max(beginTime.Value, windowEnd - jsWindowMs);

                                    var jsInput = new TeachingLogQueryListInput
                                    {
                                        OwnSchoolIds = students.Select(o => o.PlatSchoolId).Distinct().ToList(),
                                        StartTime = windowStart,
                                        EndTime = windowEnd,
                                        Subject = input.Subject ?? 0
                                    };

                                    if (studentId > 0)
                                    {
                                        jsInput.StudentId = students.Where(o => o.Id == studentId)
                                            .Select(o => o.PlatId).FirstOrDefault();
                                    }

                                    var jsResult = await _dxjdJiShiApi.TeachingLogQueryList(jsInput);

                                    if (jsResult.Success)
                                    {
                                        jsSuccess = true;
                                        jsRows += jsResult.Data?.rows ?? 0;

                                        if (jsResult.Data?.list != null)
                                        {
                                            jsList.AddRange(jsResult.Data.list);
                                        }
                                    }
                                    else
                                    {
                                        jsError = jsResult.Message?.ToString();
                                        _logger.LogError("获取教学日志失败(窗口{0}-{1}) {2} {3} {4}", windowStart, windowEnd, jsResult.Message, JSON.Serialize(input), loginUser.TenantName);
                                    }

                                    if (windowStart <= beginTime.Value)
                                    {
                                        break;
                                    }

                                    windowEnd = windowStart - 1;
                                    windowCount++;
                                }
                            }

                            foreach (var item in logs.Items)
                            {
                                if (item.Status == 1 && jsList.Count > 0)
                                {
                                    item.JsLog = jsList.Find(o => o.StartTime == item.StartTicks && o.EndTime == item.EndTicks && o.StudentName == item.CreatedUserName);
                                }

                                if (item.JsLog == null)
                                {
                                    var signList = await _sysFileService.GetUrls(item.SignList);
                                    item.SignList = string.Join(",", signList);
                                }
                            }

                            if (jsSuccess)
                            {
                                var noJsCount = logs.Items.Count(o => o.Status == 1 && o.JsLog == null);

                                if (noJsCount > 3)
                                {
                                    _logger.LogWarning("获取教学日志缺失{0}个获得{1}个 {2}", noJsCount, jsRows, JSON.Serialize(input));
                                }
                            }
                            else if (jsError != null)
                            {
                                _logger.LogError("获取教学日志失败 {0} {1} {2}", jsError, JSON.Serialize(input), loginUser.TenantName);
                            }
                        }
                    }
                }
            }

            return logs.XnPagedResult();
        }

        /// <summary>
        /// 学员开始训练
        /// </summary>
        [HttpPost("/student/beginTrain")]
        [StudentApi]
        public async Task<string> BeginTrain(BeginTrainInput input)
        {
            var loginUser = UserManager.GetLoginUser();

            if (loginUser.DeviceId == 0)
            {
                throw Oops.Bah("非学员登录");
            }

            var log = await _trainTimeLogRep
                    .Where(o => o.DeviceId == loginUser.DeviceId && o.StartTime != null)
                    .OrderByDescending(o => o.Id)
                    .Select(o => new TrainTimeLog
                    {
                        StartTime = o.StartTime,
                        EndTime = o.EndTime,
                        CreatedUserName = o.CreatedUserName,
                        TrainTime = o.TrainTime
                    }).FirstAsync();

            if (log != null && log.TrainTime == null && log.CreatedUserName != loginUser.Name)
            {
                var time = log.EndTime == null ? log.StartTime.Value : log.EndTime.Value;

                if (DateTime.Now.Subtract(time).TotalMinutes < 3)
                {
                    _logger.LogWarning("模拟器在线学员:{0} 尝试登录学员:{1}", log.CreatedUserName, JSON.Serialize(loginUser));
                    throw Oops.Bah("当前模拟器有学员【{0}】在线", log.CreatedUserName);
                }
            }

            log = await _trainTimeLogRep
                    .Where(o => o.CreatedUserName == loginUser.Name && o.StartTime != null && o.TrainTime == null)
                    .OrderByDescending(o => o.Id).FirstAsync();

            if (log != null && log.DeviceId != loginUser.DeviceId) //允许同一个人在同一个设备多次开始培训
            {
                var lastTime = log.EndTime == null ? log.StartTime.Value : log.EndTime.Value;

                if (DateTime.Now.Subtract(lastTime).TotalMinutes < 2)
                {
                    _logger.LogWarning("学员多登:{0} {1}", JSON.Serialize(loginUser), JSON.Serialize(log));
                    throw Oops.Bah("请勿登录多台模拟器");
                }
            }

            var student = await _studentRep.SingleAsync(o => o.Id == loginUser.UserId);
            if (student == null || student.State != StudentState.在训) throw Oops.Bah("不存在此学员或非在训");
            var trainTempFree = await _sysTenantRep.Where(x => x.Id == student.TenantId).Select(o => o.TrainTempFree).FirstAsync();

            if (trainTempFree > DateTime.Now)
            {
                student.TrainLeftMinute = -1;
            }
            else if (student.TrainLeftMinute == 0)
            {
                throw Oops.Bah("无训练时长，请购买时长或联系驾校开通库存");
            }

            var back = string.Empty;
            Dictionary<string, RuleData> ruleData = null;

            if (input.JiShi)
            {
                if (student.PlatId.IsNullOrEmpty())
                {
                    input.JiShi = false;
                    back = "可训练但无计时权限";
                }
                else
                {
                    var canJiShi = await _deviceRep.Where(o => o.Id == loginUser.DeviceId).Select(o => o.CanJiShi).FirstAsync();

                    if (canJiShi)
                    {
                        var result = await _dxjdJiShiApi.CheckService(new CheckServiceInput
                        {
                            Id = student.PlatId
                        });

                        if (!result.Success)
                        {
                            _logger.LogError("校验计时权限失败 {0} {1}", result.Message, JSON.Serialize(input));
                            back = "可训练但无计时权限";
                        }
                        else if (result.Data.Result == 1)
                        {
                            var ruleResult = await _dxjdJiShiApi.QueryRuleData(new QueryRuleDataInput
                            {
                                Id = student.PlatSchoolId
                            });

                            if (!ruleResult.Success)
                            {
                                back = "可训练但无计时权限";
                                _logger.LogError("获取计时规则失败 {0} {1}", ruleResult.Message, JSON.Serialize(input));
                            }
                            else
                            {
                                ruleData = ruleResult.Data;

                                var jishi = new UploadTrainRecordBuChuanInput
                                {
                                    CoachId = student.PlatSchoolId,
                                    Category = 1,
                                    SignList = new List<SignListPhoto>(),
                                    StartTicks = DateTime.Now.ToTimestamp(),
                                    StudentId = student.PlatId,
                                    Subject = input.Type,
                                    DeviceId = loginUser.DeviceId,
                                    OrgId = loginUser.OrgId,
                                    TenantId = loginUser.TenantId,
                                    UserId = loginUser.UserId,
                                    Iat = loginUser.iat
                                };

                                var key = CommonConst.CacheJishiKey(loginUser);
                                await _redisClient.SetAsync(key, jishi, CommonConst.CacheDay7);
                            }
                        }
                        else
                        {
                            back = "可训练但无计时权限";
                        }
                    }
                    else
                    {
                        back = "可训练但无计时权限";
                    }
                }
            }

            _logger.LogDebug("BeginTrain {0} {1} 是否计时 原{2} 新{3} type {4}", JSON.Serialize(student), JSON.Serialize(loginUser), input.JiShi, ruleData != null, input.Type);
            await _hubContext.Clients.Group(loginUser.DeviceId.ToString()).SendAsync("BeginTrain", student.TrainLeftMinute, ruleData, input.Type, student.Phone);
            return back;
        }

        /// <summary>
        /// [StudentApi] 计时数据上传
        /// </summary>
        [HttpPost("/jishi/upload")]
        [StudentApi]
        public async Task Upload(UploadTrainRecordInput input)
        {
            var loginUser = UserManager.GetLoginUser();

            if (loginUser.DeviceId < 1)
            {
                throw Oops.Bah("非模拟器登录");
            }

            if (await _jiShiLogRep.AnyAsync(o => o.Iat == loginUser.iat && o.StudentId == loginUser.UserId))
            {
                _logger.LogWarning("已自动补传 {0} {1}", JSON.Serialize(input), JSON.Serialize(loginUser));
                return; //若后台自动补传了，就忽略模拟器的自动补传
            }

            //if (input.EndTicks - input.StartTicks <= 540000) //9分钟内的计时忽略
            //{
            //    _logger.LogWarning("计时少于9分钟 {0} {1}", JSON.Serialize(loginUser), JSON.Serialize(input));
            //    return;
            //}

            if (input.SignList.Count > 0 && input.SignList[0].Ticks < input.StartTicks)
            {
                input.SignList[0].Ticks = input.StartTicks;
            }

            var result = await _dxjdJiShiApi.UploadTrainRecord(input);

            if (!result.Success)
            {
                _logger.LogError("上传计时培训数据失败 {0} {1} {2}", result.Message, JSON.Serialize(input), JSON.Serialize(loginUser));
                //throw Oops.Bah("上传计时培训数据失败 {0}", result.Message);
            }
            
            var log = new JiShiLog
            {
                DeviceId = loginUser.DeviceId,
                //StartTime = input.StartTicks.ToDateTime(),
                //EndTime = input.EndTicks.ToDateTime(),
                StartTicks = input.StartTicks,
                EndTicks = input.EndTicks,
                Latitude = input.Latitude,
                Longitude = input.Longitude,
                Status = result.Success ? 1 : 2,
                Subject = input.Subject,
                StudentId = loginUser.UserId,
                TrainMileage = input.TrainMileage,
                Iat = loginUser.iat
            };

            if (!input.TrainDetailUrl.IsNullOrEmpty())
            {
                var start = input.TrainDetailUrl.LastIndexOf('/') + 1;
                var id = input.TrainDetailUrl.Substring(start).Replace(".txt", "");
                log.DetailId = long.Parse(id);
            }

            var signList = input.SignList.Select(o => o.PhotoUrl.Substring(o.PhotoUrl.LastIndexOf('/') + 1));
            var ids = await _sysFileRep.Where(o => signList.Contains(o.FileObjectName)).Select(o => o.Id).ToListAsync();
            log.SignList = string.Join(',', ids);
            await _jiShiLogRep.InsertAsync(log);

            await _deviceRep.AsUpdateable().Where(o => o.Id == loginUser.DeviceId).SetColumns(o => new Entity.Device.Device
            {
                //Online = false,
                LoginStudent = null,
                EndTime = DateTime.Now
            }).ExecuteCommandAsync();
        }

        ///// <summary>
        ///// 添加计时分钟数据（上传）
        ///// </summary>
        //[HttpPost("/jiShiMinute/add")]
        //[StudentApi]
        //public async Task<string> AddJiShiMinute(AddJiShiMinuteInput input)
        //{
        //    if (input.StartTicks == 0)
        //    {
        //        input.StartTicks = input.TrainDetail[0].gt;
        //    }

        //    // 1. 将输入转为JSON字符串
        //    var jsonString = JsonConvert.SerializeObject(input);

        //    // 2. 进行AES加密
        //    var encryptedString = new Aes256GcmGzipEncryptionService(CommonConst.JiShiAesKey).CompressAndEncrypt(jsonString);

        //    // 3. 每年一个文件夹存放分钟学时
        //    var dirName = "JiShiMinute" + DateTime.Now.Year;
        //    var savePath = Path.Combine(App.WebHostEnvironment.WebRootPath, dirName);

        //    if (!Directory.Exists(savePath))
        //    {
        //        Directory.CreateDirectory(savePath);
        //    }

        //    // 6. 生成文件名并保存
        //    var fileName = $"{YitIdHelper.NextId()}.txt";
        //    var filePath = Path.Combine(savePath, fileName);
        //    await File.WriteAllBytesAsync(filePath, encryptedString);
        //    return $"{CommonConst.ApiHost}/{dirName}/{fileName}";
        //}

        /// <summary>
        /// 删除计时日志
        /// </summary>
        [HttpPost("/jiShiLog/delete")]
        public async Task DeleteJiShiLogAsync(DeleteJiShiLogInput input)
        {
            await _jiShiLogRep.DeleteAsync(o => o.Id == input.Id);
        }

        ///// <summary>
        ///// 根据id查询计时日志详情
        ///// </summary>
        //[HttpGet("/jiShiLog/detail/{id}")]
        //public async Task<JiShiLog> JiShiLogDetailAsync(long id)
        //{
        //    var log = await _jiShiLogRep.Queryable
        //        .Where(u => u.Id == id)
        //        .FirstAsync();

        //    var signList = await _sysFileService.GetUrls(log.SignList);
        //    log.SignList = string.Join(",", signList);
        //    return log;
        //}

        /// <summary>
        /// 导出计时日志数据
        /// </summary>
        [HttpPost("/jiShiLog/export")]
        public async Task<IActionResult> ExportJiShiLogAsync(ExportJiShiLogInput input)
        {
            long studentId = 0;

            //if (UserManager.IsStudent)
            //{
            //    studentId = UserManager.UserId;
            //}
            //else if (input.StudentName.IsNullOrEmpty() == false)
            if (input.StudentName.IsNullOrEmpty() == false)
            {
                if (long.TryParse(input.StudentName, out studentId) == false)
                {
                    if (input.StudentName.IsPhone())
                    {
                        studentId = await _studentRep.Where(o => o.Phone == input.StudentName).Select(o => o.Id).FirstAsync();
                    }
                    else
                    {
                        studentId = await _studentRep.Where(o => o.Name == input.StudentName).Select(o => o.Id).FirstAsync();
                    }
                }
            }

            var logs = await _jiShiLogRep.Context.Queryable<JiShiLog>()
                .WhereIF(studentId > 0, u => u.StudentId == studentId)
                .WhereIF(input.Subject.HasValue, u => u.Subject == input.Subject.Value)
                .WhereIF(input.Status.HasValue, u => u.Status == input.Status.Value)
                .WhereIF(!input.DateTime.IsNullOrZero(), u => u.CreatedTime.Value.Date == input.DateTime.Value.Date)
                .WhereIF(input.Ids != null && input.Ids.Count != 0, u => input.Ids.Contains(u.Id))
                //.Select(u => new
                //{
                //    u.Id,
                //    u.StudentId,
                //    Subject = u.Subject == 2 ? "科二" : u.Subject == 3 ? "科三" : "未知",
                //    StartTime = new DateTime(1970, 1, 1).AddMilliseconds(u.StartTicks).ToString(CommonConst.DateTimeFormat),
                //    EndTime = new DateTime(1970, 1, 1).AddMilliseconds(u.EndTicks).ToString(CommonConst.DateTimeFormat),
                //    Duration = (int)((u.EndTicks - u.StartTicks) / 60000),
                //    u.Imei,
                //    u.Longitude,
                //    u.Latitude,
                //    TrainMileage = u.TrainMileage + "m",
                //    u.CreatedTime,
                //    u.UpdatedTime
                //})
                .ToListAsync();

            if (!logs.Any())
                throw Oops.Bah("没有数据");

            var memoryStream = new MemoryStream();
            memoryStream.SaveAs(logs);
            memoryStream.Seek(0, SeekOrigin.Begin);

            return await Task.FromResult(new FileStreamResult(memoryStream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
            {
                FileDownloadName = "计时日志数据.xlsx"
            });
        }
    }
}