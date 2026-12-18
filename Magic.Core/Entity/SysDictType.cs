

using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
namespace Magic.Core.Entity;

/// <summary>
/// 字典类型表
/// </summary>
[SugarTable("sys_dict_type")]
[Description("字典类型表")]
[SugarIndex("UX_Code", nameof(Code), OrderByType.Asc, true)]
public class SysDictType : DEntityBase<long>
{
    /// <summary>
    /// 名称
    /// </summary>
    [Required, MaxLength(50)]
    [SugarColumn(Length = 50)]
    public string Name { get; set; }

    /// <summary>
    /// 类型
    /// </summary>
    public int Type { get; set; }

    /// <summary>
    /// 编码
    /// </summary>
    [Required, MaxLength(50)]
    [SugarColumn(Length = 50)]
    public string Code { get; set; }

    /// <summary>
    /// 排序
    /// </summary>
    public int Sort { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    [MaxLength(100)]
    [SugarColumn(Length = 100, IsNullable = true)]
    public string Remark { get; set; }

    /// <summary>
    /// 状态（字典 0正常 1停用 2删除）
    /// </summary>
    public CommonStatus Status { get; set; } = CommonStatus.ENABLE;
}