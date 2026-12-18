using Furion.DynamicApiController;
using Magic.Application.Entity;
using Magic.Application.Plugins.Dxjd.Dto;
using Magic.Application.Service.MarketingChannel.Dto;

namespace Magic.Application.Service.MarketingChannel
{
    public interface IChannelService : IDynamicApiController
    {
        /// <summary>
        /// 获取渠道列表
        /// </summary>
        System.Threading.Tasks.Task<dynamic> GetChannelAsync([FromQuery] GetChannelInput input);

        /// <summary>
        /// 添加渠道
        /// </summary>
        System.Threading.Tasks.Task AddChannelAsync(CreateGoodsChannelInput input);

        /// <summary>
        /// 删除渠道
        /// </summary>
        System.Threading.Tasks.Task DeleteChannelAsync(DeleteChannelInput input);

        /// <summary>
        /// 根据id查询渠道详情
        /// </summary>
        System.Threading.Tasks.Task<Channel> ChannelDetailAsync(string id);

        /// <summary>
        /// 修改渠道
        /// </summary>
        Task UpdateChannel(UpdateGoodsChannelInput input);

        /// <summary>
        /// 导出渠道数据
        /// </summary>
        System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> ExportChannelAsync(ExportChannelInput input);
    }
}
