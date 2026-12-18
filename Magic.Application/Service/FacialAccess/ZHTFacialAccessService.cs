using Microsoft.AspNetCore.Authorization;
using Furion.RemoteRequest.Extensions;
using Furion.DataEncryption;
using Microsoft.Extensions.Options;

[ApiDescriptionSettings("Application", Name = "FacialAccess", Order = 100)]
[AllowAnonymous]
public class ZHTFacialAccessService : IZHTFacialAccessService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<Student> _studentRep;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly SqlSugarRepository<SysOrg> _sysOrgRep;
    private readonly SqlSugarRepository<Accesspersonsync> _accesspersonsyncRep;
    private readonly ISysFileService _sysFileService;
    private readonly ExtendApi _extendApi;

    public ZHTFacialAccessService(SqlSugarRepository<Student> studentRep, IHttpContextAccessor httpContextAccessor,
        SqlSugarRepository<SysOrg> sysOrgRep, SqlSugarRepository<Accesspersonsync> accesspersonsyncRep,
        ISysFileService sysFileService, IOptions<ExtendApi> extendApi)
    {
        _studentRep = studentRep;
        _httpContextAccessor = httpContextAccessor;
        _sysOrgRep = sysOrgRep;
        _accesspersonsyncRep = accesspersonsyncRep;
        _sysFileService = sysFileService;
        _extendApi = extendApi.Value;
    }
    /// <summary>
    /// 新增组织
    /// </summary>
    /// <returns></returns>
    [NonUnify]
    [HttpPost("ZHTFacialAccess/addOrganization")]
    public async Task<dynamic> AddOrganization()
    {
        var orgs = await _sysOrgRep.Queryable.ToListAsync();
        var list = new AddOrganizationInput();
        list.List = new List<AddOrg>();
        var result = new ZHTAccessResult<AddOrgResult>();
        if (orgs != null)
        {
            for (int i = 0; i < orgs.Count; i++)
            {
                var org = new AddOrg();
                org.Org_code = orgs[i].Id == 0 ? "" : orgs[i].Id.ToString();
                org.Parent_code = orgs[i].Pid == 0 ? "" : orgs[i].Pid.ToString();
                org.Name = orgs[i].Name;
                list.List.Add(org);
            }
            string appkey = _extendApi.ZHTAccess.appkey;
            string appsecret = _extendApi.ZHTAccess.secret;
            byte[] bytes = System.Text.Encoding.UTF8.GetBytes($"{appkey}:{DateTime.Now.ToString(CommonConst.DateTimeFileFormat)}");
            string authorization = Convert.ToBase64String(bytes);
            string sign = MD5Encryption.Encrypt($"{appkey}:{DateTime.Now.ToString(CommonConst.DateTimeFileFormat)}:{appsecret}");

            var requestParameters = JSON.Serialize(list);
            var headers = new Dictionary<string, string>
        {
            { "Authorization", authorization }
        };
            result = await $"{_extendApi.ZHTAccess.apiurl}/addOrganization?sign={sign}"
                .SetHeaders(headers)
                .SetBody(requestParameters, "application/json")
                .PostAsAsync<ZHTAccessResult<AddOrgResult>>();
        }
        return result;
    }

    /// <summary>
    /// 3.4.3删除组织信息
    /// </summary>
    [NonUnify]
    [HttpPost("ZHTFacialAccess/deleteOrganization")]
    public async Task<dynamic> DeleteOrganization(DeleteOrganizationInput input)
    {
        AuthorizationAndSign(out string authorization, out string sign);

        var requestParameters = JSON.Serialize(input);
        var headers = new Dictionary<string, string>
        {
            { "Authorization", authorization }
        };
        var result = await $"{_extendApi.ZHTAccess.apiurl}/deleteOrganization?sign={sign}"
            .SetHeaders(headers)
            .SetBody(requestParameters, "application/json")
            .PostAsAsync<ZHTAccessResult>();
        return result;
    }

    /// <summary>
    /// 3.4.4新增人员信息
    /// </summary>
    [NonUnify]
    [HttpPost("ZHTFacialAccess/BatchAddPersonnel")]
    public async Task<ZHTAccessResult<AddPersonResult>> BatchAddPersonnel(BatchAddPersonnelInput input)
    {
        var person = await _studentRep.Context.Queryable<Student>()
            .WhereIF(!input.IsNullOrZero() && input.Id.Count != 0, u => input.Id.Contains(u.Id)).ToListAsync() ?? throw Oops.Bah(ErrorCode.A0001);
        var addperson = new AddPerson();
        addperson.Operator = input.Operator;
        addperson.list = new List<Person>();
        var result = new ZHTAccessResult<AddPersonResult>();
        if (person != null)
        {
            for (int i = 0; i < person.Count; i++)
            {
                var newperson = new Person();
                newperson.person_code = person[i].Id.ToString();
                newperson.phone = person[i].Phone;
                newperson.name = person[i].Name;
                newperson.org_code = person[i].OrgId.ToString();
                newperson.certificate_type = 0;
                newperson.id_card_num = person[i].CardId;
                addperson.list.Add(newperson);
            }

            AuthorizationAndSign(out string authorization, out string sign);

            var requestParameters = JSON.Serialize(addperson);
            var headers = new Dictionary<string, string>
        {
            { "Authorization", authorization }
        };
            result = await $"{_extendApi.ZHTAccess.apiurl}/batchAddPersonnel?sign={sign}"
                .SetHeaders(headers)
                .SetBody(requestParameters, "application/json")
                .PostAsAsync<ZHTAccessResult<AddPersonResult>>();

            /*日志记录
            var log = new SysLogOp
            {
                Name = "ZHTFacialAccess/batchAddPersonnel",
                Success = YesOrNot.Y,
                Url = "ZHTFacialAccess/batchAddPersonnel",
                ClassName = "ZHTFacialAccess",
                MethodName = "batchAddPersonnel",
                ReqMethod = "Post",
                Param = requestParameters,
                OpTime = DateTime.Now,
                Result = JSON.Serialize(result)
            };
            await _sysOpLogRep.InsertAsync(log);*/

        }
        return result;
    }

    /// <summary>
    /// 3.4.6删除人员信息
    /// </summary>
    [NonUnify]
    [HttpPost("ZHTFacialAccess/batchDeletePersonnel")]
    public async Task<ZHTAccessResult<EditAcmsResult>> BatchDeletePersonnel(DeletePersonnelInput input)
    {
        var result = new ZHTAccessResult<EditAcmsResult>();
        AuthorizationAndSign(out string authorization, out string sign);

        var requestParameters = JSON.Serialize(input);
        var headers = new Dictionary<string, string>
        {
            { "Authorization", authorization }
        };
        result = await $"{_extendApi.ZHTAccess.apiurl}/batchDeletePersonnel?sign={sign}"
            .SetHeaders(headers)
            .SetBody(requestParameters, "application/json")
            .PostAsAsync<ZHTAccessResult<EditAcmsResult>>();
        return result;
    }

    /// <summary>
    /// 3.1.2获取用户信息
    /// </summary>
    /// <returns></returns>
    [NonUnify]
    [HttpPost("ZHTFacialAccess/queryOwnerInfo")]
    public async Task<object> QueryOwnerInfo(QueryOwnerInfoInput Input)
    {
        AuthorizationAndSign(out string authorization, out string sign);
        var headers = new Dictionary<string, string>
        {
            { "Authorization", authorization }
        };
        var requestParameters = JSON.Serialize(Input);
        var result = await $"{_extendApi.ZHTAccess.apiurl}/queryOwnerInfo?sign={sign}"
            .SetHeaders(headers)
            .SetBody(requestParameters, "application/json")
            .PostAsAsync<ZHTAccessResult<QueryOwnerInfoOutput>>();
        return result;
    }

    /// <summary>
    /// 3.1.5获取用户门禁权限
    /// </summary>
    /// <returns></returns>
    [NonUnify]
    [HttpPost("ZHTFacialAccess/queryAcmsPrivilege")]
    public async Task<object> QueryAcmsPrivilege(QueryAcmsPrivilegeInput Input)
    {
        AuthorizationAndSign(out string authorization, out string sign);
        var headers = new Dictionary<string, string>
        {
            { "Authorization", authorization }
        };
        var requestParameters = JSON.Serialize(Input);
        var result = await $"{_extendApi.ZHTAccess.apiurl}/queryAcmsPrivilege?sign={sign}"
            .SetHeaders(headers)
            .SetBody(requestParameters, "application/json")
            .PostAsAsync<QueryAcmsPrivilegeOutput>();
        return result;
    }

    /// <summary>
    /// 获取门信息
    /// </summary>
    /// <returns></returns>
    [NonUnify]
    [HttpPost("ZHTFacialAccess/queryDoorInfo")]
    public async Task<QueryDoorInfoResult> QueryDoorInfo()
    {
        AuthorizationAndSign(out string authorization, out string sign);
        var headers = new Dictionary<string, string>
        {
            { "Authorization", authorization }
        };
        var result = await $"{_extendApi.ZHTAccess.apiurl}/queryDoorInfo?sign={sign}"
            .SetHeaders(headers)
            .SetBody("{}", "application/json")
            .PostAsAsync<QueryDoorInfoResult>();
        return result;
    }

    /// <summary>
    /// 3.1.9获取门禁设备列表
    /// </summary>
    /// <returns></returns>
    [NonUnify]
    [HttpPost("ZHTFacialAccess/queryUsefulExternalDeviceList")]
    public async Task<object> QueryUsefulExternalDeviceList(ExternalDeviceListInput input)
    {
        AuthorizationAndSign(out string authorization, out string sign);
        var headers = new Dictionary<string, string>
        {
            { "Authorization", authorization }
        };
        var requestParameters = JSON.Serialize(input);
        var result = await $"{_extendApi.ZHTAccess.apiurl}/queryUsefulExternalDeviceList?sign={sign}"
            .SetHeaders(headers)
            .SetBody(requestParameters, "application/json")
            .PostAsAsync<ExternalDeviceListResult>();
        return result;
    }

    /// <summary>
    /// 编辑人员权限
    /// </summary>
    [NonUnify]
    [HttpPost("ZHTFacialAccess/editAcmsPrivilege")]
    public async Task<ZHTAccessResult<EditAcmsResult>> EditAcmsPrivilege(EditAcms input)
    {
        var result = new ZHTAccessResult<EditAcmsResult>();

        AuthorizationAndSign(out string authorization, out string sign);

        var requestParameters = JSON.Serialize(input);
        var headers = new Dictionary<string, string>
        {
            { "Authorization", authorization }
        };
        result = await $"{_extendApi.ZHTAccess.apiurl}/editAcmsPrivilege?sign={sign}"
            .SetHeaders(headers)
            .SetBody(requestParameters, "application/json")
            .PostAsAsync<ZHTAccessResult<EditAcmsResult>>();
        return result;
    }



    /// <summary>
    /// 3.5.2编辑人员权限及权限有效时间 // 权限组模式不可用
    /// </summary>
    /// <returns></returns>
    public async Task<dynamic> EditAcmsPrivilegeWithTime(EditAcmsTime input)
    {
        var result = new ZHTAccessResult<EditAcmsTimeResult>();
        AuthorizationAndSign(out string authorization, out string sign);

        var requestParameters = JSON.Serialize(input);
        var headers = new Dictionary<string, string>
        {
            { "Authorization", authorization }
        };
        result = await $"{_extendApi.ZHTAccess.apiurl}/editAcmsPrivilegeWithTime?sign={sign}"
            .SetHeaders(headers)
            .SetBody(requestParameters, "application/json")
            .PostAsAsync<ZHTAccessResult<EditAcmsTimeResult>>();
        return result;
    }
    /// <summary>
    /// 3.5.6编辑人员人脸凭证
    /// </summary>
    /// <returns></returns>
    [NonUnify]
    [HttpPost("ZHTFacialAccess/BatchAddFaceAccessWayConfig")]
    public async Task<ZHTAccessResult<AddFaceResult>> BatchAddFaceAccessWayConfig(BatchAddFaceAccessInput input)
    {
        var person = await _studentRep.Where(r => input.Id.Contains(r.Id)).ToListAsync();
        var addface = new AddFace();
        addface.Operator = input.Operator;
        addface.list = new List<Face>();
        var result = new ZHTAccessResult<AddFaceResult>();
        if (person != null)
        {
            for (int i = 0; i < person.Count; i++)
            {
                var face = new Face();
                face.person_code = person[i].Id.ToString();
                QueryFileInoInput fileInput = new QueryFileInoInput();
                fileInput.Id = long.Parse(person[i].Avatar);
                var file = await _sysFileService.GetFileInfo(fileInput);
                var filePath = Path.Combine(App.WebHostEnvironment.WebRootPath, file.FilePath, file.FileObjectName);
                byte[] imageBytes = File.ReadAllBytes(filePath);
                // 将图片转换为Base64编码
                string base64String = Convert.ToBase64String(imageBytes);

                face.face_base64 = base64String;

                addface.list.Add(face);
            }
            AuthorizationAndSign(out string authorization, out string sign);

            var requestParameters = JSON.Serialize(addface);
            var headers = new Dictionary<string, string>
        {
            { "Authorization", authorization }
        };
            result = await $"{_extendApi.ZHTAccess.apiurl}/batchAddFaceAccessWayConfig?sign={sign}"
                .SetHeaders(headers)
                .SetBody(requestParameters, "application/json")
                .PostAsAsync<ZHTAccessResult<AddFaceResult>>();
        }
        return result;
    }

    /// <summary>
    /// 3.5.7删除人员人脸凭证
    /// </summary>
    [NonUnify]
    [HttpPost("ZHTFacialAccess/batchDeleteFaceAccessWayConfig")]
    public async Task<dynamic> BatchDeleteFaceAccessWayConfig(DeleteFaceAccessInput input)
    {
        var result = new ZHTAccessResult<EditAcmsResult>();
        AuthorizationAndSign(out string authorization, out string sign);

        var requestParameters = JSON.Serialize(input);
        var headers = new Dictionary<string, string>
        {
            { "Authorization", authorization }
        };
        result = await $"{_extendApi.ZHTAccess.apiurl}/batchDeleteFaceAccessWayConfig?sign={sign}"
            .SetHeaders(headers)
            .SetBody(requestParameters, "application/json")
            .PostAsAsync<ZHTAccessResult<EditAcmsResult>>();
        return result;
    }

    /// <summary>
    /// 认证和签名
    /// </summary>
    /// <param name="authorization"></param>
    /// <param name="sign"></param>
    private void AuthorizationAndSign(out string authorization, out string sign)
    {
        string appkey = _extendApi.ZHTAccess.appkey;
        string appsecret = _extendApi.ZHTAccess.secret;
        byte[] bytes = System.Text.Encoding.UTF8.GetBytes($"{appkey}:{DateTime.Now.ToString(CommonConst.DateTimeFileFormat)}");
        authorization = Convert.ToBase64String(bytes);
        sign = MD5Encryption.Encrypt($"{appkey}:{DateTime.Now.ToString(CommonConst.DateTimeFileFormat)}:{appsecret}");
    }
}