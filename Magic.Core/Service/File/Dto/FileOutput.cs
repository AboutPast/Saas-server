using SqlSugar;
using System.ComponentModel.DataAnnotations;

namespace Magic.Core.Service;

/// <summary>
/// 上传文件参数
/// </summary>
public class FileOutput : FileInput
{
    /// <summary>
    /// 文件Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 上传图片返回参数
/// </summary>
public class ImageOutput
{
    /// <summary>
    /// 文件Id
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 图片链接
    /// </summary>
    public string Url { get; set; }

    /// <summary>
    /// 存储路径
    /// </summary>
    public string FilePath { get; set; }

    /// <summary>
    /// 存储到bucket的名称（文件唯一标识id）
    /// </summary>
    public string FileObjectName { get; set; }
}