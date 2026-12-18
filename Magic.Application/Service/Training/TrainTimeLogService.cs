using FreeRedis;
using Furion.LinqBuilder;
using Hangfire;
using Magic.Application.Entity;
using Magic.Application.Entity.Device;
using Magic.Application.Service.Order.Dto;
using Magic.Application.Service.Training;
using Magic.Application.Service.Training.Dto;
using Magic.Core.SqlSugar;
using Microsoft.Extensions.Logging;
using Serilog;

/// <summary>
/// 训练时长增减记录管理
/// </summary>
[ApiDescriptionSettings("Application", Name = "TrainTimeLog")]
public class TrainTimeLogService : ITrainTimeLogService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<TrainTimeLog> _trainTimeLogRep;
    private readonly SqlSugarRepository<Student> _studentRep;
    private readonly SqlSugarRepository<SysTenant> _tenantRep;
    private readonly SqlSugarRepository<TrainInventoryLog> _trainInventoryLogRep;
    private readonly SqlSugarRepository<Device> _deviceRep;
    private readonly ILogger<TrainTimeLogService> _logger;
    private readonly IRedisClient _redisClient;

    public TrainTimeLogService(SqlSugarRepository<TrainTimeLog> trainTimeLogRep,
            SqlSugarRepository<Student> studentRep,
            SqlSugarRepository<Device> deviceRep,
            SqlSugarRepository<SysTenant> tenantRep,
            SqlSugarRepository<TrainInventoryLog> trainInventoryLogRep,
            IRedisClient redisClient,
            ILogger<TrainTimeLogService> logger)
    {
        _trainTimeLogRep = trainTimeLogRep;
        _logger = logger;
        _studentRep = studentRep;
        _deviceRep = deviceRep;
        _tenantRep = tenantRep;
        _trainInventoryLogRep = trainInventoryLogRep;
        _redisClient = redisClient;
    }

    /// <summary>
    /// 获取训练时长记录列表
    /// </summary>
    [HttpGet("/traintimelog/get")]
    [StudentApi]
    public async Task<dynamic> GetTrainTimeLog([FromQuery] GetTrainTimeLogInput input)
    {
        var loginUser = UserManager.GetLoginUser();
        long studentId = 0;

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

        var logs = await _trainTimeLogRep.Queryable
            .LeftJoin<Device>((u, d) => u.DeviceId == d.Id)
            .WhereIF(studentId > 0, u => u.StudentId == studentId)
            .WhereIF(input.StartTime != null, u => u.CreatedTime >= input.StartTime.Value.Date)
            .WhereIF(input.EndTime != null, u => u.CreatedTime < input.EndTime.Value.Date.AddDays(1))
            .WhereIF(input.Remark != null, u => u.Remark == input.Remark)
            .OrderByDescending(u => u.Id)
            .Select((u, d) => new GetTrainTimeLogOutput
            {
                Id = u.Id,
                CreatedTime = u.CreatedTime,
                CreatedUserName = u.CreatedUserName,
                DeviceId = u.DeviceId,
                AddMinute = u.AddMinute,
                EndTime = u.EndTime,
                Iat = u.Iat,
                Remark = u.Remark,
                StartTime = u.StartTime,
                StudentId = u.StudentId,
                TrainLeftMinute = u.TrainLeftMinute,
                TrainTime = u.TrainTime,
                DeviceName = d.DeviceName
            })
            .ToPagedListAsync(input.PageNo, input.PageSize);
        return logs.XnPagedResult();
    }

    [HttpPost("/traintimelog/getStats")]
    public async Task<dynamic> GetTrainTimeLogStats(GetTrainTimeLogStatsInput input)
    {
        var query = _trainTimeLogRep.Queryable;
        var baseDate = new DateTime(2026, 1, 1);
        var list = new List<GetTrainTimeLogStatsOutput>();

        foreach (var tenantId in input.TenantIds)
        {
            var scope = SqlSugarFactory.GetClient(nameof(TrainTimeLog), tenantId);
            var lst = await scope.Queryable<TrainTimeLog>()
            //.WhereIF(!string.IsNullOrEmpty(input.GoodsName), u => u.GoodsName.Contains(input.GoodsName))
            //.WhereIF(!string.IsNullOrEmpty(input.BaseGoodsId), u => u.BaseGoodsId == input.BaseGoodsId)
            //.WhereIF(!string.IsNullOrEmpty(input.UserName), u => u.UserName.Contains(input.UserName))
            //.WhereIF(!string.IsNullOrEmpty(input.UserPhone), u => u.UserPhone == input.UserPhone)
            .Where(u => u.Remark == input.Remark)
            .Where(u => input.TenantIds.Contains(u.TenantId.Value))
            .WhereIF(!input.BeginDate.IsNullOrZero(), u => u.CreatedTime >= input.BeginDate.Value.Date)
            .WhereIF(!input.EndDate.IsNullOrZero(), u => u.CreatedTime < input.EndDate.Value.Date.AddDays(1))
            //    UserName = u.UserName,
            .GroupBy(u => new
            {
                Days = SqlFunc.DateDiff(DateType.Day, baseDate, u.CreatedTime.Value)
            })
            .Select(u => new
            {
                Days = SqlFunc.DateDiff(DateType.Day, baseDate, u.CreatedTime.Value),
                Count = SqlFunc.AggregateCount(u.Id)
            })
            .ToListAsync();
            list.AddRange(lst.Select(o => new GetTrainTimeLogStatsOutput
            {
                Count = o.Count,
                TenantId = tenantId,
                Date = baseDate.AddDays(o.Days).ToString(CommonConst.DateFormat)
            }));
        }
        
        return list.OrderByDescending(o => o.Date).ToList();
    }

    /// <summary>
    /// 删除训练时长记录
    /// </summary>
    [HttpPost("/traintimelog/delete")]
    public async Task DeleteTrainTimeLog(DeleteTrainTimeLogInput input)
    {
        var log = await _trainTimeLogRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        if (log == null) throw Oops.Bah("训练时长记录不存在");
        await _trainTimeLogRep.DeleteAsync(log);
    }

    /// <summary>
    /// 根据id查询训练时长记录详情
    /// </summary>
    [HttpPost("/traintimelog/detail")]
    public async Task<object> TrainTimeLogDetail(TrainTimeLogDetailInput input)
    {
        var log = await _trainTimeLogRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        if (log == null) throw Oops.Bah("训练时长记录不存在");
        return log;
    }

    /// <summary>
    /// 学员开始训练
    /// </summary>
    [HttpPost("/train/begin")]
    [StudentApi]
    public async Task TrainBegin()
    {
        var loginUser = UserManager.GetLoginUser();
        
        if (loginUser.DeviceId == 0)
        {
            throw Oops.Bah("非学员登录");
        }

        if (await _redisClient.SetNxAsync($"TrainBegin:{loginUser.UserId}{loginUser.iat}", 1, CommonConst.CacheDay1) == false)
        {
            _logger.LogWarning("串号TrainBegin ip{0} {1}", App.HttpContext.GetRemoteIpAddressToIPv4(), JSON.Serialize(loginUser));
            return;//1天内同一个登录不允许重复点击开始训练
        }

        _logger.LogDebug("ip{0}TrainBegin {1}", App.HttpContext.GetRemoteIpAddressToIPv4(), JSON.Serialize(loginUser));

        var train = new TrainTimeLog
        {
            StartTime = DateTime.Now,
            StudentId = loginUser.UserId,
            Iat = loginUser.iat,
            DeviceId = loginUser.DeviceId
        };

        var student = await _studentRep.FirstOrDefaultAsync(o => o.Id == loginUser.UserId);
        if (student == null) throw Oops.Bah("不存在此学员");
        await _deviceRep.AsUpdateable().Where(o => o.Id == loginUser.DeviceId).SetColumns(o => new Device
        {
            //Online = true,
            LoginStudent = loginUser.Name,
            EndTime = DateTime.Now
        }).ExecuteCommandAsync();
        var trainTempFree = await _tenantRep.Where(o => o.Id == loginUser.TenantId).Select(o => o.TrainTempFree).FirstAsync();

        if (trainTempFree > train.StartTime)
        {
            train.Remark = "限时免费训练";
        }
        else if (student.TrainLeftMinute == 0)
        {
            throw Oops.Bah("无训练时长");
        }
        else
        {
            train.Remark = "模拟机训练";
        }

        var notEndTrains = await _trainTimeLogRep
            .Where(o => (o.DeviceId == loginUser.DeviceId || o.CreatedUserName == loginUser.Name) && o.EndTime != null && o.TrainTime == null)
            .ToListAsync();
        await _trainTimeLogRep.InsertAsync(train);

        if (notEndTrains.Count > 0)
        {
            _logger.LogWarning("未登出{0} {1}", JSON.Serialize(notEndTrains), JSON.Serialize(loginUser));

            foreach (var item in notEndTrains)
            {
                await TrainEnd(item); //模拟器开始训练时，自动把之前未结束的训练结束了
                BackgroundJob.Enqueue<StudentLoginService>(x => x.BuChuan(item.TenantId.Value, item.StudentId, item.Iat));
            }
        }
    }

    /// <summary>
    /// 学员训练期间每分钟调用
    /// </summary>
    [HttpPost("/train/process")]
    [StudentApi]
    public async Task TrainProcess()
    {
        var loginUser = UserManager.GetLoginUser();
        var num = await _trainTimeLogRep.AsUpdateable()
            .Where(o => o.StudentId == loginUser.UserId && o.Iat == loginUser.iat && o.StartTime != null && o.TrainTime == null)
            .SetColumns(o => new TrainTimeLog
            {
                EndTime = DateTime.Now
            }).ExecuteCommandAsync();
    }

    /// <summary>
    /// 学员训练结束
    /// </summary>
    [HttpPost("/train/end")]
    [StudentApi]
    public async Task TrainEnd()
    {
        var loginUser = UserManager.GetLoginUser();

        if (await _redisClient.SetNxAsync($"TrainEnd:{loginUser.UserId}{loginUser.iat}", 1, CommonConst.CacheDay1) == false)
        {
            _logger.LogWarning("串号TrainEnd ip{0} {1}", App.HttpContext.GetRemoteIpAddressToIPv4(), JSON.Serialize(loginUser));
            return;//1天内同一个登录不允许重复结束训练
        }

        _logger.LogDebug("ip{0}TrainEnd {1}", App.HttpContext.GetRemoteIpAddressToIPv4(), JSON.Serialize(loginUser));
        var train = await _trainTimeLogRep.FirstOrDefaultAsync(o => o.StudentId == loginUser.UserId && o.Iat == loginUser.iat && o.StartTime != null);

        if (train == null)
        {
            throw Oops.Bah("不存在此训练记录");
        }

        await _deviceRep.AsUpdateable().Where(o => o.Id == train.DeviceId).SetColumns(o => new Device
        {
            LoginStudent = null,
            EndTime = DateTime.Now
        }).ExecuteCommandAsync();

        train.EndTime = DateTime.Now;
        await TrainEnd(train);
    }

    private async Task TrainEnd(TrainTimeLog train)
    {
        var student = await _studentRep.FirstOrDefaultAsync(o => o.Id == train.StudentId);
        if (student == null) throw Oops.Bah("不存在此学员");
        train.TrainTime = train.EndTime.Value.Subtract(train.StartTime.Value);
        var trainTempFree = await _tenantRep.Where(o => o.Id == train.TenantId).Select(o => o.TrainTempFree).FirstAsync();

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
                await _studentRep.AsUpdateable(student)
                .UpdateColumns(nameof(Student.TrainLeftMinute))
                .ExecuteCommandAsync();
            }
            else
            {
                train.AddMinute = 0;
                train.TrainLeftMinute = -1;
            }
        }

        await _trainTimeLogRep.UpdateAsync(train);
    }

    /// <summary>
    /// 修改训练时长记录
    /// </summary>
    [HttpPost("/traintimelog/update")]
    public async Task UpdateTrainTimeLog(UpdateTrainTimeLogInput input)
    {
        var log = await _trainTimeLogRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        if (log == null) throw Oops.Bah("训练时长记录不存在");

        log.StudentId = input.StudentId;
        log.StartTime = input.StartTime;
        log.EndTime = input.EndTime;
        log.TrainTime = input.TrainTime;
        log.AddMinute = input.AddMinute;
        log.TrainLeftMinute = input.TrainLeftMinute;
        log.Remark = input.Remark;

        await _trainTimeLogRep.UpdateAsync(log);
    }

    ///// <summary>
    ///// 导出训练时长记录数据
    ///// </summary>
    //[HttpPost("/traintimelog/export")]
    //public async Task<IActionResult> ExportTrainTimeLog(GetTrainTimeLogInput input)
    //{
    //    long studentId = 0;
    //    var loginUser = UserManager.GetLoginUser();

    //    if (loginUser.IsStudent)
    //    {
    //        studentId = loginUser.UserId;
    //    }
    //    else if (input.StudentName.IsNullOrEmpty() == false)
    //    {
    //        if (long.TryParse(input.StudentName, out studentId) == false)
    //        {
    //            if (input.StudentName.IsPhone())
    //            {
    //                studentId = await _studentRep.Where(o => o.Phone == input.StudentName).Select(o => o.Id).FirstAsync();
    //            }
    //            else
    //            {
    //                studentId = await _studentRep.Where(o => o.Name == input.StudentName).Select(o => o.Id).FirstAsync();
    //            }
    //        }
    //    }

    //    var logs = await _trainTimeLogRep.Queryable
    //        .WhereIF(studentId > 0, u => u.StudentId == studentId)
    //        .WhereIF(input.StartTime != null, u => u.CreatedTime >= input.StartTime.Value.Date)
    //        .WhereIF(input.EndTime != null, u => u.CreatedTime < input.EndTime.Value.Date.AddDays(1))
    //        .WhereIF(input.Remark != null, u => u.Remark == input.Remark)
    //        .OrderByDescending(u => u.Id)
    //        .ToListAsync();
    //    if (!logs.Any())
    //        throw Oops.Bah("没有数据");
    //    var memoryStream = new MemoryStream();
    //    memoryStream.SaveAs(logs);
    //    memoryStream.Seek(0, SeekOrigin.Begin);
    //    return await Task.FromResult(new FileStreamResult(memoryStream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
    //    {
    //        FileDownloadName = "训练时长记录数据.xlsx"
    //    });
    //}

    /// <summary>
    /// 增加租户的模拟库存
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/sysTenant/addTrainInventory")]
    public async Task AddTrainInventory(AddTrainInventoryInput input)
    {
        if (input.TrainMinute == 0)
        {
            throw Oops.Bah("必须设置培训时长");
        }

        var loginUser = UserManager.GetLoginUser();
        var tenant = await _tenantRep.SingleAsync(o => o.Id == input.TenantId);

        if (tenant == null)
        {
            throw Oops.Bah("不存在此租户");
        }

        try
        {
            await _tenantRep.Ado.BeginTranAsync();

            switch (loginUser.AdminType)
            {
                case AdminType.XwjxUser:
                    break;
                case AdminType.Agent:

                    if (input.TenantId == loginUser.TenantId)
                    {
                        throw Oops.Bah("代理不能给自己发放库存");
                    }

                    var logs = await _trainInventoryLogRep.Where(o => o.TenantId == loginUser.TenantId && o.LeftInventory > 0 && o.TrainMinute == input.TrainMinute).ToListAsync();

                    if (logs.Sum(o => o.LeftInventory) < input.TrainInventory)
                    {
                        throw Oops.Bah("同培训时长的库存不足，无法给其他驾校增加库存");
                    }

                    logs = logs.OrderBy(o => o.Id).ToList();
                    var leftInventory = input.TrainInventory;

                    foreach (var item in logs)
                    {
                        if (item.LeftInventory >= leftInventory)
                        {
                            await _trainInventoryLogRep.AsUpdateable()
                        .Where(o => o.Id == item.Id)
                        .SetColumns(o => new TrainInventoryLog
                        {
                            LeftInventory = o.LeftInventory - input.TrainInventory
                        }).ExecuteCommandAsync();
                            break;
                        }

                        await _trainInventoryLogRep.AsUpdateable()
                        .Where(o => o.Id == item.Id)
                        .SetColumns(o => new TrainInventoryLog
                        {
                            LeftInventory = 0
                        }).ExecuteCommandAsync();
                        leftInventory -= item.LeftInventory;
                    }

                    var mnum = await _tenantRep.AsUpdateable()
                        .Where(o => o.Id == loginUser.TenantId && o.TrainInventory >= input.TrainInventory)
                        .SetColumns(o => new SysTenant
                        {
                            TrainInventory = o.TrainInventory - input.TrainInventory
                        }).ExecuteCommandAsync();

                    if (mnum < 1)
                    {
                        throw Oops.Bah("剩余库存不足，无法给其他驾校增加库存");
                    }

                    await _trainInventoryLogRep.InsertAsync(new TrainInventoryLog
                    {
                        TrainInventory = -input.TrainInventory,
                        Remark = "代理发放库存：" + input.TenantName,
                        TenantId = loginUser.TenantId,
                        TrainMinute = input.TrainMinute,
                    });

                    break;
                default:
                    throw Oops.Bah("你无此操作权限");
            }

            var num = await _tenantRep.AsUpdateable()
                .Where(o => o.Id == input.TenantId)
                .SetColumns(o => new SysTenant
                {
                    TrainInventory = o.TrainInventory + input.TrainInventory
                })
                .ExecuteCommandAsync();

            if (num < 1)
            {
                throw Oops.Bah("修改模拟库存失败");
            }

            await _trainInventoryLogRep.InsertAsync(new TrainInventoryLog
            {
                TrainInventory = input.TrainInventory,
                Remark = input.Remark,
                TenantId = input.TenantId,
                TrainMinute = input.TrainMinute,
                LeftInventory = input.TrainInventory
            });

            _logger.LogInformation("租户{0}增加模拟库存{1} {2}", tenant.Name, input.TrainInventory, JSON.Serialize(loginUser));
            await _tenantRep.Ado.CommitTranAsync();
        }
        catch (AppFriendlyException)
        {
            await _tenantRep.Ado.RollbackTranAsync();
            throw;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "发放库存失败 {0}", JSON.Serialize(input));
            await _tenantRep.Ado.RollbackTranAsync();
            throw Oops.Bah("发放库存失败！");
        }
    }

    ///// <summary>
    ///// 批量增加租户的模拟库存
    ///// </summary>
    ///// <param name="input"></param>
    ///// <returns></returns>
    //[HttpPost("/sysTenant/addTrainInventorys")]
    //public async Task AddTrainInventorys(AddTrainInventorysInput input)
    //{
    //    var loginUser = UserManager.GetLoginUser();
    //    var tenants = await _tenantRep.Where(o => input.TenantIds.Contains(o.Id)).ToListAsync();

    //    switch (loginUser.AdminType)
    //    {
    //        case AdminType.SuperAdmin:
    //            break;
    //        case AdminType.Agent:

    //            if (tenants.Any(o => o.Id == loginUser.TenantId))
    //            {
    //                throw Oops.Bah("代理不能给自己发放库存");
    //            }

    //            var mnum = await _tenantRep.AsUpdateable()
    //                .Where(o => o.Id == loginUser.TenantId && o.TrainInventory >= input.TrainInventory)
    //                .SetColumns(o => new SysTenant { TrainInventory = o.TrainInventory - input.TrainInventory }).ExecuteCommandAsync();

    //            if (mnum < 1)
    //            {
    //                throw Oops.Bah("剩余库存不足，无法给其他驾校增加库存");
    //            }

    //            await _trainInventoryLogRep.InsertAsync(new TrainInventoryLog
    //            {
    //                TrainInventory = -input.TrainInventory,
    //                Remark = "代理扣除发放的库存",
    //                TenantId = loginUser.TenantId
    //            });

    //            break;
    //        default:
    //            throw Oops.Bah("你无此操作权限");
    //    }

    //    var num = await _tenantRep.AsUpdateable()
    //        .Where(o => input.TenantIds.Contains(o.Id))
    //        .SetColumns(o => new SysTenant { TrainInventory = o.TrainInventory + input.TrainInventory })
    //        .ExecuteCommandAsync();

    //    if (num < 1)
    //    {
    //        throw Oops.Bah("批量修改模拟库存失败");
    //    }

    //    var lst = tenants.Select(o => new TrainInventoryLog
    //    {
    //        TrainInventory = input.TrainInventory,
    //        Remark = input.Remark,
    //        TenantId = o.Id
    //    });
    //    await _trainInventoryLogRep.InsertAsync(lst);
    //    var names = string.Join(',', tenants.Select(o => o.Name));
    //    _logger.LogInformation("租户{0}增加模拟库存{1}", names, input.TrainInventory);
    //}

    /// <summary>
    /// 获取租户模拟库存添加记录
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/sysTenant/getTrainInventoryLog")]
    public async Task<object> GetTrainInventoryLog([FromQuery] GetTrainInventoryLogInput input)
    {
        var logs = await _trainInventoryLogRep.Queryable
            .Where(u => u.TenantId == input.TenantId)
            .OrderByDescending(u => u.Id)
            .ToPagedListAsync(input.PageNo, input.PageSize);
        return logs.XnPagedResult();
    }

    /// <summary>
    /// 撤回指定库存添加记录
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpPost("/sysTenant/clearTrainInventoryLog")]
    public async Task ClearTrainInventoryLog(long id)
    {
        var log = await _trainInventoryLogRep.SingleAsync(u => u.Id == id);

        if (log == null)
        {
            throw Oops.Bah("不存在此记录");
        }

        if (log.LeftInventory == 0)
        {
            return;
        }

        var loginUser = UserManager.GetLoginUser();

        switch (loginUser.AdminType)
        {
            case AdminType.XwjxUser:
            case AdminType.Agent:
                break;
            default:
                throw Oops.Bah("你无此操作权限");
        }

        var tenantName = await _tenantRep.Where(o => o.Id == log.TenantId).Select(o => o.Name).FirstAsync();

        try
        {
            await _tenantRep.Ado.BeginTranAsync();

            if (loginUser.AdminType == AdminType.Agent) //代理的话需要把他发放出去的库存还原回去
            {
                if (log.TenantId == loginUser.TenantId)
                {
                    throw Oops.Bah("代理不能撤回自己的库存记录");
                }

                await _trainInventoryLogRep.InsertAsync(new TrainInventoryLog
                {
                    LeftInventory = log.LeftInventory,
                    TrainInventory = log.LeftInventory,
                    TrainMinute = log.TrainMinute,
                    Remark = "撤回库存：" + tenantName,
                    TenantId = loginUser.TenantId
                });

                await _tenantRep.AsUpdateable().Where(o => o.Id == loginUser.TenantId)
                .SetColumns(o => new SysTenant
                {
                    TrainInventory = o.TrainInventory + log.LeftInventory
                }).ExecuteCommandAsync();
            }

            await _trainInventoryLogRep.AsUpdateable().Where(o => o.Id == id)
                .SetColumns(o => new TrainInventoryLog
                {
                    LeftInventory = 0,
                    TrainInventory = o.TrainInventory - log.LeftInventory
                }).ExecuteCommandAsync();
            await _trainInventoryLogRep.InsertAsync(new TrainInventoryLog
            {
                LeftInventory = 0,
                TrainInventory = -log.LeftInventory,
                TrainMinute = log.TrainMinute,
                Remark = "撤回库存",
                TenantId = log.TenantId
            });
            await _tenantRep.AsUpdateable().Where(o => o.Id == log.TenantId)
                .SetColumns(o => new SysTenant
                {
                    TrainInventory = o.TrainInventory - log.LeftInventory
                }).ExecuteCommandAsync();

            await _tenantRep.Ado.CommitTranAsync();
        }
        catch (AppFriendlyException)
        {
            await _tenantRep.Ado.RollbackTranAsync();
            throw;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "撤回库存失败 {0}", JSON.Serialize(log));
            await _tenantRep.Ado.RollbackTranAsync();
            throw Oops.Bah("撤回库存失败！");
        }
    }

    /// <summary>
    /// 赠送时长
    /// </summary>
    [HttpPost("/traintimelog/addFreeTrain")]
    public async Task AddFreeTrain(AddTrainFreeInput input)
    {
        var loginUser = UserManager.GetLoginUser();

        switch (loginUser.AdminType)
        {
            case AdminType.XwjxUser:
            case AdminType.Agent:
            case AdminType.None: //允许部分驾校赠送时长
                break;
            default:
                throw Oops.Bah("你无此权限");
        }

        var student = await _studentRep.FirstOrDefaultAsync(o => o.Id == input.StudentId);

        if (student == null)
        {
            throw Oops.Bah("不存在此学员");
        }

        if (student.TrainLeftMinute == -1)
        {
            throw Oops.Bah("此学员无限时长无需赠送时长");
        }

        await _studentRep.AsUpdateable().Where(o => o.Id == input.StudentId)
            .SetColumns(o => new Student
        {
            TrainLeftMinute = o.TrainLeftMinute + input.AddMinute
        }).ExecuteCommandAsync();

        var log = await _trainTimeLogRep.InsertAsync(new TrainTimeLog
        {
            AddMinute = input.AddMinute,
            StudentId = student.Id,
            TrainLeftMinute = student.TrainLeftMinute + input.AddMinute,
            Remark = "赠送时长"
        });
    }
}
