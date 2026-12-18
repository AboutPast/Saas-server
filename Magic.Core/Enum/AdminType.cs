using System.ComponentModel;

namespace Magic.Core;

/// <summary>
/// 账号类型
/// </summary>
[Description("账号类型")]
public enum AdminType
{
    /// <summary>
    /// 超级管理员
    /// </summary>
    [Description("超级管理员")]
    SuperAdmin = 1,

    /// <summary>
    /// 驾训员工，和超级管理员一样可以看所有驾校，但他需要配置角色
    /// </summary>
    [Description("驾训员工")]
    XwjxUser = 2,

    /// <summary>
    /// 普通账号
    /// </summary>
    [Description("普通账号")]
    None = 3,

    /// <summary>
    /// 学员账号
    /// </summary>
    [Description("学员账号")]
    Student = 4,

    /// <summary>
    /// 代理
    /// </summary>
    [Description("代理")]
    Agent = 5
}