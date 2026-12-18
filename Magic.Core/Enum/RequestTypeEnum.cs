using System.ComponentModel;

namespace Magic.Core;

/// <summary>
/// http请求类型
/// </summary>
public enum RequestTypeEnum
{
    /// <summary>
    /// 执行内部方法
    /// </summary>
    [Description("执行内部方法")]
    Run = 0,

    /// <summary>
    /// GET请求
    /// </summary>
    [Description("GET请求")]
    Get = 1,

    /// <summary>
    /// POST请求
    /// </summary>
    [Description("POST请求")]
    Post = 2,

    /// <summary>
    /// PUT请求
    /// </summary>
    [Description("PUT请求")]
    Put = 3,

    /// <summary>
    /// DELETE请求
    /// </summary>
    [Description("DELETE请求")]
    Delete = 4
}
