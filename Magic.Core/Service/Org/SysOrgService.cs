using FreeRedis;
using Furion;
using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Furion.FriendlyException;
using Magic.Core.Entity;
using Magic.Core.SqlSugar;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace Magic.Core.Service;

/// <summary>
/// 组织机构服务
/// </summary>
[ApiDescriptionSettings(Name = "Org", Order = 148)]
public class SysOrgService : ISysOrgService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<SysOrg> _sysOrgRep;  // 组织机构表仓储 
    private readonly SqlSugarRepository<SysUserDataScope> _sysUserDataScopeRep;  
    private readonly IRedisClient _redisClient;

		public SysOrgService(SqlSugarRepository<SysOrg> sysOrgRep,
                         SqlSugarRepository<SysUserDataScope> sysUserDataScopeRep,
                         IRedisClient redisClient)
    {
        _sysOrgRep = sysOrgRep;
        _sysUserDataScopeRep = sysUserDataScopeRep;
        _redisClient = redisClient;
		}

    /// <summary>
    /// 分页查询组织机构
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/sysOrg/page")]
    public async Task<object> QueryOrgPageList([FromQuery] PageOrgInput input)
    {
        var dataScopeList = GetDataScopeList(await DataFilterExtensions.GetDataScopeIdList(FilterType.Org));
        var orgs = await _sysOrgRep.Context.Queryable<SysOrg>()
                                   .WhereIF(!string.IsNullOrWhiteSpace(input.Name), u => u.Name.Contains(input.Name.Trim()))
                                   .WhereIF(!string.IsNullOrWhiteSpace(input.Id), u => u.Id == long.Parse(input.Id.Trim()))
                                   .WhereIF(!string.IsNullOrWhiteSpace(input.Pid), u => u.Pids.Contains(input.Pid.Trim()) || u.Id == long.Parse(input.Pid.Trim()))
                                   .WhereIF(dataScopeList.Any(), u => dataScopeList.Contains(u.Id)) // 非管理员范围限制
                                   .Where(u => u.Status != CommonStatus.DELETED)
                                   .OrderBy(u => u.Sort)
                                   .Select<OrgOutput>()
                                   .ToPagedListAsync(input.PageNo, input.PageSize);
        return orgs.XnPagedResult();
    }

    /// <summary>
    /// (非管理员)获取当前用户数据范围（机构Id）
    /// </summary>
    /// <param name="dataScopes"></param>
    /// <returns></returns>
    private List<long> GetDataScopeList(List<long> dataScopes)
    {
        var dataScopeList = new List<long>();
        var loginUser = UserManager.GetLoginUser();
        // 只有普通员工需要控制有权限的门店
        if (loginUser.AdminType == AdminType.None)
        {
            if (dataScopes == null || dataScopes.Count < 1)
                return dataScopeList;

            // 此处获取所有的上级节点，用于构造完整树
            dataScopes.ForEach(u =>
            {
                var sysOrg = _sysOrgRep.FirstOrDefault(c => c.Id == u);
                var parentAndChildIdListWithSelf = sysOrg.Pids.TrimEnd(',').Replace("[", "").Replace("]", "")
                                                              .Split(",").Select(u => long.Parse(u)).ToList();
                parentAndChildIdListWithSelf.Add(sysOrg.Id);
                dataScopeList.AddRange(parentAndChildIdListWithSelf);
            });
        }

        return dataScopeList;
    }

    /// <summary>
    /// 获取组织机构列表
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/sysOrg/list")]
    //[AllowAnonymous]
    public async Task<List<SysOrg>> GetOrgList([FromQuery] OrgInput input)
    {
        var dataScopeList = GetDataScopeList(await DataFilterExtensions.GetDataScopeIdList(FilterType.Org));
        var orgs = await _sysOrgRep.Context.Queryable<SysOrg>()
                                   .WhereIF(!string.IsNullOrWhiteSpace(input.Pid), u => u.Pid == long.Parse(input.Pid))
                                   .Where(u => u.Status != CommonStatus.DELETED)
                                   .WhereIF(dataScopeList.Any(), u => dataScopeList.Contains(u.Id)) // 非管理员范围限制
                                   .OrderBy(u => u.Sort)
                                   .ToListAsync();
        return orgs;
    }

    /// <summary>
    /// 增加组织机构
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/sysOrg/add")]
    public async Task AddOrg(AddOrgInput input)
    {
        var isExist = await _sysOrgRep.AnyAsync(u => u.Name == input.Name || u.Code == input.Code);
        if (isExist)
            throw Oops.Bah(ErrorCode.D2002);
        var loginUser = UserManager.GetLoginUser();
        if (loginUser.IsNotAdmin)
        {
            // 如果新增的机构父Id不是0，则进行数据权限校验
            if (input.Pid != "0" && !string.IsNullOrEmpty(input.Pid))
            {
                // 新增组织机构的父机构不在自己的数据范围内
                long.Parse(input.Pid).CheckDataScope(FilterType.Org);
            }
            else
                throw Oops.Bah(ErrorCode.D2006);
        }

        var sysOrg = input.Adapt<SysOrg>();
        await FillPids(sysOrg);

        // 删除与此父机构有关的用户机构缓存
        var pOrg = await _sysOrgRep.Context.Queryable<SysOrg>().Where(u => u.Id == input.Pid.ParseToLong()).FirstAsync();
        if (pOrg != null)
            DeleteUserOrgCache(pOrg.Id, pOrg.Pid);

        var newOrg = await _sysOrgRep.InsertReturnEntityAsync(sysOrg);

        // 当前用户不是超级管理员时，将新增的公司加到用户的数据权限
        if (!loginUser.IsSuperAdmin)
        {
            await _sysUserDataScopeRep.InsertAsync(new SysUserDataScope
            {
                SysUserId = loginUser.UserId,
                SysOrgId = newOrg.Id
            });
        }
    }

    /// <summary>
    /// 删除与此机构、父机构有关的用户机构缓存
    /// </summary>
    /// <param name="orgId"></param>
    /// <param name="orgPid"></param>
    private void DeleteUserOrgCache(long orgId, long orgPid)
    {
        var userOrgList = _sysUserDataScopeRep.Context.Queryable<SysUserDataScope>().Where(u => u.SysOrgId == orgId || u.SysOrgId == orgPid).ToList();
        if (userOrgList != null && userOrgList.Count > 0)
        {
            foreach (var userOrg in userOrgList)
            {
                SqlSugarFilter.DeleteUserOrgCache(userOrg.SysUserId);
            }
        }
    }


    /// <summary>
    /// 填充父Ids字段
    /// </summary>
    /// <param name="sysOrg"></param>
    /// <returns></returns>
    private async Task FillPids(SysOrg sysOrg)
    {
        if (sysOrg.Pid == 0L)
        {
            sysOrg.Pids = "[" + 0 + "],";
        }
        else
        {
            var t = await _sysOrgRep.FirstOrDefaultAsync(u => u.Id == sysOrg.Pid);
            sysOrg.Pids = t.Pids + "[" + t.Id + "],";
        }
    }

    /// <summary>
    /// 删除组织机构
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/sysOrg/delete")]
    public async Task DeleteOrg(DeleteOrgInput input)
    {
        var sysOrg = await _sysOrgRep.FirstOrDefaultAsync(u => u.Id == long.Parse(input.Id));

        // 检测数据范围能不能操作这个机构
        long.Parse(input.Id).CheckDataScope(FilterType.Org);

        // 该机构或下属机构若有员工，则不能删
        var orgIds = await _sysOrgRep.Where(u => u.Pids.Contains(input.Id)).Select(u => u.Id).ToListAsync();
        orgIds.Add(sysOrg.Id);
        var hasUser = await _sysOrgRep.Context.Queryable<SysUser>().AnyAsync(o => orgIds.Contains(o.OrgId.Value) && o.Status == CommonStatus.ENABLE);
        if (hasUser)
            throw Oops.Bah(ErrorCode.D2004);

        // 级联删除子节点
        var childIdList = await GetChildIdListWithSelfById(sysOrg.Id);

        try
        {
            _sysOrgRep.Ado.BeginTran();
         
            // 级联删除该机构及子机构对应的角色-数据范围关联信息
            await _sysOrgRep.Context.Deleteable<SysRoleDataScope>(u => childIdList.Contains(u.SysOrgId)).ExecuteCommandAsync();

            // 级联删除该机构子机构对应的用户-数据范围关联信息
            await _sysOrgRep.Context.Deleteable<SysUserDataScope>(u => childIdList.Contains(u.SysOrgId)).ExecuteCommandAsync();

            await _sysOrgRep.DeleteAsync(u => childIdList.Contains(u.Id));
            _sysOrgRep.Ado.CommitTran();
            
        }
        catch (System.Exception)
        {
            _sysOrgRep.Ado.RollbackTran();
            throw;
        }
        await _redisClient.DeleteKeysByPrefixAsync(CommonConst.CacheAllDataScopePrefix);
        await _redisClient.DeleteKeysByPrefixAsync(CommonConst.CacheUsersDataScopePrefix);

    }

    /// <summary>
    /// 更新组织机构
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/sysOrg/edit")]
    public async Task UpdateOrg(UpdateOrgInput input)
    {
        if (input.Pid != "0" && !string.IsNullOrEmpty(input.Pid))
        {
            var org = await _sysOrgRep.FirstOrDefaultAsync(u => u.Id == long.Parse(input.Pid));
            _ = org ?? throw Oops.Bah(ErrorCode.D2000);
        }
        if (input.Id == input.Pid)
            throw Oops.Bah(ErrorCode.D2001);

        // 如果是编辑，父id不能为自己的子节点
        var childIdListById = await GetChildIdListWithSelfById(long.Parse(input.Id));
        if (childIdListById.Contains(long.Parse(input.Pid)))
            throw Oops.Bah(ErrorCode.D2001);

        var sysOrg = await _sysOrgRep.FirstOrDefaultAsync(u => u.Id == long.Parse(input.Id));

        // 检测数据范围能不能操作这个机构
        sysOrg.Id.CheckDataScope(FilterType.Org);

        var isExist = await _sysOrgRep.AnyAsync(u => (u.Name == input.Name || u.Code == input.Code) && u.Id != sysOrg.Id);
        if (isExist)
            throw Oops.Bah(ErrorCode.D2002);

        try
        {
            _sysOrgRep.Ado.BeginTran();

            // 如果名称有变化，则修改对应员工的机构相关信息
            if (!sysOrg.Name.Equals(input.Name))
            {
                await _sysOrgRep.Context.Updateable<SysUser>().Where(o => o.OrgId == sysOrg.Id).SetColumns(o => new SysUser
                {
                    OrgName = input.Name
                }).ExecuteCommandAsync();
            }
        
            var isChangePid = sysOrg.Pid.ToString() != input.Pid;
            var oldPids=sysOrg.Pids;

            sysOrg = input.Adapt<SysOrg>();
            await FillPids(sysOrg);

            //如果父级菜单有变化，则修改该机构所有子级的pids
            if (isChangePid) 
                await _sysOrgRep.Context.Updateable<SysOrg>().Where(m=>m.Pids.Contains(sysOrg.Id.ToString())).SetColumns(m=> new SysOrg
                {
                    Pids = m.Pids.Replace(oldPids,sysOrg.Pids)
                }).ExecuteCommandAsync();

            await _sysOrgRep.AsUpdateable(sysOrg).IgnoreColumns(ignoreAllNullColumns: true).ExecuteCommandAsync();
            
            _sysOrgRep.Ado.CommitTran();
           
        }
        catch (System.Exception)
        {
            _sysOrgRep.Ado.RollbackTran();
            throw;
        }

        await _redisClient.DeleteKeysByPrefixAsync(CommonConst.CacheUsersDataScopePrefix);
    }

    /// <summary>
    /// 获取组织机构信息
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/sysOrg/detail")]
    public async Task<SysOrg> GetOrg([FromQuery] QueryOrgInput input)
    {
        return await _sysOrgRep.FirstOrDefaultAsync(u => u.Id == long.Parse(input.Id));
    }

    /// <summary>
    /// 根据节点Id获取所有子节点Id集合，包含自己
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [NonAction]
    public async Task<List<long>> GetChildIdListWithSelfById(long id)
    {
        var childIdList = await _sysOrgRep
            .Where(u => u.Pids.Contains(id.ToString()))
            .Select(u => u.Id)
            .ToListAsync();
        childIdList.Add(id);
        return childIdList;
    }

    /// <summary>
    /// 获取组织机构树       
    /// </summary>
    /// <returns></returns>
    [HttpGet("/sysOrg/tree")]
    //[AllowAnonymous]
    public async Task<dynamic> GetOrgTree()
    {
        var dataScopeList = new List<long>();
        var loginUser = UserManager.GetLoginUser();
        if (loginUser.IsNotAdmin)
        {
            var dataScopes = await DataFilterExtensions.GetDataScopeIdList(FilterType.Org);
            if (dataScopes == null || dataScopes.Count < 1)
                return dataScopeList;
            dataScopeList = GetDataScopeList(dataScopes);
        }
        var orgs = await _sysOrgRep.Where(dataScopeList.Any(), u => dataScopeList.Contains(u.Id))
                                                    .Where(u => u.Status == (int)CommonStatus.ENABLE).OrderBy(u => u.Sort)
                                                    .Select(u => new OrgTreeNode
                                                    {
                                                        Id = u.Id,
                                                        ParentId = u.Pid,
                                                        Title = u.Name,
                                                        Value = u.Id.ToString(),
                                                        Weight = u.Sort
                                                    }).ToListAsync();

        return new TreeBuildUtil<OrgTreeNode>().DoTreeBuild(orgs);
    }

    /// <summary>
    /// 根据数据范围类型获取当前用户的数据范围（机构Id）集合
    /// </summary>
    /// <param name="dataScopeType"></param>
    /// <param name="orgId"></param>
    /// <returns></returns>
    [NonAction]
    public async Task<List<long>> GetDataScopeListByDataScopeType(int dataScopeType, long orgId)
    {
        var orgIdList = new List<long>();
        if (orgId < 0)
            return orgIdList;

        // 如果是范围类型是全部数据，则获取当前所有的组织架构Id
        switch (dataScopeType)
        {
            case (int)DataScopeType.ALL:
                {
                    orgIdList = await _sysOrgRep.Where(u => u.Status == (int)CommonStatus.ENABLE).Select(u => u.Id).ToListAsync();
                    break;
                }
            // 如果范围类型是本部门及以下部门，则查询本节点和子节点集合，包含本节点
            case (int)DataScopeType.DEPT_WITH_CHILD:
                orgIdList = await GetChildIdListWithSelfById(orgId);
                break;
            // 如果数据范围是本部门，不含子节点，则直接返回本部门
            case (int)DataScopeType.DEPT:
                orgIdList.Add(orgId);
                break;
        }
        return orgIdList;
    }

    /// <summary>
    /// 获取所有的机构组织Id集合
    /// </summary>
    /// <returns></returns>
    [NonAction]
    public async Task<List<long>> GetAllDataScopeIdList()
    {
        return await _sysOrgRep.Context.Queryable<SysOrg>().Select(u => u.Id).ToListAsync();
    }
	}
