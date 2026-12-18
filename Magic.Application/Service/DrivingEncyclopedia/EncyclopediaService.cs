using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Furion.FriendlyException;
using Magic.Application.Entity.DrivingEncyclopedia;
using Magic.Application.Service.DrivingEncyclopedia;
using Magic.Application.Service.DrivingEncyclopedia.Dto;
using Magic.Core;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

/// <summary>
/// 百科管理
/// </summary>
[ApiDescriptionSettings("Application", Name = "DrivingEncyclopedia")]
public class EncyclopediaService : IEncyclopediaService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<DrivingEncyclopedia> _drivingEncyclopediaRep;


    public EncyclopediaService(SqlSugarRepository<DrivingEncyclopedia> rivingEncyclopediaRep)
    {
        _drivingEncyclopediaRep = rivingEncyclopediaRep;
    }

    /// <summary>
    /// 获取列表
    /// </summary>
    /// <returns></returns>
    [HttpGet("/encyclopedia/get")]
    public async Task<dynamic> GetEncyclopedia()
    {
        var tree = await _drivingEncyclopediaRep.Queryable.ToTreeAsync(it => it.Children, it => it.Pid, 0);
        return tree;
/*        var encyclopedias = await _drivingEncyclopediaRep.Context.Queryable<DrivingEncyclopedia>()
            .Select<GetEncyclopediaOutput>()
            .ToListAsync();
        return new TreeBuildUtil<GetEncyclopediaOutput>().DoTreeBuild(encyclopedias);*/
    }

    /// <summary>
    /// 添加百科
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/encyclopedia/add")]
    public async Task AddEncyclopedia(AddEncyclopediaInput input)
    {
        var isExist = await _drivingEncyclopediaRep.AnyAsync(u => u.Name == input.Name);
        if (isExist) throw Oops.Bah(ErrorCode.D4000);
        var Encyclopedia = input.Adapt<DrivingEncyclopedia>();
        Encyclopedia.Pids = await CreateNewPids(input.Pid);
        //层级控制
        var pids = Encyclopedia.Pids.Split(",");
        if(pids.Length > 4) throw Oops.Bah("层级请不要超过3层！"); 
        await _drivingEncyclopediaRep.InsertAsync(Encyclopedia);
    }

    /// <summary>
    /// 删除百科
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/encyclopedia/delete")]
    public async Task DeleteEncyclopedia(DeleteEncyclopediaInput input)
    {
        var childIdList = await _drivingEncyclopediaRep
            .Where(u => u.Pids.Contains(input.Id.ToString()))
            .Select(u => u.Id).ToListAsync();
        childIdList.Add(input.Id);
        await _drivingEncyclopediaRep.DeleteAsync(u => childIdList.Contains(u.Id));
    }

    /// <summary>
    /// 更新百科详细
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/encyclopedia/update")]
    public async Task UpdateEncyclopedia(UpdateEncyclopediaInput input)
    {
        // Pid和Id不能一致，一致会导致无限递归
        if (input.Id == input.Pid)
            throw Oops.Bah(ErrorCode.D4006);
        var isExist = await _drivingEncyclopediaRep.AnyAsync(u => u.Name == input.Name && u.Id != input.Id); // u.Name == input.Name
        if (isExist)
            throw Oops.Bah(ErrorCode.D4000);
        // 如果是编辑，父id不能为自己的子节点
        var childIdList = await _drivingEncyclopediaRep.Where(u => u.Pids.Contains(input.Id.ToString()))
                                                    .Select(u => u.Id).ToListAsync();
        if (childIdList.Contains(input.Pid))
            throw Oops.Bah(ErrorCode.D4006);
        var oldEncyclopedia = await _drivingEncyclopediaRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        //判断父类的状态
        if (input.Pid != 0)
        {
            var oldPencyclopedia = await _drivingEncyclopediaRep.FirstOrDefaultAsync(u => u.Id == input.Pid);
            if (oldPencyclopedia.Status == 0 && input.Status == 1)
                throw Oops.Bah("分类已隐藏，所属项不可启用！");
        }
        var encyclopediaList = new List<DrivingEncyclopedia>();
        // 生成新的pids
        var newPids = await CreateNewPids(input.Pid);
        // 开始更新所有子节点的配置
        if (input.Pid != oldEncyclopedia.Pid)
        {
            // 查找所有叶子节点，包含子节点的子节点
            encyclopediaList = await _drivingEncyclopediaRep.Where(u => u.Pids.Contains(oldEncyclopedia.Id.ToString())).ToListAsync();
            // 更新所有子节点的应用为当前菜单的应用
            if (encyclopediaList.Count > 0)
            {
                // 更新所有子节点的pids
                encyclopediaList.ForEach(u =>
                {
                    // 子节点pids组成 = 当前菜单新pids + 当前菜单id + 子节点自己的pids后缀
                    var oldParentCodesPrefix = oldEncyclopedia.Pids + "[" + oldEncyclopedia.Id + "],";
                    var oldParentCodesSuffix = u.Pids.Substring(oldParentCodesPrefix.Length);
                    var menuParentCodes = newPids + "[" + oldEncyclopedia.Id + "]," + oldParentCodesSuffix;
                    //层级控制
                    var pids = menuParentCodes.Split(",");
                    if (pids.Length > 4) throw Oops.Bah("层级请不要超过3层！");
                    u.Pids = menuParentCodes;
                });
            }
        }

        if(input.Status != oldEncyclopedia.Status)
        {
            // 查找所有叶子节点，包含子节点的子节点
            encyclopediaList = await _drivingEncyclopediaRep.Where(u => u.Pids.Contains(oldEncyclopedia.Id.ToString())).ToListAsync();
            // 更新所有子节点
            if (encyclopediaList.Count > 0)
            {
                // 更新所有子节点的status
                encyclopediaList.ForEach(u =>
                {
                    u.Status = input.Status;
                });
            }
        }
        // 更新当前菜单
        oldEncyclopedia = input.Adapt<DrivingEncyclopedia>();
        oldEncyclopedia.Pids = newPids;
        //层级控制
        var pids = oldEncyclopedia.Pids.Split(",");
        if (pids.Length > 4) throw Oops.Bah("层级请不要超过3层");
        encyclopediaList.Add(oldEncyclopedia);
        await _drivingEncyclopediaRep.UpdateAsync(encyclopediaList);
    }

    /// <summary>
    /// 根据id查询百科详细
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("/encyclopedia/detail")]
    public async Task<dynamic> EncyclopediaDetail(EncyclopediaDetailInput input)
    {
        return await _drivingEncyclopediaRep.FirstOrDefaultAsync(u => u.Id == input.Id);
    }

    /// <summary>
    /// 获取百科分类树，用于新增、编辑时选择上级节点
    /// </summary>
    /// <returns></returns>
    [HttpGet("/encyclopediaType/get")]
    public async Task<dynamic> GetEncyclopediaType()
    {
        var type = 0;
        var Encyclopedia = await _drivingEncyclopediaRep.Queryable
            .Where(u => u.Type == type)
            .Select(u => new GetEncyclopediaTypeOutput
            {
                Id = u.Id,
                ParentId = u.Pid,
                Name = u.Name,
            }).ToListAsync();
        return new TreeBuildUtil<GetEncyclopediaTypeOutput>().DoTreeBuild(Encyclopedia);
    }

    /// <summary>
    /// 查询百科
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpGet("/encyclopedia/query")]
    public async Task<object> QueryEncyclopedia([FromQuery] QueryEncyclopediaInput input)
    {
        var Encyclopedias = await _drivingEncyclopediaRep.Queryable
            .WhereIF(!string.IsNullOrEmpty(input.Name), u => u.Name.Contains(input.Name))
            .Select(u => new
            {
                u.Id,
                u.Pid,
                u.Pids,
                u.Name,
            })
            .ToListAsync();
        return Encyclopedias;
    }









    /// <summary>
    /// 创建Pids格式 
    /// 如果pid是0顶级节点，pids就是 [0];
    /// 如果pid不是顶级节点，pids就是 pid菜单的 pids + [pid] + ,
    /// </summary>
    /// <param name="pid"></param>
    /// <returns></returns>
    private async Task<string> CreateNewPids(long pid)
    {
        if (pid == 0L)
        {
            return "[0],";
        }
        else
        {
            var pEncyclopedia = await _drivingEncyclopediaRep.FirstOrDefaultAsync(u => u.Id == pid);
            return pEncyclopedia.Pids + "[" + pid + "],";
        }
    }
}
