using Magic.Application.Entity;
using Magic.Application.Plugins.Dxjd;
using Magic.Application.Plugins.Dxjd.Dto;
using Magic.Application.Service.MarketingChannel.Dto;
using Magic.Application.Service.Merchant;
using Microsoft.Extensions.Logging;

namespace Magic.Application.Service.MarketingChannel
{
    /// <summary>
    /// 商品渠道管理
    /// </summary>
    [ApiDescriptionSettings("Application", Name = "Channel")]
    public class ChannelService : IChannelService, IDynamicApiController, ITransient
    {
        private readonly SqlSugarRepository<Channel> _channelRep;
        private readonly IDxjdFundsApi _dxjdFundsApi;
        private readonly IMerchantService _merchantService;
        private readonly ILogger<ChannelService> _logger;

        public ChannelService(SqlSugarRepository<Channel> channelRep,
            IDxjdFundsApi dxjdFundsApi,
            IMerchantService merchantService,
            ILogger<ChannelService> logger)
        {
            _channelRep = channelRep;
            _dxjdFundsApi = dxjdFundsApi;
            _logger = logger;
            _merchantService = merchantService;
        }

        /// <summary>
        /// 获取渠道列表
        /// </summary>
        [HttpGet("/channel/get")]
        public async Task<dynamic> GetChannelAsync([FromQuery] GetChannelInput input)
        {
            var channels = await _channelRep.Context.Queryable<Channel>()
                .WhereIF(!string.IsNullOrEmpty(input.Id), u => u.Id == input.Id)
                .WhereIF(!string.IsNullOrEmpty(input.Name), u => u.Name.Contains(input.Name))
                .WhereIF(input.Enable != null, u => u.Enable == input.Enable)
                .WhereIF(!input.DateTime.IsNullOrZero(), u => u.CreatedTime.Value.Date == input.DateTime.Value.Date)
                .OrderByDescending(u => u.CreatedTime.Value)
                .Select<ChannelOutput>()
                .ToPagedListAsync(input.PageNo, input.PageSize);
            return channels.XnPagedResult();
        }

        /// <summary>
        /// 添加渠道
        /// </summary>
        [HttpPost("/channel/add")]
        public async Task AddChannelAsync(CreateGoodsChannelInput input)
        {
            var result = await _dxjdFundsApi.CreateGoodsChannel(input);

            if (!result.Success)
            {
                _logger.LogError("添加商品渠道失败 {0} {1}", result.Message, JSON.Serialize(input));
                throw Oops.Bah("添加商品渠道失败 {0}", result.Message);
            }

            var channel = input.Adapt<Channel>();
            channel.Enable = 1;
            channel.Id = result.Data.Id;
            await _channelRep.InsertAsync(channel);
        }

        /// <summary>
        /// 删除渠道
        /// </summary>
        [HttpPost("/channel/delete")]
        public async Task DeleteChannelAsync(DeleteChannelInput input)
        {
            var channel = await _channelRep.FirstOrDefaultAsync(u => u.Id == input.Id);
            if (channel == null) throw Oops.Bah("渠道记录不存在");
            await _channelRep.DeleteAsync(channel);
        }

        /// <summary>
        /// 根据id查询渠道详情
        /// </summary>
        [HttpGet("/channel/detail/{id}")]
        public async Task<Channel> ChannelDetailAsync(string id)
        {
            var channel = await _channelRep.Queryable
                .Where(u => u.Id == id)
                //.Select<ChannelOutput>()
                .FirstAsync();
            return channel;
        }

        /// <summary>
        /// 修改渠道
        /// </summary>
        [HttpPost("/channel/update")]
        public async Task UpdateChannel(UpdateGoodsChannelInput input)
        {
            var channel = _channelRep.Single(input.Id);

            if (channel == null)
            {
                throw Oops.Bah("不存在此商品渠道");
            }

            var result = await _dxjdFundsApi.UpdateGoodsChannel(input);

            if (!result.Success)
            {
                _logger.LogError("修改商品渠道失败 {0} {1}", result.Message, JSON.Serialize(input));
                throw Oops.Bah("修改商品渠道失败 {0}", result.Message);
            }

            channel = input.Adapt(channel);
            await _channelRep.UpdateAsync(channel);
        }

        /// <summary>
        /// 导出渠道数据
        /// </summary>
        [HttpPost("/channel/export")]
        public async Task<IActionResult> ExportChannelAsync(ExportChannelInput input)
        {
            var channels = await _channelRep.Context.Queryable<Channel>()
                .WhereIF(!string.IsNullOrEmpty(input.Id), u => u.Id == input.Id)
                .WhereIF(!string.IsNullOrEmpty(input.Name), u => u.Name.Contains(input.Name))
                .WhereIF(input.Enable != null, u => u.Enable == input.Enable)
                .WhereIF(!input.DateTime.IsNullOrZero(), u => u.CreatedTime.Value.Date == input.DateTime.Value.Date)
                .WhereIF(input.Id != null && input.Ids.Count != 0, u => input.Id.Contains(u.Id))
                .Select(u => new Channel
                {
                    Id = u.Id,
                    Name = u.Name,
                    Description = u.Description,
                    Index = u.Index,
                    FeatureCode = u.FeatureCode,
                    Remark = u.Remark,
                    Enable = u.Enable,
                    EnableText = u.EnableText,
                    CreatedTime = u.CreatedTime,
                    UpdatedTime = u.UpdatedTime
                })
                .ToListAsync();
            if (!channels.Any())
                throw Oops.Bah("没有数据");
            var memoryStream = new MemoryStream();
            memoryStream.SaveAs(channels);
            memoryStream.Seek(0, SeekOrigin.Begin);
            return await Task.FromResult(new FileStreamResult(memoryStream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
            {
                FileDownloadName = "商品渠道数据.xlsx"
            });
        }
    }
}
