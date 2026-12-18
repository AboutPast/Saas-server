using Furion.DependencyInjection;
using Magic.Application.Entity;
using Magic.Application.Service.QuotaUsageRecord.Dto;
using System.Threading.Tasks;

namespace Magic.Application.Service.QuotaUsageRecord
{
    /// <summary>
    /// 配额使用记录服务接口
    /// </summary>
    public interface IQuotaUsageRecordService
    {
        /// <summary>
        /// 获取配额使用记录列表
        /// </summary>
        Task<dynamic> GetQuotaUsageRecordAsync(GetQuotaUsageRecordInput input);

        /// <summary>
        /// 添加配额使用记录
        /// </summary>
        Task AddQuotaUsageRecordAsync(AddQuotaUsageRecordInput input);

        /// <summary>
        /// 删除配额使用记录
        /// </summary>
        Task DeleteQuotaUsageRecordAsync(DeleteQuotaUsageRecordInput input);

        /// <summary>
        /// 根据id查询配额使用记录详情
        /// </summary>
        Task<dynamic> QuotaUsageRecordDetailAsync(QuotaUsageRecordDetailInput input);

        /// <summary>
        /// 修改配额使用记录
        /// </summary>
        Task UpdateQuotaUsageRecordAsync(UpdateQuotaUsageRecordInput input);
    }
}
