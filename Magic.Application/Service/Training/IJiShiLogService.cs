using Furion.DynamicApiController;
using Magic.Application.Entity;
using Magic.Application.Plugins.Dxjd.Dto;
using Magic.Application.Service.Training.Dto;
using Newtonsoft.Json.Linq;

namespace Magic.Application.Service.Training
{
    public interface IJiShiLogService : IDynamicApiController
    {
        /// <summary>
        /// 获取计时日志列表
        /// </summary>
        Task<dynamic> GetJiShiLogAsync([FromQuery] GetJiShiLogInput input);

        /// <summary>
        /// [StudentApi] 计时数据上传
        /// </summary>
        Task Upload(UploadTrainRecordInput input);

        /// <summary>
        /// 删除计时日志
        /// </summary>
        Task DeleteJiShiLogAsync(DeleteJiShiLogInput input);

        ///// <summary>
        ///// 根据id查询计时日志详情
        ///// </summary>
        //Task<JiShiLog> JiShiLogDetailAsync(long id);

        /// <summary>
        /// 导出计时日志数据
        /// </summary>
        Task<Microsoft.AspNetCore.Mvc.IActionResult> ExportJiShiLogAsync(ExportJiShiLogInput input);

        ///// <summary>
        ///// 添加计时分钟数据（上传）
        ///// </summary>
        //Task<string> AddJiShiMinute(AddJiShiMinuteInput input);
    }
}