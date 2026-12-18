using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Furion.FriendlyException;
using Magic.Application.Entity;
using Magic.Application.Enum;
using Magic.Application.Service.DistributionFlow.Dto;
using Magic.Core;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using System.Threading.Tasks;

namespace Magic.Application.Service.DistributionFlow
{
    [ApiDescriptionSettings("Application", Name = "Distribution")]
    public class DistributionFlowService : IDistributionFlowService, IDynamicApiController, ITransient
    {
        private readonly SqlSugarRepository<Entity.DistributionFlow> _distributionRep;

        public DistributionFlowService(SqlSugarRepository<Entity.DistributionFlow> distributionRep)
        {
            _distributionRep = distributionRep;
        }

        [HttpGet("/distribution/get")]
        public async Task<dynamic> GetDistributionAsync([FromQuery] GetDistributionFlowInput input)
        {
            var distributions = await _distributionRep.Queryable
                .WhereIF(!string.IsNullOrEmpty(input.DistributionNo), u => u.DistributionNo.Contains(input.DistributionNo))
                .WhereIF(!string.IsNullOrEmpty(input.OrderNo), u => u.OrderNo.Contains(input.OrderNo))
                .WhereIF(!string.IsNullOrEmpty(input.ChannelId), u => u.ChannelId.Contains(input.ChannelId))
                .WhereIF(!string.IsNullOrEmpty(input.ChannelName), u => u.ChannelName.Contains(input.ChannelName))
                .WhereIF(input.DistributionStatus != null, u => u.DistributionStatus == input.DistributionStatus)
                .WhereIF(input.DistributionType != null, u => u.DistributionType == input.DistributionType)
                .WhereIF(!input.DistributionTime.IsNullOrZero(), u => u.DistributionTime.Value.Date == input.DistributionTime.Value.Date)
                .OrderByDescending(u => u.CreatedTime)
                .Select(u => new DistributionFlowOutput
                {
                    Id = u.Id,
                    DistributionNo = u.DistributionNo,
                    OrderNo = u.OrderNo,
                    ChannelId = u.ChannelId,
                    ChannelName = u.ChannelName,
                    DistributionAmount = u.DistributionAmount,
                    DistributionRatio = u.DistributionRatio,
                    DistributionType = u.DistributionType,
                    DistributionStatus = u.DistributionStatus,
                    //DistributionStatusText = u.DistributionStatus.GetDescription(),
                    DistributionTime = u.DistributionTime,
                    DistributionDesc = u.DistributionDesc,
                    Remark = u.Remark,
                    CreatedTime = u.CreatedTime,
                    UpdatedTime = u.UpdatedTime
                })
                .ToPagedListAsync(input.PageNo, input.PageSize);
            return distributions.XnPagedResult();
        }

        [HttpPost("/distribution/add")]
        public async Task AddDistributionAsync(AddDistributionFlowInput input)
        {
            var distribution = input.Adapt<Entity.DistributionFlow>();
            distribution.CreatedTime = System.DateTime.Now;
            await _distributionRep.InsertAsync(distribution);
        }

        [HttpPost("/distribution/delete")]
        public async Task DeleteDistributionAsync(DeleteDistributionFlowInput input)
        {
            var distribution = await _distributionRep.FirstOrDefaultAsync(u => u.Id == input.Id);
            if (distribution == null) throw Oops.Bah("分账记录不存在");
            await _distributionRep.DeleteAsync(distribution);
        }

        [HttpPost("/distribution/detail")]
        public async Task<dynamic> DistributionDetailAsync(DistributionFlowDetailInput input)
        {
            var distribution = await _distributionRep.Queryable
                .Where(u => u.Id == input.Id)
                .Select<DistributionFlowOutput>()
                .FirstAsync();
            return distribution;
        }

        [HttpPost("/distribution/update")]
        public async Task UpdateDistributionAsync(UpdateDistributionFlowInput input)
        {
            var num = await _distributionRep.AsUpdateable()
                .SetColumns(u => u.DistributionNo == input.DistributionNo)
                .SetColumns(u => u.OrderNo == input.OrderNo)
                .SetColumns(u => u.ChannelId == input.ChannelId)
                .SetColumns(u => u.ChannelName == input.ChannelName)
                .SetColumns(u => u.DistributionAmount == input.DistributionAmount)
                .SetColumns(u => u.DistributionRatio == input.DistributionRatio)
                .SetColumns(u => u.DistributionType == input.DistributionType)
                .SetColumns(u => u.DistributionStatus == input.DistributionStatus)
                .SetColumns(u => u.DistributionTime == input.DistributionTime)
                .SetColumns(u => u.DistributionDesc == input.DistributionDesc)
                .SetColumns(u => u.Remark == input.Remark)
                .Where(u => u.Id == input.Id)
                .ExecuteCommandAsync();
            if (num == 0) throw Oops.Bah("更新失败");
        }
    }
}
