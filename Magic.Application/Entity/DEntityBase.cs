using Magic.Core.Entity.Basement;
using MiniExcelLibs.Attributes;
using SqlSugar;
using System;
using System.ComponentModel.DataAnnotations;

namespace Magic.Application.Entity
{
    public abstract class DEntityBase: PrimaryKeyEntity
    {
        /// <summary>
        /// 创建时间
        /// </summary>
        [SugarColumn(ColumnDescription = "创建时间")]
        [ExcelIgnore]
        public virtual DateTime? CreatedTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [SugarColumn(ColumnDescription = "更新时间")]
        [ExcelIgnore]
        public virtual DateTime? UpdatedTime { get; set; }

        /// <summary>
        /// 创建者Id
        /// </summary>
        [SugarColumn(ColumnDescription = "创建者Id")]
        [ExcelIgnore]
        public virtual long? CreatedUserId { get; set; }

        /// <summary>
        /// 创建者名称
        /// </summary>
        [MaxLength(20)]
        [SugarColumn(ColumnDescription = "创建者名称")]
        [ExcelIgnore]
        public virtual string CreatedUserName { get; set; }

        /// <summary>
        /// 修改者Id
        /// </summary>
        [SugarColumn(ColumnDescription = "修改者Id")]
        [ExcelIgnore]
        public virtual long? UpdatedUserId { get; set; }

        /// <summary>
        /// 修改者名称
        /// </summary>
        [MaxLength(20)]
        [SugarColumn(ColumnDescription = "修改者名称")]
        [ExcelIgnore]
        public virtual string UpdatedUserName { get; set; }
    }
    /// <summary>
    /// 递增主键实体基类
    /// </summary>
    public abstract class AutoIncrementEntity
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [SugarColumn(IsIdentity = true, ColumnDescription = "Id主键", IsPrimaryKey = true)] //通过特性设置主键和自增列 
                                                                                          // 注意是在这里定义你的公共实体
        public virtual int Id { get; set; }
    }

    /// <summary>
    /// 主键实体基类
    /// </summary>
    public abstract class PrimaryKeyEntity
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [SugarColumn(ColumnDescription = "Id主键", IsPrimaryKey = true)]
        [ExcelIgnore]
        // 注意是在这里定义你的公共实体
        public virtual long Id { get; set; }
    }
    /// <summary>
    /// Guid主键
    /// </summary>
    public abstract class GuidKeyEntity 
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [SugarColumn(ColumnDescription = "Id主键", IsPrimaryKey = true)]
        // 注意是在这里定义你的公共实体
        public virtual Guid Id { get; set; }
    }
}
