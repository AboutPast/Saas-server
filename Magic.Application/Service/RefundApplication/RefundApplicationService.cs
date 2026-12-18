using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Furion.FriendlyException;
using Magic.Application.Entity;
using Magic.Application.Enum;
using Magic.Application.Service.RefundApplication.Dto;
using Magic.Core;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using System.Threading.Tasks;

namespace Magic.Application.Service.RefundApplication
{
    [ApiDescriptionSettings("Application", Name = "Refund")]
    public class RefundApplicationService : IRefundApplicationService, IDynamicApiController, ITransient
    {
        private readonly SqlSugarRepository<Entity.RefundApplication> _refundRep;

        public RefundApplicationService(SqlSugarRepository<Entity.RefundApplication> refundRep)
        {
            _refundRep = refundRep;
        }

        [HttpGet("/refund/get")]
        public async Task<dynamic> GetRefundAsync([FromQuery] GetRefundApplicationInput input)
        {
            var refunds = await _refundRep.Context.Queryable<Entity.RefundApplication>()
                .WhereIF(!string.IsNullOrEmpty(input.RefundNo), u => u.RefundNo.Contains(input.RefundNo))
                .WhereIF(!string.IsNullOrEmpty(input.OrderNo), u => u.OrderNo.Contains(input.OrderNo))
                .WhereIF(!string.IsNullOrEmpty(input.ChannelId), u => u.ChannelId.Contains(input.ChannelId))
                .WhereIF(!string.IsNullOrEmpty(input.ChannelName), u => u.ChannelName.Contains(input.ChannelName))
                .WhereIF(!string.IsNullOrEmpty(input.UserId), u => u.UserId.Contains(input.UserId))
                .WhereIF(input.RefundStatus != null, u => u.RefundStatus == input.RefundStatus)
                .WhereIF(input.RefundType != null, u => u.RefundType == input.RefundType)
                .WhereIF(!input.RefundTime.IsNullOrZero(), u => u.RefundTime.Value.Date == input.RefundTime.Value.Date)
                .OrderByDescending(u => u.CreatedTime)
                .Select(u => new RefundApplicationOutput
                {
                    Id = u.Id,
                    RefundNo = u.RefundNo,
                    OrderNo = u.OrderNo,
                    ChannelId = u.ChannelId,
                    ChannelName = u.ChannelName,
                    UserId = u.UserId,
                    UserName = u.UserName,
                    RefundAmount = u.RefundAmount,
                    RefundType = u.RefundType,
                    RefundStatus = u.RefundStatus,
                    //RefundStatusText = u.RefundStatus.GetDescription(),
                    RefundReason = u.RefundReason,
                    AuditPerson = u.AuditPerson,
                    AuditTime = u.AuditTime,
                    AuditRemark = u.AuditRemark,
                    RefundTime = u.RefundTime,
                    Remark = u.Remark,
                    CreatedTime = u.CreatedTime,
                    UpdatedTime = u.UpdatedTime
                })
                .ToPagedListAsync(input.PageNo, input.PageSize);
            return refunds.XnPagedResult();
        }

        [HttpPost("/refund/add")]
        public async Task AddRefundAsync(AddRefundApplicationInput input)
        {
            var refund = input.Adapt<Entity.RefundApplication>();
            refund.CreatedTime = System.DateTime.Now;
            await _refundRep.InsertAsync(refund);
        }

        [HttpPost("/refund/delete")]
        public async Task DeleteRefundAsync(DeleteRefundApplicationInput input)
        {
            var refund = await _refundRep.FirstOrDefaultAsync(u => u.Id == input.Id);
            if (refund == null) throw Oops.Bah("退款记录不存在");
            await _refundRep.DeleteAsync(refund);
        }

        [HttpPost("/refund/detail")]
        public async Task<dynamic> RefundDetailAsync(RefundApplicationDetailInput input)
        {
            var refund = await _refundRep.Context.Queryable<Entity.RefundApplication>()
                .Where(u => u.Id == input.Id)
                .Select<RefundApplicationOutput>()
                .FirstAsync();
            return refund;
        }

        [HttpPost("/refund/update")]
        public async Task UpdateRefundAsync(UpdateRefundApplicationInput input)
        {
            var num = await _refundRep.AsUpdateable()
                .SetColumns(u => u.RefundNo == input.RefundNo)
                .SetColumns(u => u.OrderNo == input.OrderNo)
                .SetColumns(u => u.ChannelId == input.ChannelId)
                .SetColumns(u => u.ChannelName == input.ChannelName)
                .SetColumns(u => u.UserId == input.UserId)
                .SetColumns(u => u.UserName == input.UserName)
                .SetColumns(u => u.RefundAmount == input.RefundAmount)
                .SetColumns(u => u.RefundType == input.RefundType)
                .SetColumns(u => u.RefundStatus == input.RefundStatus)
                .SetColumns(u => u.RefundReason == input.RefundReason)
                .SetColumns(u => u.AuditPerson == input.AuditPerson)
                .SetColumns(u => u.AuditTime == input.AuditTime)
                .SetColumns(u => u.AuditRemark == input.AuditRemark)
                .SetColumns(u => u.RefundTime == input.RefundTime)
                .SetColumns(u => u.Remark == input.Remark)
                .Where(u => u.Id == input.Id)
                .ExecuteCommandAsync();
            if (num == 0) throw Oops.Bah("更新失败");
        }
    }
}
