using Magic.Application.Service.Product.Dto;

namespace Magic.Application.Service.Product
{
    public interface IProductService : IDynamicApiController
    {
        /// <summary>
        /// 获取产品列表
        /// </summary>
        System.Threading.Tasks.Task<object> GetProduct([FromQuery] GetProductInput input);
        
        /// <summary>
        /// 添加产品
        /// </summary>
        System.Threading.Tasks.Task AddProduct(AddProductInput input);
        
        /// <summary>
        /// 删除产品
        /// </summary>
        System.Threading.Tasks.Task DeleteProduct(DeleteProductInput input);
        
        /// <summary>
        /// 根据id查询产品详情
        /// </summary>
        System.Threading.Tasks.Task<object> ProductDetail(string id);
        
        /// <summary>
        /// 修改产品
        /// </summary>
        System.Threading.Tasks.Task UpdateProduct(AddProductInput input);
        
        /// <summary>
        /// 导出产品数据
        /// </summary>
        System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> ExportProduct(GetProductInput input);
    }
}
