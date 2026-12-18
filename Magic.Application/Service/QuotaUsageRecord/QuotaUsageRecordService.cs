using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Furion.FriendlyException;
using Magic.Application.Entity;
using Magic.Application.Enum;
using Magic.Application.Service.QuotaUsageRecord.Dto;
using Magic.Core;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using System.Threading.Tasks;

namespace Magic.Application.Service.QuotaUsageRecord
{
    /// <summary>
    /// 配额使用记录
    /// </summary>
    [ApiDescriptionSettings("Application", Name = "QuotaUsageRecord")]
    public class QuotaUsageRecordService : IQuotaUsageRecordService, IDynamicApiController, ITransient
    {
        private readonly SqlSugarRepository<Entity.QuotaUsageRecord> _quotaUsageRep;

        public QuotaUsageRecordService(SqlSugarRepository<Entity.QuotaUsageRecord> quotaUsageRep)
        {
            _quotaUsageRep = quotaUsageRep;
        }

        /// <summary>
        /// 获取配额使用记录列表
        /// </summary>
        [HttpGet("/quotaUsage/get")]
        public async Task<dynamic> GetQuotaUsageRecordAsync([FromQuery] GetQuotaUsageRecordInput input)
        {
            var records = await _quotaUsageRep.Context.Queryable<Entity.QuotaUsageRecord>()
                .WhereIF(!string.IsNullOrEmpty(input.ChannelId), u => u.ChannelId.Contains(input.ChannelId))
                .WhereIF(!string.IsNullOrEmpty(input.ChannelName), u => u.ChannelName.Contains(input.ChannelName))
                .WhereIF(input.QuotaType != null, u => u.QuotaType == input.QuotaType)
                .WhereIF(input.UsageType != null, u => u.UsageType == input.UsageType)
                .WhereIF(!input.UseTime.IsNullOrZero(), u => u.UseTime.Value.Date == input.UseTime.Value.Date)
                .OrderByDescending(u => u.UseTime)
                .Select(u => new QuotaUsageRecordOutput
                {
                    Id = u.Id,
                    QuotaId = u.QuotaId,
                    ProductId = u.ProductId,
                    ChannelId = u.ChannelId,
                    ChannelName = u.ChannelName,
                    QuotaType = u.QuotaType,
                    //QuotaTypeText = u.QuotaType.GetDescription(),
                    UseCount = u.UseCount,
                    UseTime = u.UseTime,
                    UsageType = u.UsageType,
                    //UsageTypeText = u.UsageType.GetDescription(),
                    Remark = u.Remark,
                    CreatedTime = u.CreatedTime
                })
                .ToPagedListAsync(input.PageNo, input.PageSize);
            return records.XnPagedResult();
        }

        /// <summary>
        /// 添加配额使用记录
        /// </summary>
        [HttpPost("/quotaUsage/add")]
        public async Task AddQuotaUsageRecordAsync(AddQuotaUsageRecordInput input)
        {
            var record = input.Adapt<Entity.QuotaUsageRecord>();
            record.UseTime = input.UseTime ?? System.DateTime.Now;
            record.CreatedTime = System.DateTime.Now;
            await _quotaUsageRep.InsertAsync(record);
        }

        /// <summary>
        /// 删除配额使用记录
        /// </summary>
        [HttpPost("/quotaUsage/delete")]
        public async Task DeleteQuotaUsageRecordAsync(DeleteQuotaUsageRecordInput input)
        {
            var record = await _quotaUsageRep.FirstOrDefaultAsync(u => u.Id == input.Id);
            if (record == null) throw Oops.Bah("配额使用记录不存在");
            await _quotaUsageRep.DeleteAsync(record);
        }

        /// <summary>
        /// 根据id查询配额使用记录详情
        /// </summary>
        [HttpPost("/quotaUsage/detail")]
        public async Task<dynamic> QuotaUsageRecordDetailAsync(QuotaUsageRecordDetailInput input)
        {
            var record = await _quotaUsageRep.Context.Queryable<Entity.QuotaUsageRecord>()
                .Where(u => u.Id == input.Id)
                .Select<QuotaUsageRecordOutput>()
                .FirstAsync();
            return record;
        }

        /// <summary>
        /// 修改配额使用记录
        /// </summary>
        [HttpPost("/quotaUsage/update")]
        public async Task UpdateQuotaUsageRecordAsync(UpdateQuotaUsageRecordInput input)
        {
            var num = await _quotaUsageRep.AsUpdateable()
                .SetColumns(u => u.QuotaId == input.QuotaId)
                .SetColumns(u => u.ProductId == input.ProductId)
                .SetColumns(u => u.ChannelId == input.ChannelId)
                .SetColumns(u => u.ChannelName == input.ChannelName)
                .SetColumns(u => u.QuotaType == input.QuotaType)
                .SetColumns(u => u.UseCount == input.UseCount)
                .SetColumns(u => u.UseTime == input.UseTime)
                .SetColumns(u => u.UsageType == input.UsageType)
                .SetColumns(u => u.Remark == input.Remark)
                .Where(u => u.Id == input.Id)
                .ExecuteCommandAsync();
            if (num == 0) throw Oops.Bah("更新失败");
        }
    }
}
