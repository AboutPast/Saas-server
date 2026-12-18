using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Furion.FriendlyException;
using Magic.Application.Entity;
using Magic.Application.Enum;
using Magic.Application.Service.QuotaManagement.Dto;
using Magic.Core;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using MiniExcelLibs;
using SqlSugar;
using System.IO;
using System.Threading.Tasks;

namespace Magic.Application.Service.QuotaManagement
{
    /// <summary>
    /// 配额管理
    /// </summary>
    [ApiDescriptionSettings("Application", Name = "QuotaManagement")]
    public class QuotaManagementService : IQuotaManagementService, IDynamicApiController, ITransient
    {
    private readonly SqlSugarRepository<Entity.QuotaManagement> _quotaRep;

    public QuotaManagementService(SqlSugarRepository<Entity.QuotaManagement> quotaRep)
        {
            _quotaRep = quotaRep;
        }

        /// <summary>
        /// 获取配额管理列表
        /// </summary>
        [HttpGet("/quota/get")]
        public async Task<dynamic> GetQuotaManagementAsync([FromQuery] GetQuotaManagementInput input)
        {
            var quotas = await _quotaRep.Context.Queryable<Entity.QuotaManagement>()
                .WhereIF(!string.IsNullOrEmpty(input.ChannelId), u => u.ChannelId.Contains(input.ChannelId))
                .WhereIF(input.QuotaType != null, u => u.QuotaType == input.QuotaType)
                .WhereIF(input.Status != null, u => u.Status == input.Status)
                .WhereIF(!input.DateTime.IsNullOrZero(), u => u.CreatedTime.Value.Date == input.DateTime.Value.Date)
                .OrderByDescending(u => u.CreatedTime.Value)
                .Select(u => new QuotaManagementOutput
                {
                    Id = u.Id,
                    ProductId = u.ProductId,
                    ChannelId = u.ChannelId,
                    QuotaType = u.QuotaType,
                    QuotaCount = u.QuotaCount,
                    UsedCount = u.UsedCount,
                    AvailableQuota = u.QuotaCount - u.UsedCount,
                    UsageRate = u.QuotaCount > 0 ? Math.Round((decimal)u.UsedCount / u.QuotaCount * 100, 2) : 0,
                    StartTime = u.StartTime,
                    EndTime = u.EndTime,
                    Status = u.Status,
                    Remark = u.Remark,
                    CreatedTime = u.CreatedTime,
                    UpdatedTime = u.UpdatedTime
                })
                .ToPagedListAsync(input.PageNo, input.PageSize);
            return quotas.XnPagedResult();
        }

        /// <summary>
        /// 添加配额管理
        /// </summary>
        [HttpPost("/quota/add")]
        public async Task AddQuotaManagementAsync(AddQuotaManagementInput input)
        {
            var quota = input.Adapt<Entity.QuotaManagement>();
            quota.Status = ChannelStatusEnum.Normal;
            quota.UsedCount = input.UsedCount ?? 0;
            await _quotaRep.InsertAsync(quota);
        }

        /// <summary>
        /// 删除配额管理
        /// </summary>
        [HttpPost("/quota/delete")]
        public async Task DeleteQuotaManagementAsync(DeleteQuotaManagementInput input)
        {
            var quota = await _quotaRep.FirstOrDefaultAsync(u => u.Id == input.Id);
            if (quota == null) throw Oops.Bah("配额管理记录不存在");
            await _quotaRep.DeleteAsync(quota);
        }

        /// <summary>
        /// 根据id查询配额管理详情
        /// </summary>
        [HttpPost("/quota/detail")]
        public async Task<dynamic> QuotaManagementDetailAsync(QuotaManagementDetailInput input)
        {
            var quota = await _quotaRep.Context.Queryable<Entity.QuotaManagement>()
                .Where(u => u.Id == input.Id)
                .Select<QuotaManagementOutput>()
                .FirstAsync();
            return quota;
        }

        /// <summary>
        /// 修改配额管理
        /// </summary>
        [HttpPost("/quota/update")]
        public async Task UpdateQuotaManagementAsync(UpdateQuotaManagementInput input)
        {
            var num = await _quotaRep.AsUpdateable()
                .SetColumns(u => u.ProductId == input.ProductId)
                .SetColumns(u => u.ChannelId == input.ChannelId)
                .SetColumns(u => u.QuotaType == input.QuotaType)
                .SetColumns(u => u.QuotaCount == input.QuotaCount)
                .SetColumns(u => u.UsedCount == input.UsedCount)
                .SetColumns(u => u.StartTime == input.StartTime)
                .SetColumns(u => u.EndTime == input.EndTime)
                .SetColumns(u => u.Status == input.Status)
                .SetColumns(u => u.Remark == input.Remark)
                .Where(u => u.Id == input.Id)
                .ExecuteCommandAsync();
            if (num == 0) throw Oops.Bah("更新失败");
        }

        /// <summary>
        /// 导出配额管理数据
        /// </summary>
        [HttpPost("/quota/export")]
        public async Task<IActionResult> ExportQuotaManagementAsync(ExportQuotaManagementInput input)
        {
            var quotas = await _quotaRep.Context.Queryable<Entity.QuotaManagement>()
                .WhereIF(!string.IsNullOrEmpty(input.ChannelId), u => u.ChannelId.Contains(input.ChannelId))
                .WhereIF(input.QuotaType != null, u => u.QuotaType == input.QuotaType)
                .WhereIF(input.Status != null, u => u.Status == input.Status)
                .WhereIF(!input.DateTime.IsNullOrZero(), u => u.CreatedTime.Value.Date == input.DateTime.Value.Date)
                .WhereIF(input.Id != null && input.Id.Count != 0, u => input.Id.Contains(u.Id))
                .Select(u => new Entity.QuotaManagement
                {
                    ProductId = u.ProductId,
                    ChannelId = u.ChannelId,
                    //QuotaTypeText = u.QuotaType.GetDescription(),
                    QuotaCount = u.QuotaCount,
                    UsedCount = u.UsedCount,
                    StartTime = u.StartTime,
                    EndTime = u.EndTime,
                    //StatusText = u.Status.GetDescription(),
                    Remark = u.Remark,
                    CreatedTime = u.CreatedTime,
                    UpdatedTime = u.UpdatedTime
                })
                .ToListAsync();
            if (!quotas.Any())
                throw Oops.Bah("没有数据");
            var memoryStream = new MemoryStream();
            memoryStream.SaveAs(quotas);
            memoryStream.Seek(0, SeekOrigin.Begin);
            return await Task.FromResult(new FileStreamResult(memoryStream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
            {
                FileDownloadName = "配额管理数据.xlsx"
            });
        }

        /// <summary>
        /// 生成配额ID
        /// </summary>
        private string GenerateQuotaId()
        {
            return $"QT{DateTime.Now:yyyyMMddHHmmss}{new Random().Next(1000, 9999)}";
        }
    }
}
