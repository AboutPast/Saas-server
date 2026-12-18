using Azure.Core;
using FreeRedis;
using Furion.DataEncryption;
using Furion.DataEncryption.Extensions;
using Furion.LinqBuilder;
using Magic.Application;
using Magic.Application.Entity;
using Magic.Application.Entity.Device;
using Magic.Application.Plugins.AnHuiJiShi;
using Magic.Application.Plugins.Dxjd;
using Magic.Application.Plugins.Dxjd.Dto;
using Magic.Application.Service.Training.Dto;
using Magic.Core.SqlSugar;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using SqlSugar.Extensions;
using System.Globalization;
using System.Net.Http;

namespace Magic.Core.Service;

/// <summary>
/// 安庆驾校相关服务
/// </summary>
[ApiDescriptionSettings("Application", Name = "anqing", Order = 160)]
public class AnQingService : IDynamicApiController, ITransient
{
    //private readonly SqlSugarRepository<AllStudent> _allStudentRep; // 所有学员表仓储
    private readonly IRedisClient _redisClient;
    private readonly IHubContext<DeviceHub> _hubContext;
    private readonly ILogger<AnQingService> _logger;
    private readonly AnHuiJiShiApi _anhuiJiShiApi;
    private readonly ISysFileService _sysFileService;

    public AnQingService(
        //SqlSugarRepository<AllStudent> allStudentRep,
        IRedisClient redisClient,
        ILogger<AnQingService> logger,
            AnHuiJiShiApi anhuiJiShiApi,
            ISysFileService sysFileService,
        IHubContext<DeviceHub> hubContext)
    {
        //_allStudentRep = allStudentRep;
        _redisClient = redisClient;
        _hubContext = hubContext;
        _logger = logger;
        _anhuiJiShiApi = anhuiJiShiApi;
        _sysFileService = sysFileService;
    }

    /// <summary>
    /// 学员登录-计时平台登录
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("anqing/login")]
    [AllowAnonymous]
    public async Task<string> Login([FromBody] AnQingStudentLoginInput input)
    {
        var result = await _anhuiJiShiApi.StudentInfoQuery(new StudentInfoQueryInput
        {
            Phone = input.Phone
        });

        if (result.errorcode != 0)
        {
            _logger.LogWarning("安庆学员拉取失败 {0} {1}", result.message, JSON.Serialize(input));
            throw Oops.Bah("学员信息拉取失败 {0}", result.message);
        }

        var coatchResult = await _anhuiJiShiApi.TeacherInfoQuery(new TeacherInfoQueryInput
        {
            TeacherCode = input.CoachPhone
        });

        if (coatchResult.errorcode != 0)
        {
            _logger.LogWarning("安庆教练拉取失败 {0} {1}", coatchResult.message, JSON.Serialize(input));
            throw Oops.Bah("教练信息拉取失败 {0}", coatchResult.message);
        }

        if (result.data.inscode != coatchResult.data.inscode)
        {
            throw Oops.Bah("学员和教练非同一个驾校");
        }

        int expiredTime = 24 * 60;
        var accessToken = JWTEncryption.Encrypt(new Dictionary<string, object>
        {
            {ClaimConst.CLAINM_USERID, result.data.stunum}, //此字段作废
            {ClaimConst.TENANT_ID, result.data.inscode},
            {ClaimConst.CLAINM_ACCOUNT, input.Phone},
            {ClaimConst.CLAINM_NAME, result.data.name},
            {ClaimConst.CLAINM_ADMINTYPE, AdminType.Student},
            {ClaimConst.CLAINM_TENANT_NAME, result.data.stunum }, //用户ID有可能0开头，改为用驾校名称字段存储学员编号
            {ClaimConst.CLAINM_OrgId, coatchResult.data.coachnum}, //门店ID没用上，存储教练编号
            {ClaimConst.CLAINM_DeviceId, input.DeviceId}
        }, expiredTime);

        _logger.LogDebug("安庆登录 {0} {1} {2} {3}", accessToken, JSON.Serialize(input), JSON.Serialize(result), JSON.Serialize(coatchResult));
        await _hubContext.Clients.Group(input.DeviceId.ToString()).SendAsync("AqLoggedIn", accessToken, result.data, input.CoachPhone);
        return accessToken;
    }

    /// <summary>
    /// 获取模拟器二维码
    /// </summary>
    [HttpPost("/anqing/getQrCode")]
    [AllowAnonymous]
    public async Task<GetDeviceQrCodeOutput> GetQrCode(GetAnQingQrCodeInput input)
    {
        var expireTime = DateTimeOffset.UtcNow.AddMinutes(2).ToUnixTimeSeconds();

        return new GetDeviceQrCodeOutput
        {
            URL = $"{CommonConst.BgHost}/aqh5/#/login-account?deviceId={input.DeviceId}&coachPhone={input.CoachPhone}&expTime={expireTime}",
            Type = 2,
            ExpireTime = expireTime
        };
    }

    /// <summary>
    /// 学员开始训练
    /// </summary>
    [HttpPost("/anqing/beginTrain")]
    [StudentApi]
    public async Task BeginTrain(BeginTrainInput input)
    {
        var loginUser = UserManager.GetLoginUser();

        if (loginUser.DeviceId == 0)
        {
            throw Oops.Bah("非学员登录");
        }

        _logger.LogDebug("安庆BeginTrain {0} {1}", JSON.Serialize(loginUser), JSON.Serialize(input));
        await _hubContext.Clients.Group(loginUser.DeviceId.ToString()).SendAsync("AqBeginTrain", input, loginUser.Account);
        await _redisClient.SetAsync(GetClassRecordInputKey(loginUser), new ClassRecordInput
        {
            coachnum = loginUser.OrgId.ToString(),
            inscode = loginUser.TenantId.ToString(),
            simunum = loginUser.DeviceId.ToString(),
            stunum = loginUser.TenantName,
            subjcode = await Getsubjcode(loginUser, input.Type)
        }, CommonConst.CacheDay1);
    }

    private string GetClassRecordInputKey(LoginUser loginUser)
    {
        return $"ClassRecordInput:{loginUser.TenantName}{loginUser.iat}";
    }

    /// <summary>
    /// 上传图片
    /// </summary>
    /// <param name="file"></param>
    /// <param name="type">图片类型 1过程 2签到 3签退></param>
    /// <returns></returns>
    [StudentApi]
    [HttpPost("/anqing/uploadImage")]
    public async Task UploadImage(IFormFile file, string type)
    {
        var now = DateTime.Now;
        var postTime = now.ToTimestampSeconds() * 1000;//抹除毫秒部分，避免图片时间大于结束时间
        var nowStr = now.ToString(CommonConst.DateTimeFileFormat);
        string typeName;
        var loginUser = UserManager.GetLoginUser();
        var key = GetClassRecordInputKey(loginUser);
        var recordInput = await _redisClient.GetAsync<ClassRecordInput>(key);

        if (recordInput == null)
        {
            throw Oops.Bah("未开始培训");
        }

        switch (type)
        {
            case "1":
                typeName = "Process";
                break;
            case "2":
                typeName = "Sign";
                recordInput.starttime = nowStr;
                break;
            case "3":

                if (recordInput.starttime.IsNullOrEmpty())
                {
                    throw Oops.Bah("请先上传签到照片");
                }

                typeName = "SignOut";
                recordInput.endtime = nowStr;
                var startTime = DateTime.ParseExact(recordInput.starttime, CommonConst.DateTimeFileFormat, CultureInfo.InvariantCulture, DateTimeStyles.None);
                recordInput.total = (int)now.Subtract(startTime).TotalMinutes;
                recordInput.duration = recordInput.total.ToString();
                break;
            default:
                throw Oops.Bah("图片类型必填");
        }

        var fileType = $"AqJiShi/{loginUser.TenantName}";
        var name = $"{typeName}_{nowStr}{new Random().Next(10, 99)}";
        var fileInfo = await _sysFileService.UploadImage(file, fileType, name);
        var fullPath = Path.Combine(App.WebHostEnvironment.WebRootPath, fileInfo.FilePath, fileInfo.FileObjectName);
        var result = await _anhuiJiShiApi.Imageup(fullPath, file.FileName);

        if (result.errorcode != 0)
        {
            _logger.LogWarning("安庆传图失败 {0} {1} {2}", result.message, JSON.Serialize(loginUser), typeName);
            throw Oops.Bah("安庆传图失败 {0}", result.message);
        }

        var j3Result = await _anhuiJiShiApi.JsNonCarImageup(new JsNonCarImageupInput
        {
            devnum = loginUser.DeviceId.ToString(),
            classid = loginUser.iat,
            coachnum = loginUser.OrgId.ToString(),
            inscode = loginUser.TenantId.ToString(),
            stunum = loginUser.TenantName,
            picno = result.data.id,
            picurl = fileInfo.Url,
            postime = postTime,
            reason = type,
            subjcode = recordInput.subjcode,
            mode = 129,
            stateflag = 1,
            size = "1",
            type = "3"
        });

        switch (type)
        {
            case "1":
                recordInput.photo2 = result.data.id;
                break;
            case "2":
                recordInput.photo1 = result.data.id;
                break;
            case "3":
                recordInput.photo3 = result.data.id;
                break;
        }

        if (j3Result.errorcode != 0)
        {
            _logger.LogWarning("安庆传图JsNonCarImageup失败 {0} {1} {2} {3}", j3Result.message, JSON.Serialize(loginUser), typeName, JSON.Serialize(recordInput));
            //throw Oops.Bah("安庆传图失败 {0}", result.message);
        }

        await _redisClient.SetAsync(GetClassRecordInputKey(loginUser), recordInput, CommonConst.CacheDay1);
    }

    /// <summary>
    /// 获取课程编码
    /// </summary>
    /// <param name="loginUser"></param>
    /// <param name="type"></param>
    /// <returns></returns>
    private async Task<string> Getsubjcode(LoginUser loginUser, int type)
    {
        var result = await _anhuiJiShiApi.StudentInfoQuery(new StudentInfoQueryInput
        {
            Phone = loginUser.Account
        });
        string carType;

        switch (result.data.traintype)
        {
            case "C1":
                carType = "21";
                break;
            case "A1":
                carType = "01";
                break;
            case "A2":
                carType = "02";
                break;
            case "A3":
                carType = "03";
                break;
            case "B1":
                carType = "11";
                break;
            case "B2":
                carType = "12";
                break;
            case "C2":
                carType = "22";
                break;
            case "C3":
                carType = "23";
                break;
            case "C4":
                carType = "24";
                break;
            case "C5":
                carType = "25";
                break;
            case "C6":
                carType = "26";
                break;
            case "D":
                carType = "31";
                break;
            case "E":
                carType = "32";
                break;
            case "F":
                carType = "33";
                break;
            case "M":
                carType = "41";
                break;
            case "N":
                carType = "42";
                break;
            case "P":
                carType = "43";
                break;
            default:
                carType = "00";
                break;
        }

        string part;

        switch (type)
        {
            case 2:
                part = "213";
                break;
            case 3:
                part = "336";
                break;
            default:
                throw Oops.Bah("暂未支持此培训项目");
        }


        return $"3{carType}{part}0000";
    }

    /// <summary>
    /// 上传教学日志（电子教学日志上报）
    /// </summary>
    /// <remarks>参数详见表A.10</remarks>
    /// <param name="input">教学日志数据</param>
    /// <returns>上传结果</returns>
    [HttpPost("/anqing/classRecord")]
    [StudentApi]
    public async Task ClassRecord([FromBody] ClassRecordSimpleInput input)
    {
        var loginUser = UserManager.GetLoginUser();
        var key = GetClassRecordInputKey(loginUser);
        var recordInput = await _redisClient.GetAsync<ClassRecordInput>(key);

        if (recordInput == null)
        {
            throw Oops.Bah("未开始培训");
        }

        recordInput.mileage = input.Mileage;
        //recordInput.duration = input.Duration;
        //recordInput.total = input.Total;
        _logger.LogDebug("安庆上传教学日志{0}", JSON.Serialize(recordInput));
        var result = await _anhuiJiShiApi.ClassRecord(recordInput);

        if (result.errorcode != 0)
        {
            _logger.LogWarning("上传安庆教学日志失败 {0} {1} {2}", result.message, JSON.Serialize(loginUser), JSON.Serialize(recordInput));
            throw Oops.Bah("上传安庆教学日志失败 {0}", result.message);
        }
    }
}