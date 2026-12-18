using SqlSugar;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
namespace Magic.Core.Entity;

/// <summary>
/// 操作日志表
/// </summary>
[SugarTable("sys_log_op")]
[Description("操作日志表")]
public class SysLogOp: DEntityBase<long>
{
    /// <summary>
    /// 名称
    /// </summary>
    [MaxLength(100)]
    [SugarColumn(Length = 100, IsNullable = true)]
    public string Name { get; set; }

    /// <summary>
    /// 是否执行成功（Y-是，N-否）
    /// </summary>
    public YesOrNotEnum Success { get; set; }

    /// <summary>
    /// 具体消息
    /// </summary>
    [SugarColumn(Length = 100, IsNullable = true)]
    public string Message { get; set; }

    /// <summary>
    /// IP
    /// </summary>
    [MaxLength(20)]
    [SugarColumn(Length = 20, IsNullable = true)]
    public string Ip { get; set; }

    /// <summary>
    /// 地址
    /// </summary>
    [MaxLength(500)]
    [SugarColumn(Length = 500, IsNullable = true)]
    public string Location { get; set; }

    /// <summary>
    /// 浏览器
    /// </summary>
    [MaxLength(100)]
    [SugarColumn(Length = 100, IsNullable = true)]
    public string Browser { get; set; }

    /// <summary>
    /// 操作系统
    /// </summary>
    [MaxLength(100)]
    [SugarColumn(Length = 100, IsNullable = true)]
    public string Os { get; set; }

    /// <summary>
    /// 请求地址
    /// </summary>
    [MaxLength(100)]
    [SugarColumn(Length = 100, IsNullable = true)]
    public string Url { get; set; }

    /// <summary>
    /// 类名称
    /// </summary>
    [MaxLength(100)]
    [SugarColumn(Length = 100, IsNullable = true)]
    public string ClassName { get; set; }

    /// <summary>
    /// 方法名称
    /// </summary>
    [MaxLength(100)]
    [SugarColumn(Length = 100, IsNullable = true)]
    public string MethodName { get; set; }

    /// <summary>
    /// 请求方式（GET POST PUT DELETE)
    /// </summary>
    [MaxLength(10)]
    [SugarColumn(Length = 10, IsNullable = true)]
    public string ReqMethod { get; set; }

    /// <summary>
    /// 请求参数
    /// </summary>
    [SugarColumn(Length = 1000, IsNullable = true)]
    public string Param { get; set; }

    /// <summary>
    /// 返回结果
    /// </summary>
    [SugarColumn(Length = 1000, IsNullable = true)]
    public string Result { get; set; }

    /// <summary>
    /// 耗时（毫秒）
    /// </summary>
    public long ElapsedTime { get; set; }

    /// <summary>
    /// 操作时间
    /// </summary>
    public DateTime OpTime { get; set; }

    /// <summary>
    /// 操作人
    /// </summary>
    [MaxLength(20)]
    [SugarColumn(Length = 20, IsNullable = true)]
    public string Account { get; set; }
}
