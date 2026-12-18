using SqlSugar;
using System.Collections.Generic;
using System.ComponentModel;
namespace Magic.Core.Entity;

/// <summary>
/// 文档表
/// </summary>
[SugarTable("Documentation")]
[Description("文档表")]
public class Documentation : DEntityBase<long>
{
    /// <summary>
    /// 父Id
    /// </summary>
    public long PId { get; set; }

    /// <summary>
    /// 父ID列表
    /// </summary>
    [SugarColumn(Length = 300, IsNullable = true)]
    public string PIds { get; set; }
    /// <summary>
    /// 名称
    /// </summary>
    [SugarColumn(Length = 100)]
    public string Name { get; set; }
    /// <summary>
    /// 文档类型:文件、文件夹
    /// </summary>
    public DocumentTypeEnum DocumentType { get; set; }
    /// <summary>
    /// 文件后缀
    /// </summary>
    [SugarColumn(Length = 50, IsNullable = true)]
    public string FileSuffix { get; set; }
    /// <summary>
    /// 文件大小kb
    /// </summary>
    [SugarColumn(IsNullable = true)]
    public int? FileSizeKb { get; set; }

    /// <summary>
    /// 文件路径
    /// </summary>
    [SugarColumn(Length = 200, IsNullable = true)]
    public string FilePath { get; set; }

    /// <summary>
    /// 存储后的文件名
    /// </summary>
    [SugarColumn(Length = 100, IsNullable = true)]
    public string FileObjectName { get; set; }
    /// <summary>
    /// 标签
    /// </summary>
    [SugarColumn(IsNullable = true)]
    public int? Label { get; set; }
    /// <summary>
    /// 备注
    /// </summary>
    [SugarColumn(Length = 200, IsNullable = true)]
    public string Remark { get; set; }

    //[SqlSugar.SugarColumn(IsIgnore = true)]
    [SugarColumn(IsIgnore = true)]
    public List<Documentation> Children { get; set; }

    /// <summary>
    /// 是否可见
    /// </summary>
    public bool Visible { get; set; } = true;
}
