
using SqlSugar;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
namespace Magic.Core.Entity;

/// <summary>
/// 系统操作/审计日志表
/// </summary>
[SugarTable("sys_log_audit")]
[Description("系统操作/审计日志表")]
public class SysLogAudit: DEntityBase<long>
{
    /// <summary>
    /// 表名
    /// </summary>
    [MaxLength(50)]
    [SugarColumn(Length = 50, IsNullable = true)]
    public string TableName { get; set; }

    /// <summary>
    /// 列名
    /// </summary>
    [MaxLength(50)]
    [SugarColumn(Length = 50, IsNullable = true)]
    public string ColumnName { get; set; }

    /// <summary>
    /// 新值
    /// </summary>
    [SugarColumn(ColumnDataType = "longtext", IsNullable = true)]
    public string NewValue { get; set; }

    /// <summary>
    /// 旧值
    /// </summary>
    [SugarColumn(ColumnDataType = "longtext", IsNullable = true)]
    public string OldValue { get; set; }

    ///// <summary>
    ///// 操作时间
    ///// </summary>
    //public DateTime CreatedTime { get; set; }

    /// <summary>
    /// 操作人Id
    /// </summary>
    public long UserId { get; set; }

    /// <summary>
    /// 操作人名称
    /// </summary>
    [MaxLength(20)]
    [SugarColumn(Length = 20, IsNullable = true)]
    public string UserName { get; set; }

    /// <summary>
    /// 操作方式：新增、更新、删除
    /// </summary>
    public DataOpTypeEnum Operate { get; set; }
}
