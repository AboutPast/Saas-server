using SqlSugar;
using System;
using System.ComponentModel;
namespace Magic.Core.Entity;

/// <summary>
/// 异常日志
/// </summary>
[SugarTable("sys_log_ex")]
[Description("异常日志")]
public class SysLogEx : AutoIncrementEntity
{
    /// <summary>
    /// 操作人
    /// </summary>
    [SugarColumn(Length = 20, IsNullable = true)]
    public string Account { get; set; }

    /// <summary>
    /// 名称
    /// </summary>
    [SugarColumn(Length = 20, IsNullable = true)]
    public string Name { get; set; }

    /// <summary>
    /// 请求链接
    /// </summary>
    [SugarColumn(Length = 1000, IsNullable = true)]
    public string Url { get; set; }

    /// <summary>
    /// 异常名称
    /// </summary>
    [SugarColumn(Length = 100, IsNullable = true)]
    public string ExceptionName { get; set; }

    /// <summary>
    /// 异常信息
    /// </summary>
    [SugarColumn(Length = 500, IsNullable = true)]
    public string ExceptionMsg { get; set; }

    /// <summary>
    /// 租户名称
    /// </summary>
    [SugarColumn(Length = 20, IsNullable = true)]
    public string TenantName { get; set; }

    /// <summary>
    /// 堆栈信息
    /// </summary>
    [SugarColumn(Length = 2000, IsNullable = true)]
    public string StackTrace { get; set; }

    /// <summary>
    /// 异常时间
    /// </summary>
    public DateTime ExceptionTime { get; set; }
}