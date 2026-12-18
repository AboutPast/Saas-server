using Furion.LinqBuilder;
using Magic.Application.Entity;
using Magic.Application.Plugins.Dxjd;
using Magic.Application.Plugins.Dxjd.Dto;
using Magic.Application.Service.GoodsService.Dto;
using Magic.Application.Service.Merchant;
using Microsoft.Extensions.Logging;

namespace Magic.Application.Service.GoodsService
{
    /// <summary>
    /// 营销商品管理
    /// </summary>
    [ApiDescriptionSettings("Application", Name = "Goods")]
    public class GoodsService : IGoodsService, IDynamicApiController, ITransient
    {
        private readonly SqlSugarRepository<Goods> _goodsRep;
        private readonly SqlSugarRepository<BaseGoods> _baseGoodsRep;
        private readonly SqlSugarRepository<Channel> _channelRep;
        private readonly IDxjdFundsApi _dxjdFundsApi;
        private readonly IMerchantService _merchantService;
        private readonly ISysFileService _sysFileService;
        private readonly ILogger<GoodsService> _logger;

        public GoodsService(SqlSugarRepository<Goods> goodsRep,
            SqlSugarRepository<Channel> channelRep,
            SqlSugarRepository<BaseGoods> baseGoodsRep,
            IDxjdFundsApi dxjdFundsApi,
            IMerchantService merchantService,
            ISysFileService sysFileService,
            ILogger<GoodsService> logger)
        {
            _goodsRep = goodsRep;
            _dxjdFundsApi = dxjdFundsApi;
            _merchantService = merchantService;
            _sysFileService = sysFileService;
            _channelRep = channelRep;
            _logger = logger;
            _baseGoodsRep = baseGoodsRep;
        }

        /// <summary>
        /// 获取营销商品列表
        /// </summary>
        [HttpGet("/goods/get")]
        public async Task<dynamic> GetGoods([FromQuery] GetGoodsInput input)
        {
            var goods = await _goodsRep.Queryable
                .WhereIF(!string.IsNullOrEmpty(input.Id), u => u.Id == input.Id)
                .WhereIF(!string.IsNullOrEmpty(value: input.ChannelId), u => u.ChannelId == input.ChannelId)
                .WhereIF(!string.IsNullOrEmpty(input.GoodsName), u => u.GoodsName.Contains(input.GoodsName))
                .WhereIF(input.Status != null, u => u.Status == input.Status)
                .WhereIF(!input.DateTime.IsNullOrZero(), u => u.CreatedTime.Value.Date == input.DateTime.Value.Date)
                .OrderByDescending(u => u.CreatedTime)
                //.Select<GoodsOutput>()
                .ToPagedListAsync(input.PageNo, input.PageSize);
            return goods.XnPagedResult();
        }

        /// <summary>
        /// 获取指定渠道的营销商品列表
        /// </summary>
        [HttpGet("/goods/getChannelGoods")]
        [StudentApi]
        public async Task<List<ChannelGoodsOutput>> GetChannelGoods(string channelName)
        {
            var goods = await _goodsRep.Queryable
                .InnerJoin<Channel>((g, c) => g.ChannelId == c.Id, CommonConst.DefaultDbName + ".channel")
                .Where((g, c) => c.Name == channelName && g.ShareBenefit != null && g.Status == GoodsStatusEnum.OnShelf)
                .OrderByDescending(g => g.Index)
                .Select<ChannelGoodsOutput>()
                .ToListAsync();

            foreach (var item in goods)
            {
                var urls = await _sysFileService.GetUrls(item.CoverImage);
                item.CoverImage = string.Join(',', urls);
                urls = await _sysFileService.GetUrls(item.Images);
                item.Images = string.Join(',', urls);
            }

            return goods;
        }

        /// <summary>
        /// 添加营销商品
        /// </summary>
        [HttpPost("/goods/add")]
        public async Task AddGoods(AddGoodsInput input)
        {
            var channel = _channelRep.Single(input.ChannelId);

            if (channel == null || channel.Enable != 1)
            {
                throw Oops.Bah("所属渠道不存在或非启用状态");
            }

            var baseGoods = _baseGoodsRep.Single(input.BaseGoodsId);

            if (baseGoods == null || baseGoods.Status != GoodsStatusEnum.OnShelf)
            {
                throw Oops.Bah("所属基础商品不存在或非启用状态");
            }

            var goodsInput = input.Adapt<CreateMarketingGoodsInput>();
            goodsInput.GoodsChannel = input.ChannelId;
            goodsInput.Goods = input.BaseGoodsId;
            goodsInput.CoverImage = await _sysFileService.GetUrl(input.CoverImage);
            goodsInput.Images = await _sysFileService.GetUrls(input.Images);

            var result = await _dxjdFundsApi.CreateMarketingGoods(goodsInput);

            if (!result.Success)
            {
                _logger.LogError("添加营销商品失败 {0} {1}", result.Message, JSON.Serialize(input));
                throw Oops.Bah("添加营销商品失败 {0}", result.Message);
            }

            var goods = input.Adapt<Goods>();
            goods.Id = result.Data.Id;
            goods.Status = GoodsStatusEnum.OffShelf;
            await _goodsRep.InsertAsync(goods);
        }

        /// <summary>
        /// 删除营销商品
        /// </summary>
        [HttpPost("/goods/delete")]
        public async Task DeleteGoods(DeleteGoodsInput input)
        {
            var goods = await _goodsRep.FirstOrDefaultAsync(u => u.Id == input.Id);
            if (goods == null) throw Oops.Bah("营销商品记录不存在");
            await _goodsRep.DeleteAsync(goods);
        }

        /// <summary>
        /// 根据id查询营销商品详情
        /// </summary>
        [HttpGet("/goods/detail/{id}")]
        public async Task<dynamic> GoodsDetail(string id)
        {
            var goods = await _goodsRep.Queryable
                .Where(u => u.Id == id)
                //.Select<GoodsOutput>()
                .FirstAsync();

            //if (goods != null && goods.ShareBenefit.IsNullOrEmpty() == false)
            //{
            //    goods.ShareBenefitInfo = JSON.Deserialize<CreateMarketingGoodsShareInput>(goods.ShareBenefit);
            //    goods.ShareBenefit = null;
            //}

            return goods;
        }

        /// <summary>
        /// 修改营销商品
        /// </summary>
        [HttpPost("/goods/update")]
        public async Task UpdateGoods(UpdateGoodsInput input)
        {
            var goods = _goodsRep.Single(input.Id);

            if (goods == null || goods.Status != GoodsStatusEnum.OnShelf)
            {
                throw Oops.Bah("不存在此商品或非启用状态");
            }

            //var channel = _channelRep.Single(input.ChannelId);

            //if (channel == null || channel.Enable != 1)
            //{
            //    throw Oops.Bah("所属渠道不存在或非启用状态");
            //}

            //var baseGoods = _baseGoodsRep.Single(input.BaseGoodsId);

            //if (baseGoods == null || baseGoods.Status != GoodsStatusEnum.OnShelf)
            //{
            //    throw Oops.Bah("所属基础商品不存在或非启用状态");
            //}

            //var merchant = await _merchantService.MerchantDetailAsync();

            //if (merchant == null)
            //{
            //    throw Oops.Bah("请先开通商户");
            //}

            //if (merchant.SignTime == null)
            //{
            //    throw Oops.Bah("请先签约商户");
            //}

            var goodsInput = input.Adapt<UpdateMarketingGoodsInput>();
            goodsInput.GoodsChannel = input.ChannelId;
            goodsInput.CoverImage = await _sysFileService.GetUrl(input.CoverImage);
            goodsInput.Images = await _sysFileService.GetUrls(input.Images);

            var result = await _dxjdFundsApi.UpdateMarketingGoods(goodsInput);

            if (!result.Success)
            {
                _logger.LogError("修改营销商品失败 {0} {1}", result.Message, JSON.Serialize(input));
                throw Oops.Bah("修改营销商品失败 {0}", result.Message);
            }

            goods = input.Adapt(goods);
            //goods.Status = GoodsStatusEnum.OffShelf;
            await _goodsRep.UpdateAsync(goods);
        }

        /// <summary>
        /// 修改营销商品上下架状态
        /// </summary>
        [HttpPost("/goods/status")]
        public async Task UpdateGoodsStatus(UpdateGoodsStatusInput input)
        {
            var goods = await _goodsRep.FirstOrDefaultAsync(u => u.Id == input.Id);
            if (goods == null) throw Oops.Bah("营销商品记录不存在");

            if (input.Status == GoodsStatusEnum.OnShelf && goods.ShareBenefit.IsNullOrEmpty())
            {
                throw Oops.Bah("请配置分成信息后再上架");
            }

            var result = await _dxjdFundsApi.UpdateMarketingGoodsStatus(input);
            if (!result.Success)
            {
                _logger.LogError("修改营销商品上下架状态失败 {0} {1}", result.Message, JSON.Serialize(input));
                throw Oops.Bah("修改营销商品上下架状态失败 {0}", result.Message);
            }

            await _goodsRep.AsUpdateable()
                .SetColumns(u => u.Status, input.Status)
                .Where(u => u.Id == input.Id)
                .ExecuteCommandAsync();
        }

        /// <summary>
        /// 创建营销商品分成信息
        /// </summary>
        /// <param name="input">分成信息</param>
        /// <returns>商品ID</returns>
        [HttpPost("/goods/setShareBenefit")]
        public async Task SetShareBenefit([FromBody] CreateMarketingGoodsShareInput input)
        {
            if (input.Members == null || input.Members.Length == 0)
            {
                throw Oops.Bah("未设置分成信息");
            }

            var goods = _goodsRep.Single(input.GoodsId);

            if (goods == null)
            {
                throw Oops.Bah("不存在此商品");
            }

            if (input.Members.All(o => o.ShareType == 2))
            {
                if (input.Members.Sum(o => o.ShareValue) != 10000)
                {
                    throw Oops.Bah("总分成比例必须是100%");
                }
            }
            else if (input.Members.All(o => o.ShareType == 1))
            {
                if (input.Members.Sum(o => o.ShareValue) != goods.Price)
                {
                    throw Oops.Bah("总分成金额必须等于商品价格");
                }
            }
            else
            {
                throw Oops.Bah("分成金额类型必须全部一样");
            }

            if (input.Members.Count(o => o.DynamicRecipient == 1) != 1)
            {
                throw Oops.Bah("动态接受方必须有且只能有一个");
            }

            if (goods.ShareBenefit.IsNullOrEmpty())
            {
                var result = await _dxjdFundsApi.CreateMarketingGoodsShare(input);

                if (!result.Success)
                {
                    _logger.LogError("创建营销商品分成信息失败 {0} {1}", result.Message, JSON.Serialize(input));
                    throw Oops.Bah("创建营销商品分成信息失败 {0}", result.Message);
                }
            }
            else
            {
                var upInput = input.Adapt<UpdateMarketingGoodsShareInput>();
                upInput.Id = input.GoodsId;
                var upResult = await _dxjdFundsApi.UpdateMarketingGoodsShare(upInput);

                if (!upResult.Success)
                {
                    _logger.LogError("修改营销商品分成信息失败 {0} {1}", upResult.Message, JSON.Serialize(input));
                    throw Oops.Bah("修改营销商品分成信息失败 {0}", upResult.Message);
                }
            }

            var shareBenefit = JSON.Serialize(input);
            await _goodsRep.AsUpdateable()
                .SetColumns(u => u.ShareBenefit, shareBenefit)
                .Where(u => u.Id == input.GoodsId)
                .ExecuteCommandAsync();
        }

        /// <summary>
        /// 导出营销商品数据
        /// </summary>
        [HttpPost("/goods/export")]
        public async Task<IActionResult> ExportGoods(ExportGoodsInput input)
        {
            var goods = await _goodsRep.Queryable
                .WhereIF(!string.IsNullOrEmpty(input.Id), u => u.Id == input.Id)
                .WhereIF(!string.IsNullOrEmpty(value: input.ChannelId), u => u.ChannelId == input.ChannelId)
                .WhereIF(!string.IsNullOrEmpty(input.GoodsName), u => u.GoodsName.Contains(input.GoodsName))
                .WhereIF(input.Status != null, u => u.Status == input.Status)
                .WhereIF(!input.DateTime.IsNullOrZero(), u => u.CreatedTime.Value.Date == input.DateTime.Value.Date)
                .WhereIF(input.Ids != null && input.Ids.Count != 0, u => input.Ids.Contains(u.Id))
                //.Select(u => new Goods
                //{
                //    GoodsId = u.GoodsId,
                //    MarketStore = u.MarketStore,
                //    GoodsChannel = u.GoodsChannel,
                //    GoodsName = u.GoodsName,
                //    GoodsTitle = u.GoodsTitle,
                //    Description = u.Description,
                //    Introduction = u.Introduction,
                //    Goods = u.Goods,
                //    Price = u.Price,
                //    PriceUpper = u.PriceUpper,
                //    PriceLower = u.PriceLower,
                //    Index = u.Index,
                //    Remark = u.Remark,
                //    AppleGoodsId = u.AppleGoodsId,
                //    StatusText = (GoodsStatusEnum)u.Status,
                //    CreatedTime = u.CreatedTime,
                //    UpdatedTime = u.UpdatedTime
                //})
                .ToListAsync();
            if (!goods.Any())
                throw Oops.Bah("没有数据");
            var memoryStream = new MemoryStream();
            memoryStream.SaveAs(goods);
            memoryStream.Seek(0, SeekOrigin.Begin);
            return await Task.FromResult(new FileStreamResult(memoryStream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
            {
                FileDownloadName = "营销商品数据.xlsx"
            });
        }
    }
}
