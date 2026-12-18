using Furion.DynamicApiController;
using Magic.Application.Plugins.Dxjd.Dto;
using Magic.Application.Service.BaseGoodsService.Dto;

namespace Magic.Application.Service.BaseGoodsService
{
    public interface IBaseGoodsService : IDynamicApiController
    {
        /// <summary>
        /// 获取基础商品列表
        /// </summary>
        System.Threading.Tasks.Task<dynamic> GetBaseGoods([FromQuery] GetBaseGoodsInput input);
        
        /// <summary>
        /// 添加基础商品
        /// </summary>
        System.Threading.Tasks.Task AddBaseGoods(AddBaseGoodsInput input);
        
        /// <summary>
        /// 删除基础商品
        /// </summary>
        System.Threading.Tasks.Task DeleteBaseGoods(DeleteBaseGoodsInput input);
        
        /// <summary>
        /// 根据id查询基础商品详情
        /// </summary>
        System.Threading.Tasks.Task<object> BaseGoodsDetail(string id);

        /// <summary>
        /// 修改基础商品
        /// </summary>
        [HttpPost("/basegoods/update")]
        Task UpdateBaseGoods(AddBaseGoodsInput input);

        /// <summary>
        /// 修改基础商品上下架状态
        /// </summary>
        [HttpPost("/basegoods/status")]
        Task UpdateGoodsStatus(UpdateGoodsStatusInput input);

        /// <summary>
        /// 导出基础商品数据
        /// </summary>
        System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> ExportBaseGoods(GetBaseGoodsInput input);
    }
}
