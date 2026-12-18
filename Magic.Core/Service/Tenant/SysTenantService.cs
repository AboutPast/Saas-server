using Dm.util;
using FreeRedis;
using Furion;
using Furion.DataEncryption;
using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Furion.FriendlyException;
using Furion.JsonSerialization;
using Furion.LinqBuilder;
using Magic.Core.Entity;
using Magic.Core.SqlSugar;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
namespace Magic.Core.Service;

/// <summary>
/// 租户服务
/// </summary>
[ApiDescriptionSettings(Name = "Tenant", Order = 100)]
public class SysTenantService : ISysTenantService, IDynamicApiController, ITransient
{

    private readonly SqlSugarRepository<SysTenant> _sysTenantRep;    // 租户表仓储
    private readonly SqlSugarRepository<SysUser> _sysUserRep;
    private readonly SqlSugarRepository<SysAllUser> _sysAllUserRep;
    private readonly SqlSugarRepository<AgentTenant> _agentTenantRep;
    private readonly SqlSugarRepository<SysRole> _sysRoleRep;
    private readonly SqlSugarRepository<SysUserRole> _sysUserRoleRep;
    private readonly SqlSugarRepository<SysUserDataScope> _sysUserDataScopeRep;
    private readonly SqlSugarRepository<SysRoleDataScope> _sysRoleDataScopeRep;
    private readonly IRedisClient _redisClient;
    private readonly ILogger<SysTenantService> _logger;

    private readonly ISysRoleMenuService _sysRoleMenuService;
    private readonly ISysUserRoleService _sysUserRoleService;
    private readonly ISysConfigService _sysConfigService;

    public SysTenantService(
                            SqlSugarRepository<SysTenant> sysTenantRep,
                            SqlSugarRepository<AgentTenant> agentTenantRep,
                            SqlSugarRepository<SysRole> sysRoleRep,
                            SqlSugarRepository<SysUser> sysUserService,
                            SqlSugarRepository<SysAllUser> sysAllUserService,
                            SqlSugarRepository<SysUserRole> sysUserRoleRep,
                            SqlSugarRepository<SysUserDataScope> sysUserDataScopeRep,
                            SqlSugarRepository<SysRoleDataScope> sysRoleDataScopeRep,
                            ILogger<SysTenantService> logger,
                            ISysRoleMenuService sysRoleMenuService,
                            ISysUserRoleService sysUserRoleService,
                             ISysConfigService sysConfigService,
                             IRedisClient redisClient
                            )
    {
        _sysTenantRep = sysTenantRep;
        _agentTenantRep = agentTenantRep;
        _sysRoleRep = sysRoleRep;
        _sysUserRep = sysUserService;
        _sysAllUserRep = sysAllUserService;
        _sysUserRoleRep = sysUserRoleRep;
        _sysUserDataScopeRep = sysUserDataScopeRep;
        _sysRoleDataScopeRep = sysRoleDataScopeRep;
        _sysRoleMenuService = sysRoleMenuService;
        _sysUserRoleService = sysUserRoleService;
        _sysConfigService = sysConfigService;
        _redisClient = redisClient;
        _logger = logger;
    }

    /// <summary>
    /// 分页查询租户
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/sysTenant/page")]
    public async Task<object> QueryTenantPageList([FromQuery] QueryTenantInput input)
    {
        var query = _sysTenantRep.Queryable;
        var loginUser = UserManager.GetLoginUser();

        switch (loginUser.AdminType)
        {
            case AdminType.None:
                query = query.Where(u => u.Id == loginUser.TenantId);
                break;
            case AdminType.Agent:
                query = query.InnerJoin<AgentTenant>((u, o) => o.TenantId == u.Id)
                .Where((u, o) => o.UserId == loginUser.UserId);
                break;
        }

        var tenants = await query
            .WhereIF(input.Type != null, u => u.Type == input.Type)
            .WhereIF(!string.IsNullOrWhiteSpace(input.Name), u => u.Name.Contains(input.Name.Trim()))
            .WhereIF(input.OnlyInventory, u => u.TrainInventory > 0)
            .OrderByDescending(u => u.Id)
            .ToPagedListAsync(input.PageNo, input.PageSize);
        return tenants.XnPagedResult();
    }

    /// <summary>
    /// 增加租户
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/sysTenant/add")]
    public async Task AddTenant(AddTenantInput input)
    {
        var isExist = await _sysTenantRep.AnyAsync(u => u.Name == input.Name || u.Phone == input.Phone || u.Connection == input.Connection);
        if (isExist)
            throw Oops.Bah(ErrorCode.D1300);

        var tenant = input.Adapt<SysTenant>();
        //tenant.TenantType = TenantTypeEnum.COMMON;
        await _sysTenantRep.Ado.BeginTranAsync();

        try
        {
            var newTenant = await _sysTenantRep.InsertReturnEntityAsync(tenant);
            await InitNewTenant(newTenant);
            await _sysTenantRep.Ado.CommitTranAsync();
        }
        catch
        {
            await _sysTenantRep.Ado.RollbackTranAsync();
            throw;
        }
    }

    /// <summary>
    /// 新增租户时，初始化数据
    /// </summary>
    /// <param name="tenant"></param>
    public async Task InitNewTenant(SysTenant tenant)
    {
        //await newTenantClient.Ado.BeginTranAsync();

        try
        {
            if (_sysTenantRep.Context.DbMaintenance.CreateDatabase(tenant.Connection, null) == false)
            {
                throw Oops.Oh("创建数据库{0}失败", tenant.Connection);
            }

            var connStr = App.Configuration.GetConnectionString("DefaultDbString");
            connStr = connStr.Replace(CommonConst.DefaultDbName, tenant.Connection);
            var newTenantClient = SqlSugarFactory.GetNewClient(connStr);
            var typeTable = typeof(SugarTable);

            foreach (var type in App.EffectiveTypes)
            {
                if (type.IsDefined(typeTable, false) && SqlSugarFactory.IsDefaultDb(type.Name) == false)
                {
                    try
                    {
                        newTenantClient.CodeFirst.InitTables(type);
                    }
                    catch (System.Exception e)
                    {
                        throw Oops.Oh("创建表{0}失败 {1} {2}", type.Name, e.Message, e.StackTrace);
                    }
                }
            }

            // 初始化公司（组织结构）
            var newOrg = new SysOrg
            {
                //TenantId = tenant.Id,
                Pid = 0,
                Pids = "[0],",
                Name = tenant.Name,
                Code = "1",
                Contacts = tenant.AdminName,
                Tel = tenant.Phone,
                //CreatedUserId = tenant.CreatedUserId,
                //CreatedUserName = tenant.CreatedUserName
            };

            await newTenantClient.Insertable(newOrg).ExecuteCommandAsync();
        }
        catch
        {
            //await newTenantClient.Ado.RollbackTranAsync(); //注意了，数据可以还原，数据库创建了就无法还原了
            throw;
        }
    }

    /// <summary>
    /// 删除租户
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/sysTenant/delete")]
    public async Task DeleteTenant(DeleteTenantInput input)
    {
        var connection = await _sysTenantRep.Where(o => o.Id == input.Id)
            .Select(o => o.Connection).FirstAsync();

        if (connection.IsNullOrEmpty())
        {
            throw Oops.Bah("不存在此租户");
        }

        await _sysTenantRep.AsUpdateable().Where(o => o.Id == input.Id)
            .SetColumns(o => o.IsDeleted, true).ExecuteCommandAsync();
        _logger.LogWarning("删除租户{0}", connection);
    }

    /// <summary>
    /// 更新租户
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/sysTenant/edit")]
    public async Task UpdateTenant(UpdateTenantInput input)
    {
        var isExist = await _sysTenantRep.Queryable.AnyAsync(u => (u.Name == input.Name || u.Phone == input.Phone) && u.Id != input.Id);
        if (isExist)
            throw Oops.Bah(ErrorCode.D1300);
        var tenant = await _sysTenantRep.SingleAsync(o => o.Id == input.Id);

        if(tenant == null)
        {
            throw Oops.Bah("不存在此租户");
        }

        tenant = input.Adapt(tenant);
        await _sysTenantRep.UpdateAsync(tenant);
    }

    /// <summary>
    /// 获取租户
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/sysTenant/detail")]
    public async Task<SysTenant> GetTenant([FromQuery] DeleteTenantInput input)
    {
        var sysTenant = await _sysTenantRep.Context.Queryable<SysTenant>().FirstAsync(u => u.Id == input.Id);
        if (sysTenant == null)
            throw Oops.Bah(ErrorCode.D1002);
        return sysTenant;
    }

    ///// <summary>
    ///// 授权租户管理员角色菜单
    ///// </summary>
    ///// <param name="input"></param>
    ///// <returns></returns>
    //[HttpPost("/sysTenant/grantMenu")]
    //public async Task GrantMenu(GrantRoleMenuInput input)
    //{
    //    var tenantAdminUser = await GetTenantAdminUser(input.Id);
    //    if (tenantAdminUser == null) return;
    //    var roleIds = await _sysUserRoleService.GetUserRoleIdList(tenantAdminUser.Id);
    //    input.Id = roleIds[0]; // 重置租户管理员角色Id
    //    await _sysRoleMenuService.GrantMenu(input);
    //    //处理该租户下角色的权限
    //    await _sysRoleMenuService.ClearRoleMenuListByTenantId(tenantAdminUser.TenantId.Value, input.Id);
    //}

    ///// <summary>
    ///// 获取租户管理员角色拥有菜单Id集合
    ///// </summary>
    ///// <param name="input"></param>
    ///// <returns></returns>
    //[HttpGet("/sysTenant/ownMenu")]
    //public async Task<List<OwnMenuOutput>> OwnMenu([FromQuery] QueryTenantInput input)
    //{
    //    var tenantAdminUser = await GetTenantAdminUser(input.Id);
    //    if (tenantAdminUser == null)
    //        return new List<OwnMenuOutput>();
    //    var roleIds = await _sysUserRoleService.GetUserRoleIdList(tenantAdminUser.Id);
    //    var tenantAdminRoleId = roleIds[0]; // 租户管理员角色Id

    //    var menuList = await _sysRoleRep.Context.Queryable<SysRoleMenu>().LeftJoin<SysMenu>((t1, t2) => t1.SysMenuId == t2.Id, CommonConst.DefaultDbName + ".sys_menu")
    //        .Where(t1 => t1.SysRoleId == tenantAdminRoleId)
    //        .Select((t1, t2) => new SysMenu { Id = t1.SysMenuId, Application = t2.Application }).ToListAsync();

    //    // 拿出所有应用编码
    //    var appCodeList = menuList.Select(sl => sl.Application).Distinct().ToList();

    //    return appCodeList.Select(appCode => new OwnMenuOutput
    //    {
    //        AppCode = appCode,
    //        MenuIdList = menuList.FindAll(f => f.Application == appCode).Select(sl => sl.Id).ToList()
    //    }).ToList();
    //}

    ///// <summary>
    ///// 重置租户管理员密码
    ///// </summary>
    ///// <param name="input"></param>
    ///// <returns></returns>
    //[HttpPost("/sysTenant/resetPwd")]
    //public async Task ResetUserPwd(QueryTenantInput input)
    //{
    //    var tenantAdminUser = await GetTenantAdminUser(input.Id);
    //    tenantAdminUser.Password = MD5Encryption.Encrypt(await _sysConfigService.GetDefaultPassword());
    //    // 更新密码
    //    await _sysUserRep.AsUpdateable(tenantAdminUser)
    //        .Where(wh => wh.Id.Equals(tenantAdminUser.Id)).IgnoreColumns(ignoreAllNullColumns: true).ExecuteCommandAsync();
    //    await _sysAllUserRep.AsUpdateable().Where(o => o.Id == input.Id).SetColumns(o => new SysAllUser
    //    {
    //        Password = o.Password,
    //    }).ExecuteCommandAsync();
    //}

    /// <summary>
    /// 获取所有租户
    /// </summary>
    /// <returns></returns>
    [HttpGet("/sysTenant/getAll")]
    public async Task<object> GetAll(TenantTypeEnum? type)
    {
        var loginUser = UserManager.GetLoginUser();

        switch (loginUser.AdminType)
        {
            case AdminType.SuperAdmin:
            case AdminType.XwjxUser:
                var lst = await _sysTenantRep.Queryable
                    .WhereIF(type != null, o => o.Type == type)
                    .Select(o => new
                {
                    o.Id,
                    o.Name
                }).ToListAsync();

                return lst;
            case AdminType.Agent:
                var lst2 = await _sysTenantRep.Queryable
                .InnerJoin<AgentTenant>((c, o) => o.TenantId == c.Id)
                .WhereIF(type != null, (c, o) => c.Type == type)
                .Where((c, o) => o.UserId == loginUser.UserId)
                .Select((c, o) => new
                {
                    c.Id,
                    c.Name
                }).ToListAsync();

                return lst2;
            default:
                throw Oops.Bah("你无此权限");
        }
    }

    /// <summary>
    /// 获取代理用户有权限的所有租户
    /// </summary>
    /// <returns></returns>
    [HttpGet("/sysTenant/getAgentAll")]
    public async Task<object> GetAgentAll(long userId)
    {
        var loginUser = UserManager.GetLoginUser();

        switch (loginUser.AdminType)
        {
            case AdminType.SuperAdmin:
                var lst = await _sysTenantRep.Queryable
                .InnerJoin<AgentTenant>((c, o) => o.TenantId == c.Id)
                .Where((c, o) => o.UserId == userId)
                .Select((c, o) => new
                {
                    c.Id,
                    c.Name
                }).ToListAsync();

                return lst;
            default:
                throw Oops.Bah("你无此权限");
        }
    }

    /// <summary>
    /// 设置代理用户有权限的租户
    /// </summary>
    /// <returns></returns>
    [HttpPost("/sysTenant/setAgent")]
    public async Task SetAgent(SetAgentTenantInput input)
    {
        var loginUser = UserManager.GetLoginUser();

        switch (loginUser.AdminType)
        {
            case AdminType.SuperAdmin:
                var type = await _sysUserRep.Where(o => o.Id == input.UserId).Select(o => o.AdminType).FirstAsync();

                if (type != AdminType.Agent)
                {
                    throw Oops.Bah("只能给代理用户设置代理租户");
                }

                var lst = input.TenantIds.Distinct().Select(o => new AgentTenant
                {
                    TenantId = o,
                    UserId = input.UserId
                }).ToList();

                try
                {
                    await _agentTenantRep.Ado.BeginTranAsync();
                    await _agentTenantRep.DeleteAsync(o => o.UserId == input.UserId);
                    await _agentTenantRep.InsertAsync(lst);
                    await _agentTenantRep.Ado.CommitTranAsync();
                }
                catch (Exception e)
                {
                    _logger.LogError(e, "设置代理用户有权限的租户失败 {0}", JSON.Serialize(input));
                    await _agentTenantRep.Ado.RollbackTranAsync();
                    throw Oops.Bah("设置代理用户有权限的租户失败 {0}", e.Message);
                }
                break;
            default:
                throw Oops.Bah("你无此权限");
        }
    }

    ///// <summary>
    ///// 获取租户管理员用户
    ///// </summary>
    ///// <param name="tenantId"></param>
    ///// <returns></returns>
    //private async Task<SysUser> GetTenantAdminUser(long tenantId)
    //{
    //    return await _sysUserRep.Context.Queryable<SysUser>()
    //        .FirstAsync(u => u.AdminType == AdminType.Admin);
    //}
}