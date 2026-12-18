using Furion.DependencyInjection;
using Magic.Application.Entity;
using Magic.Application.Service.ChannelOpenRecord.Dto;
using System.Threading.Tasks;

namespace Magic.Application.Service.ChannelOpenRecord
{
    /// <summary>
    /// 渠道开通记录服务接口
    /// </summary>
    public interface IChannelOpenRecordService
    {
        /// <summary>
        /// 获取渠道开通记录列表
        /// </summary>
        Task<dynamic> GetChannelOpenRecordAsync(GetChannelOpenRecordInput input);

        /// <summary>
        /// 添加渠道开通记录
        /// </summary>
        Task AddChannelOpenRecordAsync(AddChannelOpenRecordInput input);

        /// <summary>
        /// 删除渠道开通记录
        /// </summary>
        Task DeleteChannelOpenRecordAsync(DeleteChannelOpenRecordInput input);

        /// <summary>
        /// 根据id查询渠道开通记录详情
        /// </summary>
        Task<dynamic> ChannelOpenRecordDetailAsync(ChannelOpenRecordDetailInput input);

        /// <summary>
        /// 修改渠道开通记录
        /// </summary>
        Task UpdateChannelOpenRecordAsync(UpdateChannelOpenRecordInput input);
    }
}
