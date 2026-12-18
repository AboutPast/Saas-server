using FreeRedis;
using Furion;
using Furion.DataEncryption;
using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Furion.FriendlyException;
using Magic.Core.Entity;
using Magic.Core.SqlSugar;
using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MiniExcelLibs;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Yitter.IdGenerator;
using static Magic.Core.Util.CommonUtil;

namespace Magic.Core.Service;

/// <summary>
/// 用户服务
/// </summary>
[ApiDescriptionSettings(Name = "User", Order = 150)]
public class SysUserService : ISysUserService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<SysUser> _sysUserRep;  // 用户表仓储 
    private readonly SqlSugarRepository<SysAllUser> _sysAllUserRep;  // 用户表仓储 
    private readonly SqlSugarRepository<SysUserExamType> _sysUserExamTypeRep;
    private readonly SqlSugarRepository<SysUserTeachCourse> _sysUserTeachCourseRep;
    private readonly SqlSugarRepository<SysOrg> _sysOrgRep;
    private readonly SysDictTypeService _sysDictTypeService;
    private readonly SqlSugarRepository<SysOauthUser> _sysOauthUserRep;

    private readonly ISysCacheService _sysCacheService;
    private readonly ISysConfigService _sysConfigService;
    private readonly ISysUserDataScopeService _sysUserDataScopeService;
    private readonly ISysUserRoleService _sysUserRoleService;
    private readonly ISysOrgService _sysOrgService;
    private readonly IRedisClient _redisClient;

    public SysUserService(SqlSugarRepository<SysUser> sysUserRep,
                          SqlSugarRepository<SysUserExamType> sysUserExamTypeRep,
                          SqlSugarRepository<SysAllUser> sysAllUserRep,
                          SqlSugarRepository<SysUserTeachCourse> sysUserTeachCourseRep,
                          ISysCacheService sysCacheService,
                          ISysUserDataScopeService sysUserDataScopeService,
                          ISysUserRoleService sysUserRoleService,
                          ISysConfigService sysConfigService,
                          SqlSugarRepository<SysOrg> sysOrgRep,
                          SysDictTypeService sysDictTypeService,
                          SqlSugarRepository<SysOauthUser> sysOauthUserRep,
                          IRedisClient redisClient,
                          ISysOrgService sysOrgService)
    {
        _sysUserRep = sysUserRep;
        _sysAllUserRep = sysAllUserRep;
        _sysUserExamTypeRep = sysUserExamTypeRep;
        _sysUserTeachCourseRep = sysUserTeachCourseRep;
        _sysCacheService = sysCacheService;
        _sysUserDataScopeService = sysUserDataScopeService;
        _sysUserRoleService = sysUserRoleService;
        _sysConfigService = sysConfigService;
        _sysOrgRep = sysOrgRep;
        _sysDictTypeService = sysDictTypeService;
        _sysOauthUserRep = sysOauthUserRep;
        _sysOrgService = sysOrgService;
        _redisClient = redisClient;
    }

    /// <summary>
    /// 分页查询用户
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/sysUser/page")]
    public async Task<object> QueryUserPageList([FromQuery] UserInput input)
    {
        List<long> orgList = null;
        var loginUser = UserManager.GetLoginUser();

        if (input.OrgId == 0 && loginUser.IsNotAdmin)
        {
            orgList = await GetUserDataScopeIdList(loginUser.UserId);
        }
        
        var searchValue = input.SearchValue;
        var pid = input.OrgId;
        var users = await _sysUserRep.Context.Queryable<SysUser, SysOrg>((u, o) => new JoinQueryInfos(
              JoinType.Inner, u.OrgId == o.Id
              ))
            .WhereIF(orgList != null, (u, o) => orgList.Contains(u.OrgId.Value))
            .WhereIF(!string.IsNullOrWhiteSpace(searchValue), (u, o) => u.Account.Contains(input.SearchValue.Trim()) ||
                                                                        u.Name.Contains(input.SearchValue.Trim()) ||
                                                                        u.Phone.Contains(input.SearchValue.Trim()))
            .WhereIF(input.OrgId > 0, (u, o) => u.OrgId == input.OrgId ||
                                                                    o.Pids.Contains(input.OrgId.ToString()))
            .WhereIF(Enum.IsDefined(typeof(CommonStatus), input.SearchStatus), (u, o) => u.Status == input.SearchStatus)
            .WhereIF(input.IsCoach, u => u.IsCoach == input.IsCoach)
            .Where((u, o) => u.AdminType != AdminType.SuperAdmin)
            .ToDataFilter("u", "CreatedUserId", FilterType.User)
            .ToPagedListAsync(input.PageNo, input.PageSize);

        //var empInfos = await _sysEmpService.GetEmpInfo(users.Items.Select(m => m.Id).ToList());
        //foreach (var user in users.Items)
        //{
        //    user.SysEmpInfo = empInfos.FirstOrDefault(m => m.Id == user.Id);
        //}

        //foreach (var user in users.Items)
        //{
        //    user.SysEmpInfo = await _sysEmpService.GetEmpInfo(long.Parse(user.Id));
        //}
        return users.XnPagedResult();
    }

    /// <summary>
    /// 增加用户       
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/sysUser/add")]
    public async Task AddUser(AddUserInput input)
    {
        // 数据范围检查
        await CheckDataScope(input.OrgId);

        if (input.IsCoach)
        {
            if (input.ExamTypes == null) throw Oops.Bah("【准教车型】不能为空，请补充教练信息");
            if (input.TeachCourses == null) throw Oops.Bah("【准教课程】不能为空，请补充教练信息");
        }

        var isExist = await _sysUserRep.AnyAsync(u => u.Account == input.Account && u.IsDeleted == false);
        if (isExist) throw Oops.Bah(ErrorCode.D1003);
        var loginUser = UserManager.GetLoginUser();

        if (loginUser.TenantId == CommonConst.TenantIdXwjx)
        {
            input.AdminType = AdminType.XwjxUser;//星唯驾训新增用户写死是驾训用户
        }

        var user = input.Adapt<SysUser>();
        user.Password = MD5Encryption.Encrypt(input.Password);
        if (string.IsNullOrEmpty(user.Name))
            user.Name = user.Account;
        if (string.IsNullOrEmpty(user.NickName))
            user.NickName = user.Account;
        user.Phone = user.Account;//账号和手机合并
        try
        {
            _sysUserRep.Ado.BeginTran();
            _sysAllUserRep.Ado.BeginTran();
            var newUser = await _sysUserRep.InsertReturnEntityAsync(user);
            var allUser = newUser.Adapt<SysAllUser>();
            await _sysAllUserRep.InsertAsync(allUser);
            #region 增加教练相关信息
            if (input.IsCoach)
            {
                var examtypes = new List<SysUserExamType>();
                foreach (var item in input.ExamTypes)
                {
                    examtypes.Add(new SysUserExamType() { ExamType = item, UserId = newUser.Id });
                }
                await _sysUserRep.Context.Insertable<SysUserExamType>(examtypes).ExecuteCommandAsync();
                var teachCourses = new List<SysUserTeachCourse>();
                foreach (var item in input.TeachCourses)
                {
                    teachCourses.Add(new SysUserTeachCourse() { TeachCourse = item, UserId = newUser.Id });
                }
                await _sysUserRep.Context.Insertable<SysUserTeachCourse>(teachCourses).ExecuteCommandAsync();
            }
            #endregion
            // 授权用户角色
            var grantUserRole = input.Adapt<UpdateUserInput>();
            grantUserRole.Id = newUser.Id;
            await GrantUserRoleMethod(grantUserRole);
            //授权用户数据范围
            await GrantUserDataMethod(grantUserRole);
            _sysUserRep.Ado.CommitTran();
            _sysAllUserRep.Ado.CommitTran();
            await _redisClient.DeleteKeysByPrefixAsync(CommonConst.CacheUsersDataScopePrefix);
        }
        catch (Exception)
        {
            _sysUserRep.Ado.RollbackTran();
            _sysAllUserRep.Ado.RollbackTran();
            throw;
        }
    }

    /// <summary>
    /// 删除用户
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/sysUser/delete")]
    public async Task DeleteUser(DeleteUserInput input)
    {
        var user = await _sysUserRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        if (user.AdminType != AdminType.None)
            throw Oops.Bah(ErrorCode.D1014);
        var loginUser = UserManager.GetLoginUser();

        if (user.Account == loginUser.Account)
        {
            throw Oops.Bah(ErrorCode.D1001);
        }

        // 数据范围检查
        CheckDataScopeByUserId(input.Id);

        try
        {
            _sysUserRep.Ado.BeginTran();
            _sysAllUserRep.Ado.BeginTran();
            // 直接删除用户
            await _sysOauthUserRep.DeleteAsync(input.Id);
            await _sysAllUserRep.DeleteAsync(input.Id);

            // 删除员工及附属机构职位信息
            //await _sysEmpService.DeleteEmpInfoByUserId(user.Id);

            //删除该用户对应的用户-角色表关联信息
            await _sysUserRoleService.DeleteUserRoleListByUserId(user.Id);

            //删除该用户对应的用户-数据范围表关联信息
            await _sysUserDataScopeService.DeleteUserDataScopeListByUserId(user.Id);
            _sysUserRep.Ado.CommitTran();
            _sysAllUserRep.Ado.CommitTran();
            await _redisClient.DeleteKeysByPrefixAsync(CommonConst.CacheUsersDataScopePrefix);
        }
        catch (Exception)
        {
            _sysUserRep.Ado.RollbackTran();
            _sysAllUserRep.Ado.RollbackTran();
            throw;
        }
    }

    /// <summary>
    /// 更新用户
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/sysUser/edit")]
    public async Task UpdateUser(UpdateUserInput input)
    {
        // 数据范围检查
        await CheckDataScopeByUserId(input.Id);

        // 排除自己并且判断与其他是否相同
        var isExist = await _sysUserRep.AnyAsync(u => u.Account == input.Account && u.Id != input.Id && u.IsDeleted == false);
        if (isExist) throw Oops.Bah(ErrorCode.D1003);

        var user = input.Adapt<SysUser>();
        user.Phone = user.Account;//账号和手机合并
        try
        {
            _sysUserRep.Ado.BeginTran();
            await _sysUserRep.AsUpdateable(user).IgnoreColumns(it => new { it.Password, it.Status, it.AdminType }).IgnoreColumns(ignoreAllNullColumns: true).ExecuteCommandAsync();
            var allUser = user.Adapt<SysAllUser>();
            await _sysAllUserRep.AsUpdateable(allUser).IgnoreColumns(it => new { it.Password, it.Status, it.AdminType }).IgnoreColumns(ignoreAllNullColumns: true).ExecuteCommandAsync();
            #region 增加教练相关信息
            if (input.IsCoach)
            {
                if (input.ExamTypes == null) throw Oops.Bah("【准教车型】不能为空，请补充教练信息");
                if (input.TeachCourses == null) throw Oops.Bah("【准教课程】不能为空，请补充教练信息");
                var examtypes = new List<SysUserExamType>();
                foreach (var item in input.ExamTypes)
                {
                    examtypes.Add(new SysUserExamType() { ExamType = item, UserId = input.Id });
                }
                await _sysUserExamTypeRep.Context.Deleteable<SysUserExamType>(r => r.UserId == input.Id).ExecuteCommandAsync();
                await _sysUserRep.Context.Insertable<SysUserExamType>(examtypes).ExecuteCommandAsync();
                var teachCourses = new List<SysUserTeachCourse>();
                foreach (var item in input.TeachCourses)
                {
                    teachCourses.Add(new SysUserTeachCourse() { TeachCourse = item, UserId = input.Id });
                }
                await _sysUserTeachCourseRep.Context.Deleteable<SysUserTeachCourse>(r => r.UserId == input.Id).ExecuteCommandAsync();
                await _sysUserRep.Context.Insertable<SysUserTeachCourse>(teachCourses).ExecuteCommandAsync();
            }
            #endregion

            #region 修改电话，删除小程序的认证
            var phone = await _sysUserRep.Context.Queryable<SysUser>().Where(u => u.Id == input.Id).Select(u => u.Phone).FirstAsync();
            if (phone != input.Phone)
            {
                var oauthUser = await _sysOauthUserRep.Context.Queryable<SysOauthUser>().Where(u => u.UserId == input.Id && u.Phone == phone).FirstAsync();
                if (oauthUser != null)
                {
                    oauthUser.IsDeleted = true;
                    await _sysOauthUserRep.UpdateAsync(oauthUser);
                }
            } 
            #endregion

            // 授权用户角色
            var grantUserRole = input.Adapt<UpdateUserInput>();
            await GrantUserRoleMethod(grantUserRole);
            //授权用户数据范围
            await GrantUserDataMethod(grantUserRole);
            _sysUserRep.Ado.CommitTran();
            await _redisClient.DeleteKeysByPrefixAsync(CommonConst.CacheUsersDataScopePrefix);
            // 删除用户机构缓存
            SqlSugarFilter.DeleteUserOrgCache(input.Id);
        }
        catch (Exception)
        {
            _sysUserRep.Ado.RollbackTran();
            throw;
        }
    }

    /// <summary>
    /// 查看用户
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/sysUser/detail")]
    public async Task<dynamic> GetUser([FromQuery] QueryUserInput input)
    {
        var user = await _sysUserRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        var userOwnRole = await _sysUserRoleService.GetUserRoleIdList(input.Id);
        var userOwnData = await _sysUserDataScopeService.GetUserDataScopeIdList(input.Id);
        var userDto = user.Adapt<UserOutput>();
        if (userDto != null)
        {
            //userDto.SysEmpInfo = await _sysEmpService.GetEmpInfo(user.Id);
            #region 教学科目与教学车型
            var t = _sysUserTeachCourseRep.Context.Queryable<SysUserTeachCourse>().Where(r => r.UserId == input.Id).Select(r => new
            {
                teachCourses = SqlFunc.Subqueryable<SysUserTeachCourse>()
                                   .Where(r => r.UserId == input.Id)
                                   .SelectStringJoin(r => r.TeachCourse, ",")
            }).First();
            if (t != null) userDto.TeachCourses = t.teachCourses.Split(',');
            var ex = _sysUserExamTypeRep.Context.Queryable<SysUserExamType>().Where(r => r.UserId == input.Id).Select(r => new
            {
                examType = SqlFunc.Subqueryable<SysUserExamType>()
                                   .Where(r => r.UserId == input.Id)
                                   .SelectStringJoin(r => r.ExamType, ",")
            }).First();
            if (ex != null) userDto.ExamTypes = ex.examType.Split(',');
            #endregion
        }
        QueryUserOutput userOutput = new QueryUserOutput()
        {
            UserOutput = userDto,
            UserOwnData = userOwnData,
            UserOwnRole = userOwnRole,
        };
        return userOutput;
    }

    /// <summary>
    /// 修改用户状态
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/sysUser/changeStatus")]
    public async Task ChangeUserStatus(UpdateUserInput input)
    {
        var user = await _sysUserRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        if (user.AdminType == AdminType.SuperAdmin)
            throw Oops.Bah(ErrorCode.D1015);

        if (!Enum.IsDefined(typeof(CommonStatus), input.Status))
            throw Oops.Bah(ErrorCode.D3005);
        user.Status = input.Status;
        await _sysUserRep.AsUpdateable(user).ExecuteCommandAsync();

        if (input.Status != CommonStatus.ENABLE)
        {
            await _sysAllUserRep.DeleteAsync(input.Id);
        }
    }

    /// <summary>
    /// 授权用户角色
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/sysUser/grantRole")]
    public async Task GrantUserRole(UpdateUserInput input)
    {
        await GrantUserRoleMethod(input);
    }

    private async Task GrantUserRoleMethod(UpdateUserInput input)
    {
        // 数据范围检查
        CheckDataScopeByUserId(input.Id);
        await _sysUserRoleService.GrantRole(input);
        //清除该用户的菜单与权限缓存
        await _redisClient.DeleteKeysByPrefixAsync(CommonConst.CacheMenuKey(input.Id, string.Empty));
        await _redisClient.DelAsync(CommonConst.CachePermissionKey(input.Id));
    }

    /// <summary>
    /// 授权用户数据范围
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/sysUser/grantData")]
    public async Task GrantUserData(UpdateUserInput input)
    {
        await GrantUserDataMethod(input);
    }

    private async Task GrantUserDataMethod(UpdateUserInput input)
    {
        // 清除缓存
/*        await _sysCacheService.DelAsync(CommonConst.CACHE_KEY_MAXDATASCOPE + $"{input.Id}");
        await _sysCacheService.DelAsync(CommonConst.CACHE_KEY_USERSDATASCOPE + $"{input.Id}");*/

        // 数据范围检查
        CheckDataScopeByUserId(input.Id);
        await _sysUserDataScopeService.GrantData(input);
/*        await _redisClient.DeleteKeysByPrefixAsync(CommonConst.CACHE_KEY_USERSDATASCOPE);
        await _redisClient.DeleteKeysByPrefixAsync(CommonConst.CACHE_KEY_MAXDATASCOPE);
        await _redisClient.DeleteKeysByPrefixAsync(CommonConst.CACHE_KEY_OrgList);*/
    }

    ///// <summary>
    ///// 更新用户信息
    ///// </summary>
    ///// <param name="input"></param>
    ///// <returns></returns>
    //[HttpPost("/sysUser/updateInfo")]
    //public async Task UpdateUserInfo(UpdateUserInput input)
    //{
    //    var user = input.Adapt<SysUser>();
    //    await _sysUserRep.AsUpdateable(user)
    //        .IgnoreColumns(ignoreAllNullColumns: true)
    //        .IgnoreColumns(it => new { it.AdminType, it.LastLoginTime })
    //        .ExecuteCommandAsync();
    //    await _redisClient.DeleteKeysByPrefixAsync(CommonConst.CacheUsersDataScopePrefix);
    //}

    /// <summary>
    /// 修改用户密码
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/sysUser/updatePwd")]
    public async Task UpdateUserPwd(ChangePasswordUserInput input)
    {
        var user = await _sysUserRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        if (MD5Encryption.Encrypt(input.Password) != user.Password)
            throw Oops.Bah(ErrorCode.D1004);
        user.Password = MD5Encryption.Encrypt(input.NewPassword);
        await _sysUserRep.AsUpdateable(user).IgnoreColumns(ignoreAllNullColumns: true).ExecuteCommandAsync();
        await _sysAllUserRep.AsUpdateable().Where(o => o.Id == user.Id).SetColumns(o => new SysAllUser
        {
            Password = o.Password,
        }).ExecuteCommandAsync();
    }

    /// <summary>
    /// 获取用户拥有角色
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/sysUser/ownRole")]
    public async Task<dynamic> GetUserOwnRole([FromQuery] QueryUserInput input)
    {
        return await _sysUserRoleService.GetUserRoleIdList(input.Id);
    }

    /// <summary>
    /// 获取用户拥有数据
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/sysUser/ownData")]
    public async Task<dynamic> GetUserOwnData([FromQuery] QueryUserInput input)
    {
        return await _sysUserDataScopeService.GetUserDataScopeIdList(input.Id);
    }

    /// <summary>
    /// 重置用户密码
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/sysUser/resetPwd")]
    public async Task ResetUserPwd(QueryUserInput input)
    {
        var user = await _sysUserRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        user.Password = MD5Encryption.Encrypt(await _sysConfigService.GetDefaultPassword());
        await _sysUserRep.AsUpdateable(user).IgnoreColumns(it => new { it.AdminType }).IgnoreColumns(ignoreAllNullColumns: true).ExecuteCommandAsync();
        await _sysAllUserRep.AsUpdateable().Where(o => o.Id == user.Id).SetColumns(o => new SysAllUser
        {
            Password = o.Password,
        }).ExecuteCommandAsync();
    }

    /// <summary>
    /// 修改用户头像
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/sysUser/updateAvatar")]
    public async Task UpdateAvatar(UploadAvatarInput input)
    {
        var user = await _sysUserRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        user.Avatar = input.Avatar.ToString();
        await _sysUserRep.AsUpdateable(user).IgnoreColumns(it => new { it.AdminType }).IgnoreColumns(ignoreAllNullColumns: true).ExecuteCommandAsync();
    }

    /// <summary>
    /// 获取用户选择器
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/sysUser/selector")]
    public async Task<dynamic> GetUserSelector([FromQuery] UserInput input)
    {
        return await _sysUserRep.Context.Queryable<SysUser>()
                               .WhereIF(!string.IsNullOrWhiteSpace(input.Name), u => (u.Name.Contains(input.Name.Trim())))
                               .Where(u => u.Status != CommonStatus.DELETED)
                               .Where(u => u.AdminType != AdminType.SuperAdmin)
                               .Select(u => new
                               {
                                   u.Id,
                                   u.Name
                               }).ToListAsync();
    }

    /// <summary>
    /// 用户导出
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/sysUser/export")]
    public async Task<IActionResult> ExportUser([FromQuery] UserInput input)
    {
        var teachCourseDict = _sysDictTypeService.GetDictDataList(CommonConst.DICT_TEACHCOURSE);
        var examTypeDict = _sysDictTypeService.GetDictDataList(CommonConst.DICT_EXAMTYPE);
        //这里如果报错看下AdminType的值 不能是0，必须是在枚举值内的
        var users = await _sysUserRep.Context.Queryable<SysUser>()
            .Includes(r => r.SysUserExamTypes)
            .Includes(r => r.SysUserTeachCourses)
            .Where(r => !r.IsDeleted && r.AdminType == AdminType.None)
            .WhereIF(Enum.IsDefined(typeof(CommonStatus), input.SearchStatus), (r) => r.Status == input.SearchStatus)
            .WhereIF(!string.IsNullOrEmpty(input.SearchValue), r => r.Name.Contains(input.SearchValue) || r.Phone.Contains(input.SearchValue) || r.CardId.Contains(input.SearchValue))
            .ToListAsync();

        if (!users.Any())
            throw Oops.Bah("没有数据");
        foreach (var user in users)
        {
            user.IsCoachDescript = user.IsCoach ? "是" : "否";
            user.TeachCourses = user.SysUserTeachCourses != null ? string.Join(",", user.SysUserTeachCourses.Select(r => teachCourseDict.FirstOrDefault(u => u.Code == r.TeachCourse)?.Value)) : null;
            user.ExamTypes = user.SysUserExamTypes != null ? string.Join(",", user.SysUserExamTypes.Select(r => examTypeDict.FirstOrDefault(u => u.Code == r.ExamType)?.Value)) : null;
        }
        var memoryStream = new MemoryStream();
        memoryStream.SaveAs(users);
        memoryStream.Seek(0, SeekOrigin.Begin);
        return await Task.FromResult(new FileStreamResult(memoryStream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
        {
            FileDownloadName = "用户.xlsx"
        });
    }

    /// <summary>
    /// 用户导入
    /// </summary>
    /// <param name="file"></param>
    /// <returns></returns>
    [HttpPost("/sysUser/import")]
    public async Task ImportUser(IFormFile file)
    {
        var examTypeDict = _sysDictTypeService.GetDictDataList(CommonConst.DICT_EXAMTYPE);
        var teachCourseDict = _sysDictTypeService.GetDictDataList(CommonConst.DICT_TEACHCOURSE);
        var path = Path.Combine(Path.GetTempPath(), $"{YitIdHelper.NextId()}.xlsx");
        using (var stream = File.Create(path))
        {
            await file.CopyToAsync(stream);
        }

        var rows = MiniExcel.Query<SysUser>(path).ToList(); // 解析

        // 导入数据特殊处理
        for (int i = 0; i < rows.Count; i++)
        {
            rows[i].AdminType = AdminType.None;//只能导入普通用户
            rows[i].Phone = rows[i].Account;//手机号和账号合并
            rows[i].Password = MD5Encryption.Encrypt(await _sysConfigService.GetDefaultPassword());
            rows[i].IsCoach = rows[i].IsCoachDescript == "是" || rows[i].IsCoachDescript.ToLower() == "true";
            if (!string.IsNullOrEmpty(rows[i].OrgName))
            {
                var org = _sysOrgRep.FirstOrDefault(r => r.Name == rows[i].OrgName);
                if (org == null)
                {
                    throw Oops.Bah($"第{i + 2}行记录错误，不存在门店名【{rows[i].OrgName}】");
                }
                rows[i].OrgId = org.Id;
                #region 处理教练逻辑
                if (rows[i].IsCoach)
                {
                    if (string.IsNullOrEmpty(rows[i].ExamTypes))
                    {
                        throw Oops.Bah($"第{i + 2}行记录错误，教练的教学车型不能为空。");
                    }
                    if (string.IsNullOrEmpty(rows[i].TeachCourses))
                    {
                        throw Oops.Bah($"第{i + 2}行记录错误，教练的教学科目不能为空。");
                    }
                    string[] examTyps = rows[i].ExamTypes.Split(",");
                    var userExamtypeList = new List<SysUserExamType>();
                    var userTeachCourseList = new List<SysUserTeachCourse>();
                    foreach (var item in examTyps)
                    {
                        userExamtypeList.Add(new SysUserExamType() { Id = 0, UserId = 0, ExamType = examTypeDict.FirstOrDefault(u => u.Value == item)?.Value });
                    }
                    rows[i].SysUserExamTypes = userExamtypeList;
                    string[] teachCourses = rows[i].TeachCourses.Split(",");
                    foreach (var item in teachCourses)
                    {
                        userTeachCourseList.Add(new SysUserTeachCourse() { Id = 0, UserId = 0, TeachCourse = teachCourseDict.FirstOrDefault(u => u.Value == item)?.Code });
                    }
                    rows[i].SysUserTeachCourses = userTeachCourseList;
                }
                #endregion

            }
        }

        var x = _sysUserRep.Context.Storageable(rows)
      .WhereColumns(it => it.Account)//指定非主键为条件（这一列数据库要唯一，多个new {it.id,it.name}）
      .ToStorage();
        //_sysUserRep.Context.DeleteNav(rows).Include(r => r.SysUserTeachCourses).Include(r => r.SysUserExamTypes);
        x.AsInsertable.ExecuteCommand();
        //重点看这一行更新要过滤掉实体主键 
        x.AsUpdateable.IgnoreColumns(z => z.Id).IgnoreColumns(z => z.Password).IgnoreColumns(ignoreAllNullColumns: true).ExecuteCommand();


        for (int i = 0; i < rows.Count; i++)
        {
            var user = await _sysUserRep.FirstOrDefaultAsync(r => r.Account == rows[i].Account);
            await _sysUserTeachCourseRep.Context.Deleteable<SysUserTeachCourse>(r => r.UserId == user.Id).ExecuteCommandAsync();
            await _sysUserExamTypeRep.Context.Deleteable<SysUserExamType>(r => r.UserId == user.Id).ExecuteCommandAsync();
            if (rows[i].IsCoach)
            {
                #region 教学科目与教学车型
                var examtypes = new List<SysUserExamType>();
                var sysuserExamTypes = rows[i].SysUserExamTypes.Distinct().ToList();
                foreach (var item in sysuserExamTypes)
                {
                    if (item.ExamType != null)
                    {
                        examtypes.Add(new SysUserExamType() { ExamType = item.ExamType, UserId = user.Id });
                    }
                }
                await _sysUserRep.Context.Insertable<SysUserExamType>(examtypes).ExecuteCommandAsync();
                var teachCourses = new List<SysUserTeachCourse>();
                var sysUserTeachCourse = rows[i].SysUserTeachCourses.Distinct().ToList();
                foreach (var item in sysUserTeachCourse)
                {
                    if (item.TeachCourse != null)
                    {
                        teachCourses.Add(new SysUserTeachCourse() { TeachCourse = item.TeachCourse, UserId = user.Id });
                    }
                }
                await _sysUserRep.Context.Insertable<SysUserTeachCourse>(teachCourses).ExecuteCommandAsync();
                #endregion
            }
        }
    }

    /// <summary>
    /// 根据用户Id获取用户
    /// </summary>
    /// <param name="userId"></param>
    /// <returns></returns>       
    [NonAction]
    public async Task<dynamic> GetUserById(long userId)
    {
        return await _sysUserRep.FirstOrDefaultAsync(u => u.Id == userId);
    }

    /// <summary>
    /// 将OAuth账号转换成账号
    /// </summary>
    /// <param name="authUser"></param>
    /// <param name="sysUser"></param>
    /// <returns></returns>
    [NonAction]
    public async Task SaveAuthUserToUser(AuthUserInput authUser, UserInput sysUser)
    {
        var user = sysUser.Adapt<SysUser>();
        user.AdminType = AdminType.None; // 非管理员

        // oauth账号与系统账号判断
        var isExist = await _sysUserRep.AnyAsync(u => u.Account == authUser.Username);
        user.Account = isExist ? authUser.Username + DateTime.Now.Ticks : authUser.Username;
        user.Name = user.NickName = authUser.Nickname;
        user.Email = authUser.Email;
        user.Sex = authUser.Gender.GetDescription();
        await _sysUserRep.InsertAsync(user);
    }

    /// <summary>
    /// 获取用户数据范围（机构Id集合）并缓存
    /// </summary>
    /// <param name="userId"></param>
    /// <returns></returns>       
    [NonAction]
    public async Task<List<long>> GetUserDataScopeIdList(long userId = 0)
    {
        var loginUser = UserManager.GetLoginUser();
        if (!loginUser.IsNotAdmin)
        {
            return new List<long>(); //管理员有所有门店权限
        }

        userId = userId <= 0 ? loginUser.UserId : userId;
        var dataScopes = await _sysCacheService.GetUserAllDataScope(userId); // 先从缓存里面读取

        if (dataScopes == null || dataScopes.Count < 1)
        {
            var orgId = loginUser.OrgId;

            if (orgId > 0)
            {
                // 获取该用户对应的数据范围集合
                var userDataScopeIdListForUser = await _sysUserDataScopeService.GetUserDataScopeIdList(userId);
                // 获取该用户的角色对应的数据范围集合
                var userDataScopeIdListForRole = await _sysUserRoleService.GetUserRoleDataScopeIdList(userId, loginUser.OrgId);
                dataScopes = userDataScopeIdListForUser.Concat(userDataScopeIdListForRole).Distinct().ToList(); // 并集
            }

            await _sysCacheService.SetUserAllDataScope(userId, dataScopes); // 缓存结果
        }

        return dataScopes;
    }

    /// <summary>
    /// 检查普通用户数据范围
    /// </summary>
    /// <param name="orgId"></param>
    /// <returns></returns>
    [NonAction]
    public async Task CheckDataScope(long orgId)
    {
        var loginUser = UserManager.GetLoginUser();
        // 如果当前用户不是超级管理员，则进行数据范围校验
        if (loginUser.IsNotAdmin)
        {
            var dataScopes = await GetUserDataScopeIdList(loginUser.UserId);
            if (dataScopes == null || orgId <= 0 || !dataScopes.Contains(orgId))
                throw Oops.Bah(ErrorCode.D1013);
        }
    }

    /// <summary>
    /// 获取子机构用户
    /// </summary>
    /// <param name="orgIds"></param>
    /// <returns></returns>
    [NonAction]
    public async Task<List<SysUser>> HasOrgEmp(List<long> orgIds)
    {
        return await _sysUserRep.Where(u => orgIds.Contains((long)u.OrgId)).ToListAsync();
    }

    /// <summary>
    /// 获取用户数据范围（用户Id集合）
    /// </summary>
    /// <returns></returns>
    [NonAction]
    public async Task<List<long>> GetDataScopeIdUserList(long userId = 0)
    {
        var loginUser = UserManager.GetLoginUser();
        userId = userId <= 0 ? loginUser.UserId : userId;
        var list = await _sysCacheService.GetUsersDataScope(userId); // 先从缓存里面读取
        if (list == null || list.Count < 1)
        {
            var dataScopes = await GetUserDataScopeIdList(userId);
            list = (await HasOrgEmp(dataScopes)).Select(a => a.Id).ToList();
            list.Add(userId);
            list = list.Distinct().ToList();
            await _sysCacheService.SetUsersDataScope(userId, list); // 缓存结果
        }
        return list;
    }

    /// <summary>
    /// 检查普通用户数据范围
    /// </summary>
    /// <param name="userId"></param>
    /// <returns></returns>
    [NonAction]
    public async Task CheckDataScopeByUserId(long userId)
    {
        var loginUser = UserManager.GetLoginUser();
        // 如果当前用户不是超级管理员，则进行数据范围校验
        if (loginUser.IsNotAdmin)
        {
            var dataScopes = await GetDataScopeIdUserList(loginUser.UserId);
            if (dataScopes == null || userId <= 0 || !dataScopes.Contains(userId))
                throw Oops.Bah(ErrorCode.D1013);
        }
    }
    /// <summary>
    /// 导入模板下载
    /// </summary>
    /// <returns></returns>
    [HttpGet("/sysUser/downloadtemplate")]
    public IActionResult DownLoadTemplate()
    {
        var filePath = Path.Combine(App.WebHostEnvironment.WebRootPath, CommonConst.IMPORTFILE_DIR, "员工导入模板.xlsx");
        var fileName = HttpUtility.UrlEncode("员工导入模板.xlsx", Encoding.GetEncoding("UTF-8"));
        var result = new FileStreamResult(new FileStream(filePath, FileMode.Open), "application/octet-stream") { FileDownloadName = fileName };
        return result;
    }
    /// <summary>
    /// 通过大陆身份证获取性别和出生日期
    /// </summary>
    /// <param name="cardId"></param>
    /// <returns></returns>
    [HttpGet("/sysUser/getInfoByCardId")]
    public CardIdInfo GetInfoByCardId([Required]string cardId)
    {
        CardIdInfo cardIdInfo = new CardIdInfo();
        TransResult<string> sexResult = GetSexByCardId(cardId);
        TransResult<DateTime> birthResult = GetBirthByCardId(cardId);
        if (!sexResult.IsSuccess || !birthResult.IsSuccess)
        {
            throw Oops.Bah("获取失败，请检查是否大陆身份证");
        }
        cardIdInfo.Sex = sexResult.Result;
        cardIdInfo.Birthday = birthResult.Result;
        return cardIdInfo;
    }
}
