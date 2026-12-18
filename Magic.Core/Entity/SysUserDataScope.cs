using SqlSugar;
using System.ComponentModel;

namespace Magic.Core.Entity;

/// <summary>
/// 用户数据范围表
/// </summary>
[SugarTable("sys_user_data_scope")]
[Description("用户数据范围表")]
public class SysUserDataScope
{
    /// <summary>
    /// 用户Id
    /// </summary>
    [SugarColumn(IsPrimaryKey = true)]
    public long SysUserId { get; set; }

    /// <summary>
    /// 机构Id
    /// </summary>
    [SugarColumn(IsPrimaryKey = true)]
    public long SysOrgId { get; set; }
}