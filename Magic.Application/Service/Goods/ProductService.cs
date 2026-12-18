using Furion.DependencyInjection;
using Furion.DynamicApiController;
using Furion.FriendlyException;
using Magic.Application.Entity;
using Magic.Application.Enum;
using Magic.Application.Plugins.Dxjd;
using Magic.Application.Plugins.Dxjd.Dto;
using Magic.Application.Service.Product;
using Magic.Application.Service.Product.Dto;
using Magic.Core;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MiniExcelLibs;
using SqlSugar;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

/// <summary>
/// 产品管理
/// </summary>
[ApiDescriptionSettings("Application", Name = "Product")]
public class ProductService : IProductService, IDynamicApiController, ITransient
{
    private readonly SqlSugarRepository<Product> _productRep;
    private readonly IDxjdFundsApi _dxjdFundsApi;
    private readonly ILogger<ProductService> _logger;

    public ProductService(SqlSugarRepository<Product> productRep,
            IDxjdFundsApi dxjdFundsApi,
            ILogger<ProductService> logger)
    {
        _productRep = productRep;
        _dxjdFundsApi = dxjdFundsApi;
        _logger = logger;
    }

    /// <summary>
    /// 获取产品列表
    /// </summary>
    [HttpGet("/product/get")]
    public async Task<object> GetProduct([FromQuery] GetProductInput input)
    {
        var products = await _productRep.Context.Queryable<Product>()
            .WhereIF(!string.IsNullOrEmpty(input.Id), u => u.Id == input.Id)
            .WhereIF(!string.IsNullOrEmpty(input.Name), u => u.Name.Contains(input.Name))
            .WhereIF(input.Type != null, u => u.Type == input.Type)
            .WhereIF(input.UseModel != null, u => u.UseModel == input.UseModel)
            .WhereIF(input.Enable > 0, u => u.Enable == input.Enable)
            .WhereIF(!input.DateTime.IsNullOrZero(), u => u.CreatedTime.Value.Date == input.DateTime.Value.Date)
            .OrderByDescending(u => u.CreatedTime.Value)
            //.Select<ProductOutput>()
            .ToPagedListAsync(input.PageNo, input.PageSize);
        return products.XnPagedResult();
    }

    /// <summary>
    /// 添加产品
    /// </summary>
    [HttpPost("/product/add")]
    public async Task AddProduct(AddProductInput input)
    {
        if (input.UseModel > 1 && input.UseValue == 0)
        {
            throw Oops.Bah("使用值不能为0");
        }

        var createProduct = input.Adapt<CreateProductInput>();
        var result = await _dxjdFundsApi.CreateProduct(createProduct);

        if (!result.Success)
        {
            _logger.LogError("添加产品失败 {0} {1}", result.Message, JSON.Serialize(input));
            throw Oops.Bah("添加产品失败 {0}", result.Message);
        }

        var product = input.Adapt<Product>();
        product.Id = result.Data.Id;
        product.Enable = 1;
        await _productRep.InsertAsync(product);
    }

    /// <summary>
    /// 删除产品
    /// </summary>
    [HttpPost("/product/delete")]
    public async Task DeleteProduct(DeleteProductInput input)
    {
        var product = await _productRep.FirstOrDefaultAsync(u => u.Id == input.Id);
        if (product == null) throw Oops.Bah("产品记录不存在");
        await _productRep.DeleteAsync(product);
    }

    /// <summary>
    /// 根据id查询产品详情
    /// </summary>
    [HttpGet("/product/detail/{id}")]
    public async Task<object> ProductDetail(string id)
    {
        var product = await _productRep.Context.Queryable<Product>()
            .Where(u => u.Id == id)
            //.Select<ProductOutput>()
            .FirstAsync();
        return product;
    }

    /// <summary>
    /// 修改产品
    /// </summary>
    [HttpPost("/product/update")]
    public async Task UpdateProduct(AddProductInput input)
    {
        if (input.UseModel > 1 && input.UseValue == 0)
        {
            throw Oops.Bah("使用值不能为0");
        }

        var createProduct = input.Adapt<CreateProductInput>();
        var result = await _dxjdFundsApi.UpdateProduct(createProduct);

        if (!result.Success)
        {
            _logger.LogError("修改产品失败 {0} {1}", result.Message, JSON.Serialize(input));
            throw Oops.Bah("修改产品失败 {0}", result.Message);
        }

        var product = input.Adapt<Product>();
        //product.Enable = 1;
        await _productRep.UpdateAsync(product);
    }

    /// <summary>
    /// 导出产品数据
    /// </summary>
    [HttpPost("/product/export")]
    public async Task<IActionResult> ExportProduct(GetProductInput input)
    {
        var products = await _productRep.Context.Queryable<Product>()
            .WhereIF(!string.IsNullOrEmpty(input.Id), u => u.Id == input.Id)
            .WhereIF(!string.IsNullOrEmpty(input.Name), u => u.Name.Contains(input.Name))
            .WhereIF(input.Type != null, u => u.Type == input.Type)
            .WhereIF(input.UseModel != null, u => u.UseModel == input.UseModel)
            .WhereIF(input.Enable > 0, u => u.Enable == input.Enable)
             .WhereIF(!input.DateTime.IsNullOrZero(), u => u.CreatedTime.Value.Date == input.DateTime.Value.Date)
             //.Select(u => new Product
             //{
             //    ProductId = u.ProductId,
             //    ProductName = u.ProductName,
             //    //ProductTypeText = u.ProductType.GetDescription(),
             //    //UnitText = u.Unit.GetDescription(),
             //    ValidityDays = u.ValidityDays,
             //    ApplicableModel = u.ApplicableModel,
             //    //StatusText = u.Status.GetDescription(),
             //    Remark = u.Remark,
             //    Version = u.Version,
             //    CreatedTime = u.CreatedTime,
             //    UpdatedTime = u.UpdatedTime
             //})
             .ToListAsync();
        if (!products.Any())
            throw Oops.Bah("没有数据");
        var memoryStream = new MemoryStream();
        memoryStream.SaveAs(products);
        memoryStream.Seek(0, SeekOrigin.Begin);
        return await Task.FromResult(new FileStreamResult(memoryStream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
        {
            FileDownloadName = "产品数据.xlsx"
        });
    }
}
