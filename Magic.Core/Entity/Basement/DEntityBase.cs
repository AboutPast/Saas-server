using MiniExcelLibs.Attributes;
using SqlSugar;
using System;
using System.ComponentModel.DataAnnotations;

namespace Magic.Core.Entity;

/// <summary>
/// 自定义实体基类
/// </summary>
public abstract class DEntityBase<T> : PrimaryKeyEntity<T>, IIsDeleted
{
    /// <summary>
    /// 创建时间
    /// </summary>
    [SugarColumn(IsOnlyIgnoreUpdate = true, IsNullable = true)]
    [ExcelColumnName("创建时间")]
    [ExcelIgnore]
    public virtual DateTime? CreatedTime { get; set; }

    /// <summary>
    /// 更新时间
    /// </summary>
    [ExcelColumnName("更新时间")]
    [SugarColumn(IsOnlyIgnoreInsert = true, IsNullable = true)]
    [ExcelIgnore]
    public virtual DateTime? UpdatedTime { get; set; }

    /// <summary>
    /// 创建者Id
    /// </summary>
    [ExcelIgnore]
    [SugarColumn(IsOnlyIgnoreUpdate = true, IsNullable = true)]
    public virtual long? CreatedUserId { get; set; }

    /// <summary>
    /// 创建者名称
    /// </summary>
    [MaxLength(20)]
    [SugarColumn(IsOnlyIgnoreUpdate = true, Length = 20, IsNullable = true)]
    [ExcelColumnName("创建者名称")]
    [ExcelIgnore]
    public virtual string CreatedUserName { get; set; }

    /// <summary>
    /// 修改者Id
    /// </summary>
    [SugarColumn(IsOnlyIgnoreInsert = true, IsNullable = true)]
    [ExcelIgnore]
    public virtual long? UpdatedUserId { get; set; }

    /// <summary>
    /// 修改者名称
    /// </summary>
    [MaxLength(20)]
    [SugarColumn(IsOnlyIgnoreInsert = true, Length = 20, IsNullable = true)]
    [ExcelColumnName("修改者名称")]
    [ExcelIgnore]
    public virtual string UpdatedUserName { get; set; }

    /// <summary>
    /// 软删除
    /// </summary>
    [ExcelIgnore]
    public virtual bool IsDeleted { get; set; } = false;

    public virtual string[] UpdateColumn()
    {
        var result = new[] { nameof(UpdatedUserId), nameof(UpdatedUserName), nameof(UpdatedTime) };
        return result;
    }

    /// <summary>
    /// 假删除的列，包含更新信息
    /// </summary>
    /// <returns></returns>
    public virtual string[] FalseDeleteColumn()
    {
        var updateColumn = UpdateColumn();
        var deleteColumn = new[] { nameof(IsDeleted) };
        var result = new string[updateColumn.Length + deleteColumn.Length];
        deleteColumn.CopyTo(result, 0);
        updateColumn.CopyTo(result, deleteColumn.Length);
        return result;
    }
}

/// <summary>
/// 主键实体基类
/// </summary>
public abstract class PrimaryKeyEntity<T>
{
    /// <summary>
    /// 主键Id
    /// </summary>
    [SugarColumn(IsPrimaryKey = true)]
    [ExcelIgnore]
    // 注意是在这里定义你的公共实体
    public virtual T Id { get; set; }
}