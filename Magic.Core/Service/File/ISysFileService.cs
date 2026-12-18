using Magic.Core.Entity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Magic.Core.Service;

public interface ISysFileService
{
    Task DeleteFileInfo(DeleteFileInfoInput input);
    Task<IActionResult> DownloadFileInfo([FromQuery] QueryFileInoInput input);
    Task<SysFile> GetFileInfo([FromQuery] QueryFileInoInput input);
    Task<List<SysFile>> GetFileInfoList([FromQuery] FileOutput input);
    Task<IActionResult> PreviewFileInfo([FromQuery] QueryFileInoInput input);
    Task<object> QueryFileInfoPageList([FromQuery] FileInput input);
    //Task<long> UploadFileAvatar(IFormFile file);
    //Task<long> UploadStudentAvatar(IFormFile file);
    //Task<long> UploadGoods(IFormFile file);
    //Task<string> UploadFileEditor(IFormFile file);
    Task<long> UploadFileDefault(IFormFile file);
    Task UploadFileDocument(IFormFile file);
    //Task UploadFileShop(IFormFile file);
    //Task<long> UploadFeedbackImage(IFormFile file);
    /// <summary>
    /// 上传图片
    /// </summary>
    /// <param name="file"></param>
    /// <param name="type">图片类型</param>
    /// <param name="name">图片名称</param>
    /// <returns></returns>
    Task<ImageOutput> UploadImage(IFormFile file, string type = "Default", string name = null);
    /// <summary>
    /// 根据文件id返回文件链接
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    Task<string> GetUrl(long id);
    /// <summary>
    /// 根据文件id返回文件链接
    /// </summary>
    /// <param name="ids"></param>
    /// <returns></returns>
    Task<List<string>> GetUrls(string ids);
}
