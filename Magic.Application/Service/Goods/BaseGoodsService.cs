using Magic.Application.Entity;
using Magic.Application.Plugins.Dxjd;
using Magic.Application.Plugins.Dxjd.Dto;
using Magic.Application.Service.BaseGoodsService;
using Magic.Application.Service.BaseGoodsService.Dto;
using Microsoft.Extensions.Logging;

/// <summary>
/// 基础商品管理
/// </summary>
[ApiDescriptionSettings("Application", Name = "BaseGoods")]
public class BaseGoodsService : IBaseGoodsService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<BaseGoods> _baseGoodsRep;
    private readonly SqlSugarRepository<Product> _productRep;
    private readonly SqlSugarRepository<BaseGoodsProduct> _baseGoodsProductRep;
    private readonly ISysFileService _sysFileService;
    private readonly IDxjdFundsApi _dxjdFundsApi;
    private readonly ILogger<BaseGoodsService> _logger;

    public BaseGoodsService(SqlSugarRepository<BaseGoods> baseGoodsRep,
            ISysFileService sysFileService,
            IDxjdFundsApi dxjdFundsApi,
            ILogger<BaseGoodsService> logger,
            SqlSugarRepository<Product> productRep,
            SqlSugarRepository<BaseGoodsProduct> baseGoodsProductRep)
    {
        _baseGoodsRep = baseGoodsRep;
        _dxjdFundsApi = dxjdFundsApi;
        _logger = logger;
        _sysFileService = sysFileService;
        _productRep = productRep;
        _baseGoodsProductRep = baseGoodsProductRep;
    }

    /// <summary>
    /// 获取基础商品列表
    /// </summary>
    [HttpGet("/basegoods/get")]
    public async Task<dynamic> GetBaseGoods([FromQuery] GetBaseGoodsInput input)
    {
        var goods = await _baseGoodsRep.Queryable
            .WhereIF(!string.IsNullOrEmpty(input.Id), u => u.Id == input.Id)
            .WhereIF(!string.IsNullOrEmpty(input.Title), u => u.Title.Contains(input.Title))
            .WhereIF(input.Status != null, u => u.Status == input.Status)
            .WhereIF(!input.DateTime.IsNullOrZero(), u => u.CreatedTime.Value.Date == input.DateTime.Value.Date)
            .OrderByDescending(u => u.CreatedTime)
            //.Select<GoodsOutput>()
            .ToPagedListAsync(input.PageNo, input.PageSize);
        return goods.XnPagedResult();
    }

    /// <summary>
    /// 添加基础商品
    /// </summary>
    [HttpPost("/basegoods/add")]
    public async Task AddBaseGoods(AddBaseGoodsInput input)
    {
        if (input.Products == null || input.Products.Length == 0)
        {
            throw Oops.Bah("必须有关联产品");
        }

        //var lst = new List<BaseGoodsProduct>();
        //var productIds = await _productRep.Queryable.Where(o => input.Products.Contains(o.Id) && o.Enable == 1).Select(o => o.Id).ToListAsync();

        //if (productIds.Count != input.Products.Length)
        //{
        //    throw Oops.Bah("关联产品必须都是启用状态");
        //}

        var baseGoods = input.Adapt<BaseGoods>();
        var ginput = new CreateGoodsInput
        {
            Description = input.Description,
            Index = input.Index,
            Introduction = input.Introduction,
            IsRepeat = input.IsRepeat,
            Price = input.Price,
            PriceLower = input.PriceLower,
            PriceUpper = input.PriceUpper,
            Products = input.Products,
            Remark = input.Remark,
            Status = input.Status,
            Title = input.Title,
            CoverImage = await _sysFileService.GetUrl(input.CoverImage),
            Images = await _sysFileService.GetUrls(input.Images)
        };

        var result = await _dxjdFundsApi.CreateGoods(ginput);

        if (!result.Success)
        {
            _logger.LogError("添加基础商品失败 {0} {1}", result.Message, JSON.Serialize(input));
            throw Oops.Bah("添加基础商品失败 {0}", result.Message);
        }

        baseGoods.Id = result.Data.Id;
        await _baseGoodsRep.InsertAsync(baseGoods);

        var products = input.Products.Select(o => new BaseGoodsProduct
        {
            BaseGoodsId = baseGoods.Id,
            ProductId = o
        });
        
        await _baseGoodsProductRep.InsertAsync(products);
    }

    /// <summary>
    /// 删除基础商品
    /// </summary>
    [HttpPost("/basegoods/delete")]
    public async Task DeleteBaseGoods(DeleteBaseGoodsInput input)
    {
        var goods = await _baseGoodsRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        if (goods == null) throw Oops.Bah("基础商品记录不存在");
        await _baseGoodsRep.DeleteAsync(goods);
    }

    /// <summary>
    /// 根据id查询基础商品详情
    /// </summary>
    [HttpGet("/basegoods/detail/{id}")]
    public async Task<object> BaseGoodsDetail(string id)
    {
        var goods = await _baseGoodsRep.Queryable
            .Where(u => u.Id == id)
            .Includes(u => u.ProductList)
            .FirstAsync();
        return goods;
    }

    /// <summary>
    /// 修改基础商品
    /// </summary>
    [HttpPost("/basegoods/update")]
    public async Task UpdateBaseGoods(AddBaseGoodsInput input)
    {
        if (input.Products == null || input.Products.Length == 0)
        {
            throw Oops.Bah("必须有关联产品");
        }

        var baseGoods = input.Adapt<BaseGoods>();
        var ginput = new UpdateDxjdGoodsInput
        {
            Id = input.Id,
            Description = input.Description,
            Index = input.Index,
            Introduction = input.Introduction,
            IsRepeat = input.IsRepeat,
            Price = input.Price,
            PriceLower = input.PriceLower,
            PriceUpper = input.PriceUpper,
            Products = input.Products,
            Remark = input.Remark,
            Status = input.Status,
            Title = input.Title,
            CoverImage = await _sysFileService.GetUrl(input.CoverImage),
            Images = await _sysFileService.GetUrls(input.Images)
        };

        var result = await _dxjdFundsApi.UpdateGoods(ginput);

        if (!result.Success)
        {
            _logger.LogError("修改基础商品失败 {0} {1}", result.Message, JSON.Serialize(input));
            throw Oops.Bah("修改基础商品失败 {0}", result.Message);
        }

        try
        {
            await _baseGoodsRep.Ado.BeginTranAsync();
            await _baseGoodsRep.UpdateAsync(baseGoods);

            var products = input.Products.Select(o => new BaseGoodsProduct
            {
                BaseGoodsId = baseGoods.Id,
                ProductId = o
            });

            await _baseGoodsProductRep.DeleteAsync(o => o.BaseGoodsId == baseGoods.Id);
            await _baseGoodsProductRep.InsertAsync(products);
            await _baseGoodsRep.Ado.CommitTranAsync();
        }
        catch (Exception e)
        {
            _logger.LogError(e, "修改基础商品失败 {0}", JSON.Serialize(input));
            await _baseGoodsRep.Ado.RollbackTranAsync();
            throw Oops.Bah("修改基础商品失败 {0}", e.Message);
        }
    }

    /// <summary>
    /// 修改基础商品上下架状态
    /// </summary>
    [HttpPost("/basegoods/status")]
    public async Task UpdateGoodsStatus(UpdateGoodsStatusInput input)
    {
        var goods = await _baseGoodsRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        if (goods == null) throw Oops.Bah("基础商品记录不存在");

        var result = await _dxjdFundsApi.UpdateGoodsStatus(input);

        if (!result.Success)
        {
            _logger.LogError("修改基础商品上下架状态失败 {0} {1}", result.Message, JSON.Serialize(input));
            throw Oops.Bah("修改基础商品上下架状态失败 {0}", result.Message);
        }

        await _baseGoodsRep.AsUpdateable()
            .SetColumns(u => u.Status, input.Status)
            .Where(u => u.Id == input.Id)
            .ExecuteCommandAsync();
    }

    /// <summary>
    /// 导出基础商品数据
    /// </summary>
    [HttpPost("/basegoods/export")]
    public async Task<IActionResult> ExportBaseGoods(GetBaseGoodsInput input)
    {
        var goods = await _baseGoodsRep.Queryable
            .WhereIF(!string.IsNullOrEmpty(input.Id), u => u.Id == input.Id)
            .WhereIF(!string.IsNullOrEmpty(input.Title), u => u.Title.Contains(input.Title))
            .WhereIF(input.Status != null, u => u.Status == input.Status)
            .WhereIF(!input.DateTime.IsNullOrZero(), u => u.CreatedTime.Value.Date == input.DateTime.Value.Date)
            .ToListAsync();
        if (!goods.Any())
            throw Oops.Bah("没有数据");
        var memoryStream = new MemoryStream();
        memoryStream.SaveAs(goods);
        memoryStream.Seek(0, SeekOrigin.Begin);
        return await Task.FromResult(new FileStreamResult(memoryStream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
        {
            FileDownloadName = "基础商品数据.xlsx"
        });
    }
}
