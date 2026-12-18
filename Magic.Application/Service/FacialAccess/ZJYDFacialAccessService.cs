using Microsoft.AspNetCore.Authorization;
using Magic.Application.Entity.FacialAcces;


[ApiDescriptionSettings("Application", Name = "FacialAccess", Order = 100)]
[AllowAnonymous]
public class ZJYDFacialAccessService : IZJYDFacialAccessService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<Student> _studentRep;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly SqlSugarRepository<SysOrg> _sysOrgRep;
    private readonly SqlSugarRepository<Accesspersonsync> _accesspersonsyncRep;
    private readonly SqlSugarRepository<Accesscontroldevice> _accesscontroldeviceRep;
    private readonly ISysFileService _sysFileService;
    private readonly IZHTFacialAccessService _zHTFacialAccessService;

    public ZJYDFacialAccessService(SqlSugarRepository<Student> studentRep, IHttpContextAccessor httpContextAccessor,
        SqlSugarRepository<SysOrg> sysOrgRep, SqlSugarRepository<Accesspersonsync> accesspersonsyncRep,
        SqlSugarRepository<Accesscontroldevice> accesscontroldeviceRep,
        ISysFileService sysFileService, IZHTFacialAccessService zHTFacialAccessService)
    {
        _studentRep = studentRep;
        _httpContextAccessor = httpContextAccessor;
        _sysOrgRep = sysOrgRep;
        _accesspersonsyncRep = accesspersonsyncRep;
        _accesscontroldeviceRep = accesscontroldeviceRep;
        _sysFileService = sysFileService;
        _zHTFacialAccessService = zHTFacialAccessService;
    }

    /// <summary>
    /// 添加人员信息
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("ZJYDFacialAccess/add")]
    public async Task<dynamic> AddZJYDFacialAccess(AddZJYDFacialAccessInput input)
    {
        var loginUser = UserManager.GetLoginUser();
        var operators = loginUser.Name ?? "superAdmin";
        var person = await _studentRep.Where(r => input.Id.Contains(r.Id)).ToListAsync();
        if (input.EndTime < input.StartTime) throw Oops.Bah("日期错误");
        foreach (var son in person)
        {
            if (string.IsNullOrEmpty(son.Avatar)) throw Oops.Bah($"{son.Name}无头像");
            if (!son.Phone.IsPhone()) throw Oops.Bah($"{son.Name}电话号码错误");
            if (await _accesspersonsyncRep.AnyAsync(u => u.SourceId == son.Id)) throw Oops.Bah($"{son.Name}已存在");
        }
        //添加人员
        var result = await _zHTFacialAccessService.BatchAddPersonnel(new BatchAddPersonnelInput() { Id = input.Id, Operator = operators });
        List<Acrms> acrmsList = new();
        List<Accesspersonsync> list = new();
        foreach (var item in result.Data.success_list)
        {
            list.Add(new Accesspersonsync()
            {
                SourceId = item.person_code.ParseToLong(),
                StartTime = input.StartTime,
                EndTime = input.EndTime,
                DeviceId = JSON.Serialize(input.DeviceId),
                IsValid = 1,
                Source = input.Source
            });
            acrmsList.Add(new Acrms()
            {
                person_code = item.person_code,
                door_id_list = input.DeviceId
            });
        }
        //添加人脸
        await _zHTFacialAccessService.BatchAddFaceAccessWayConfig(new BatchAddFaceAccessInput() { Operator = operators, Id = input.Id });

        //添加权限
        await _zHTFacialAccessService.EditAcmsPrivilege(new EditAcms() { Operator = operators, list = acrmsList });

        await _accesspersonsyncRep.InsertAsync(list);
        return result.Data;
    }

    /// <summary>
    /// 删除门禁人员信息
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("ZJYDFacialAccess/delete")]
    public async Task<dynamic> DeleteZJYDFacialAccess(DeleteZJYDFacialAccessInput input)
    {
        if (input.list.Any()) return null;
        var result = await _zHTFacialAccessService.BatchDeletePersonnel(new DeletePersonnelInput() { Operator = input.Operator, list = input.list });
        List<long> list = new();
        foreach (var item in result.Data.success_list)
        {
            await _accesspersonsyncRep.DeleteAsync(u => u.SourceId == item.person_code.ParseToLong());
        }
        return result.Data;
    }

    /// <summary>
    /// 查看门禁人员信息
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("ZJYDFacialAccess/Query")]
    public async Task<object> QueryZJYDFacialAccess([FromQuery] QueryZJYDFacialAccessInput input)
    {
        var result = await _accesspersonsyncRep.Context.Queryable<Accesspersonsync>()
            .InnerJoin<Student>((ac, st) => st.Id == ac.SourceId)
            .WhereIF(!string.IsNullOrEmpty(input.Name), (ac, st) => st.Name.Contains(input.Name))
            .WhereIF(!string.IsNullOrEmpty(input.Phone), (ac, st) => st.Phone.Contains(input.Phone))
            .Select((ac, st) => new QueryZJYDFacialAccessOutput
            {
                Name = st.Name,
                CardId = st.CardId,
                Phone = st.Phone,
                Id = ac.Id,
                StartTime = ac.StartTime,
                EndTime = ac.EndTime,
                SourceId = ac.SourceId,
                DeviceName = SqlFunc.Subqueryable<Accesscontroldevice>()
                                   .Where(r => ac.DeviceId.Contains(r.DeviceId.ToString()))
                                   .SelectStringJoin(r => r.DeviceName, ","),
                IsValid = ac.IsValid
            })
            .ToPagedListAsync(input.PageNo, input.PageSize);
        return result.XnPagedResult();
    }

    /// <summary>
    /// 查看门禁信息
    /// </summary>
    /// <returns></returns>
    [HttpGet("ZJYDFacialAccess/GetDoorInfo")]
    public async Task<dynamic> GetZJYDDoorInfo()
    {
        var device = await _accesscontroldeviceRep.Context.Queryable<Accesscontroldevice>()
            .Select(u => new { u.DeviceName, u.DeviceId })
            .ToListAsync();
        return device;
    }

    /// <summary>
    /// 根据id查看
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("ZJYDFacialAccess/detail")]
    public async Task<dynamic> ZJYFFacialAccessDetail(ZJYFFacialAccessDetailInput input)
    {
        var result = await _accesspersonsyncRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        return result;
    }

    /// <summary>
    /// 修改门禁人员信息
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("ZJYDFacialAccess/update")]
    public async Task UpdateZJYDFacialAccess(UpdateZJYDFacialAccessInput input)
    {
        var info = await _accesspersonsyncRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        info.StartTime = input.StartTime;
        info.EndTime = input.EndTime;
        info.DeviceId = JSON.Serialize(input.DeviceId);
        info.IsValid = input.IsValid;
        await _accesspersonsyncRep.UpdateAsync(info);
    }

    /// <summary>
    /// 门禁设备信息同步
    /// </summary>
    /// <returns></returns>
    [HttpGet("ZJYDFacialAccess/doorInfoSyn")]
    [AllowAnonymous]
    public async Task DoorInfoSyn()
    {
        var result = await _zHTFacialAccessService.QueryDoorInfo();
        var device = await _accesscontroldeviceRep.Context.Queryable<Accesscontroldevice>().ToListAsync();
        if (result.Data.Count != device.Count)
        {
            List<Accesscontroldevice> list = new List<Accesscontroldevice>();
            foreach (var item in result.Data)
            {
                if (!device.Any(u => u.Id == item.Door_id))
                {
                    list.Add(new Accesscontroldevice
                    {
                        DeviceId = item.Door_id,
                        DeviceName = item.Door_name,
                    });
                }
            }
            await _accesscontroldeviceRep.InsertAsync(list);
        }
    }
}


