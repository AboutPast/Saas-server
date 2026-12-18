using Furion;
using Furion.DataEncryption;
using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Furion.EventBus;
using Furion.JsonSerialization;
using Furion.UnifyResult;
using Magic.Application.Entity.Student;
using Magic.Application.Service.FacialAccess;
using Magic.Application.Service.FacialAccess.Dto;
using Magic.Core;
using Magic.Core.Entity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UAParser;

/// <summary>
/// 人脸门禁
/// </summary>
[ApiDescriptionSettings("Application", Name = "FacialAccess", Order = 100)]
[AllowAnonymous]
public class FacialAccessService:IFacialAccessService,IDynamicApiController,ITransient
{
    private readonly SqlSugarRepository<Student> _studentRep;
    private readonly SqlSugarRepository<SysFile> _docrep;
    private readonly IHttpContextAccessor _httpContextAccessor;
    public FacialAccessService(SqlSugarRepository<Student> studentRep, SqlSugarRepository<SysFile> docrep, IHttpContextAccessor httpContextAccessor) 
    {
        _studentRep= studentRep;
        _docrep= docrep;
        _httpContextAccessor = httpContextAccessor;
    }
    [NonUnify]
    [HttpPost("restapi/auth")]
    public async Task<FacialAccessResult<FacialAccessAuthOutput>> GetAccessToken([FromQuery] FacialAccessAuthInput input)
    {
        
        var result = new FacialAccessResult<FacialAccessAuthOutput>();

        var token = MD5Encryption.Encrypt(MD5Encryption.Encrypt(input.DeviceNumber + input.PassWord + input.Timestamp));
        var data = new FacialAccessAuthOutput();
        data.Token = token;
        data.ExpireTime = DateTime.Now.AddDays(1).ToString(CommonConst.DateTimeFormat);
        result.Data = data;
        result.Code = 0;
        //var log = new SysLogOp
        //{
        //    Name = input.DeviceNumber,
        //    Success = YesOrNot.Y,
        //    Url = "/restapi/auth",
        //    ClassName = "restapi",
        //    MethodName = "auth",
        //    ReqMethod = "Post",
        //    Param = JSON.Serialize(input),
        //    OpTime = DateTime.Now,
        //    Result = JSON.Serialize(result)
        //};
        //await _sysOpLogRep.InsertAsync(log);
        return result;
    }
    [NonUnify]
    [HttpPost("restapi/heartbeat")]
    public async Task<FacialAccessResult<object>> HeartBeat([FromHeader] string token, [FromQuery] string deviceNumber)
    {
        
        var result= new FacialAccessResult<object>();
        result.Code= 0;
        result.Message = "操作成功";
        //var log = new SysLogOp
        //{
        //    Name = deviceNumber,
        //    Success = YesOrNot.Y,
        //    Url = "/restapi/heartbeat",
        //    ClassName = "restapi",
        //    MethodName = "heartbeat",
        //    ReqMethod = "Post",
        //    Param = JSON.Serialize(new { token = token, deviceNumber = deviceNumber }),
        //    OpTime = DateTime.Now,
        //    Result= JSON.Serialize(result)
        //};
        //await _sysOpLogRep.InsertAsync(log);
        return result;
    }
    [NonUnify]
    [HttpPost("restapi/getUpdatePersonList")]
    public async Task<FacialAccessResult<object>> GetUpdatePersonList([FromHeader]string token,[FromQuery]PersonListInput input)
    {
        
        var result = new FacialAccessResult<object>();
        var output = new List<PersonListOutput>();
        var data = await _studentRep.Context.Queryable<Student>().ToListAsync();
        if (data != null)
        {
            foreach (var item in data) 
            {
                output.Add(new PersonListOutput() { PersonNumber=item.Id.ToString(), UpdateTime= item.UpdatedTime != null ? ((DateTime)item.UpdatedTime).ParseToUnixTime().ToString() : ((DateTime)item.CreatedTime).ParseToUnixTime().ToString() });
            }
            result.Data = output;
        }
        result.Code= 0;
        result.Message= "操作成功";
        //var log = new SysLogOp
        //{
        //    Name = input.DeviceNumber,
        //    Success = YesOrNot.Y,
        //    Url = "/restapi/getUpdatePersonList",
        //    ClassName = "restapi",
        //    MethodName = "getUpdatePersonList",
        //    ReqMethod = "Post",
        //    Param = JSON.Serialize(new { token = token, deviceNumber = input.DeviceNumber }),
        //    OpTime = DateTime.Now,
        //    Result = JSON.Serialize(result)
        //};
        //await _sysOpLogRep.InsertAsync(log);
        return result;

    }
    [NonUnify]
    [HttpPost("restapi/getPersonInfo")]
    public async Task<FacialAccessResult<object>> GetPersonInfo([FromHeader] string token, [FromQuery] PersonInfoInput input)
    {
        HttpContext context = _httpContextAccessor.HttpContext;
        string baseUrl = $"{context.Request.Scheme}://{context.Request.Host}{context.Request.PathBase}";
        var result = new FacialAccessResult<object>();
        var output = new List<PersonInfoOutput>();
        string[] ids= !string.IsNullOrEmpty(input.PersonNumbers)?input.PersonNumbers.Split(','):null;
        var data = await _studentRep.Context.Queryable<Student>().WhereIF(!string.IsNullOrEmpty(input.PersonNumbers), r=> ids.Contains(r.Id.ToString())).ToListAsync();
        if (data != null)
        {
            foreach (var item in data)
            {
                output.Add(new PersonInfoOutput() 
                { 
                    PersonNumber = item.Id.ToString(),
                    UpdateTime = item.UpdatedTime!=null? ((DateTime)item.UpdatedTime).ParseToUnixTime().ToString(): ((DateTime)item.CreatedTime).ParseToUnixTime().ToString(),
                    Name=item.Name,IdCard=item.CardId,
                    FaceImage= item.Avatar!=null?$"{context.Request.Scheme}://{context.Request.Host}{context.Request.PathBase}/sysFileInfo/preview?id={item.Avatar}":null
                });
            }
            result.Data = output;
        }
        result.Code = 0;
        result.Message = "操作成功";
        //var log = new SysLogOp
        //{
        //    Name = input.DeviceNumber,
        //    Success = YesOrNot.Y,
        //    Url = "/restapi/getPersonInfo",
        //    ClassName = "restapi",
        //    MethodName = "getPersonInfo",
        //    ReqMethod = "Post",
        //    Param = JSON.Serialize(new { token = token, deviceNumber = input.DeviceNumber }),
        //    OpTime = DateTime.Now,
        //    Result = JSON.Serialize(result)
        //};
        //await _sysOpLogRep.InsertAsync(log);
        return result;
    }
    /// <summary>
    /// 上传下发失败原因
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("restapi/uploadSyncError")]
    public async Task<FacialAccessResult<object>> UploadSyncError(SyncErrorInput input)
    {
        var result = new FacialAccessResult<object>();
        result.Code=0;
        //var log = new SysLogOp
        //{
        //    Name = input.DeviceNumber,
        //    Success = YesOrNot.Y,
        //    Url = "/restapi/uploadSyncError",
        //    ClassName = "restapi",
        //    MethodName = "uploadSyncError",
        //    ReqMethod = "Post",
        //    Param = JSON.Serialize(input),
        //    OpTime = DateTime.Now,
        //    Result = JSON.Serialize(result)
        //};
        //await _sysOpLogRep.InsertAsync(log);

        return result;
    }
    /// <summary>
    /// 识别记录上传
    /// </summary>
    /// <returns></returns>
    [HttpPost("restapi/uploadRecord")]
    public Task<FacialAccessResult<object>> UploadRecord([FromQuery] UploadRecordInput input)
    { 
        var result = new FacialAccessResult<object>();
        result.Code=0;
        return Task.FromResult<FacialAccessResult<object>>(result) ;
    }
    [HttpPost("restapi/commandFeedback")]
    public async Task<FacialAccessResult<object>> CommandFeedback([FromHeader] string token, [FromQuery] string CommandId)
    {
        var result = new FacialAccessResult<object>();
        result.Code = 0;
        //var log = new SysLogOp
        //{
        //    Name = token,
        //    Success = YesOrNot.Y,
        //    Url = "/restapi/commandFeedback",
        //    ClassName = "restapi",
        //    MethodName = "commandFeedback",
        //    ReqMethod = "Post",
        //    Param = JSON.Serialize(CommandId),
        //    OpTime = DateTime.Now,
        //    Result = JSON.Serialize(result)
        //};
        //await _sysOpLogRep.InsertAsync(log);

        return result;
    }
}

