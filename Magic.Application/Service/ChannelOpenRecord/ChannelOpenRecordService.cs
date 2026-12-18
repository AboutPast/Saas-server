using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Furion.FriendlyException;
using Magic.Application.Entity;
using Magic.Application.Enum;
using Magic.Application.Service.ChannelOpenRecord.Dto;
using Magic.Core;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using System.Threading.Tasks;

namespace Magic.Application.Service.ChannelOpenRecord
{
    /// <summary>
    /// 渠道开通记录
    /// </summary>
    [ApiDescriptionSettings("Application", Name = "ChannelOpenRecord")]
    public class ChannelOpenRecordService : IChannelOpenRecordService, IDynamicApiController, ITransient
    {
        private readonly SqlSugarRepository<Entity.ChannelOpenRecord> _channelOpenRep;

        public ChannelOpenRecordService(SqlSugarRepository<Entity.ChannelOpenRecord> channelOpenRep)
        {
            _channelOpenRep = channelOpenRep;
        }

        /// <summary>
        /// 获取渠道开通记录列表
        /// </summary>
        [HttpGet("/channelOpen/get")]
        public async Task<dynamic> GetChannelOpenRecordAsync([FromQuery] GetChannelOpenRecordInput input)
        {
            var records = await _channelOpenRep.Queryable
                .WhereIF(!string.IsNullOrEmpty(input.ChannelId), u => u.ChannelId.Contains(input.ChannelId))
                .WhereIF(!string.IsNullOrEmpty(input.ChannelName), u => u.ChannelName.Contains(input.ChannelName))
                .WhereIF(input.ChannelType != null, u => u.ChannelType == input.ChannelType)
                .WhereIF(input.OpenStatus != null, u => u.OpenStatus == input.OpenStatus)
                .WhereIF(!input.OpenTime.IsNullOrZero(), u => u.OpenTime.Value.Date == input.OpenTime.Value.Date)
                .WhereIF(!string.IsNullOrEmpty(input.ProductId), u => u.ProductId.Contains(input.ProductId))
                .OrderByDescending(u => u.OpenTime)
                .Select(u => new ChannelOpenRecordOutput
                {
                    Id = u.Id,
                    ChannelId = u.ChannelId,
                    ChannelName = u.ChannelName,
                    ChannelType = u.ChannelType,
                    //ChannelTypeText = u.ChannelType.GetDescription(),
                    ContactPerson = u.ContactPerson,
                    ContactPhone = u.ContactPhone,
                    OpenTime = u.OpenTime,
                    OpenStatus = u.OpenStatus,
                    //OpenStatusText = u.OpenStatus.GetDescription(),
                    ProductId = u.ProductId,
                    ProductName = u.ProductName,
                    UsageStatus = u.UsageStatus,
                    //UsageStatusText = u.UsageStatus.GetDescription(),
                    ProductDuration = u.ProductDuration,
                    Times = u.Times,
                    RemainingDuration = u.RemainingDuration,
                    RemainingTimes = u.RemainingTimes,
                    ValidityDays = u.ValidityDays,
                    Version = u.Version,
                    FirstUseTime = u.FirstUseTime,
                    UsedTimes = u.UsedTimes,
                    LastUseTime = u.LastUseTime,
                    Remark = u.Remark,
                    CreatedTime = u.CreatedTime,
                    UpdatedTime = u.UpdatedTime
                })
                .ToPagedListAsync(input.PageNo, input.PageSize);
            return records.XnPagedResult();
        }

        /// <summary>
        /// 添加渠道开通记录
        /// </summary>
        [HttpPost("/channelOpen/add")]
        public async Task AddChannelOpenRecordAsync(AddChannelOpenRecordInput input)
        {
            var record = input.Adapt<Entity.ChannelOpenRecord>();
            record.OpenTime = input.OpenTime ?? System.DateTime.Now;
            record.CreatedTime = System.DateTime.Now;
            // 初始化使用状态
            if (input.UsageStatus == 0)
            {
                record.UsageStatus = UsageStatusEnum.未使用;
            }
            // 初始化剩余时长和次数
            record.RemainingDuration = input.ProductDuration;
            record.RemainingTimes = input.Times;
            await _channelOpenRep.InsertAsync(record);
        }

        /// <summary>
        /// 删除渠道开通记录
        /// </summary>
        [HttpPost("/channelOpen/delete")]
        public async Task DeleteChannelOpenRecordAsync(DeleteChannelOpenRecordInput input)
        {
            var record = await _channelOpenRep.FirstOrDefaultAsync(u => u.Id == input.Id);
            if (record == null) throw Oops.Bah("渠道开通记录不存在");
            await _channelOpenRep.DeleteAsync(record);
        }

        /// <summary>
        /// 根据id查询渠道开通记录详情
        /// </summary>
        [HttpPost("/channelOpen/detail")]
        public async Task<dynamic> ChannelOpenRecordDetailAsync(ChannelOpenRecordDetailInput input)
        {
            var record = await _channelOpenRep.Queryable
                .Where(u => u.Id == input.Id)
                .Select<ChannelOpenRecordOutput>()
                .FirstAsync();
            return record;
        }

        /// <summary>
        /// 修改渠道开通记录
        /// </summary>
        [HttpPost("/channelOpen/update")]
        public async Task UpdateChannelOpenRecordAsync(UpdateChannelOpenRecordInput input)
        {
            var num = await _channelOpenRep.AsUpdateable()
                .SetColumns(u => u.ChannelId == input.ChannelId)
                .SetColumns(u => u.ChannelName == input.ChannelName)
                .SetColumns(u => u.ChannelType == input.ChannelType)
                .SetColumns(u => u.ContactPerson == input.ContactPerson)
                .SetColumns(u => u.ContactPhone == input.ContactPhone)
                .SetColumns(u => u.OpenTime == input.OpenTime)
                .SetColumns(u => u.OpenStatus == input.OpenStatus)
                .SetColumns(u => u.ProductId == input.ProductId)
                .SetColumns(u => u.ProductName == input.ProductName)
                .SetColumns(u => u.UsageStatus == input.UsageStatus)
                .SetColumns(u => u.ProductDuration == input.ProductDuration)
                .SetColumns(u => u.Times == input.Times)
                .SetColumns(u => u.RemainingDuration == input.RemainingDuration)
                .SetColumns(u => u.RemainingTimes == input.RemainingTimes)
                .SetColumns(u => u.ValidityDays == input.ValidityDays)
                .SetColumns(u => u.Version == input.Version)
                .SetColumns(u => u.FirstUseTime == input.FirstUseTime)
                .SetColumns(u => u.UsedTimes == input.UsedTimes)
                .SetColumns(u => u.LastUseTime == input.LastUseTime)
                .SetColumns(u => u.Remark == input.Remark)
                .Where(u => u.Id == input.Id)
                .ExecuteCommandAsync();
            if (num == 0) throw Oops.Bah("更新失败");
        }
    }
}
