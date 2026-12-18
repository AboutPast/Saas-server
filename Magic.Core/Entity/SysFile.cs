using SqlSugar;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
namespace Magic.Core.Entity;

/// <summary>
/// 文件信息表
/// </summary>
[SugarTable("sys_file")]
[Description("文件信息表")]
[SugarIndex("IX_FileObjectName", nameof(FileObjectName), OrderByType.Asc)]
public class SysFile : DBEntityTenant<long>
{
    /// <summary>
    /// 文件存储位置（1:阿里云，2:腾讯云，3:minio，4:本地）
    /// </summary>
    public int FileLocation { get; set; }

    /// <summary>
    /// 文件仓库
    /// </summary>
    [MaxLength(100)]
    [SugarColumn(Length = 100, IsNullable = true)]
    public string FileBucket { get; set; }

    /// <summary>
    /// 文件名称（上传时候的文件名）
    /// </summary>
    [MaxLength(100)]
    [SugarColumn(Length = 100, IsNullable = true)]
    public string FileOriginName { get; set; }

    /// <summary>
    /// 文件后缀
    /// </summary>
    [MaxLength(50)]
    [SugarColumn(Length = 50, IsNullable = true)]
    public string FileSuffix { get; set; }

    /// <summary>
    /// 文件大小kb
    /// </summary>
    [MaxLength(10)]
    [SugarColumn(Length = 10, IsNullable = true)]
    public string FileSizeKb { get; set; }

    /// <summary>
    /// 文件大小信息，计算后的
    /// </summary>
    [MaxLength(50)]
    [SugarColumn(Length = 50, IsNullable = true)]
    public string FileSizeInfo { get; set; }

    /// <summary>
    /// 存储到bucket的名称（文件唯一标识id）
    /// </summary>
    [MaxLength(100)]
    [SugarColumn(Length = 100, IsNullable = true)]
    public string FileObjectName { get; set; }

    /// <summary>
    /// 存储路径
    /// </summary>
    [MaxLength(100)]
    [SugarColumn(Length = 100, IsNullable = true)]
    public string FilePath { get; set; }
}
