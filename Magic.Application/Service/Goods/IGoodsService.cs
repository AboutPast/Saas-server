using Furion.DynamicApiController;
using Magic.Application.Plugins.Dxjd.Dto;
using Magic.Application.Service.GoodsService.Dto;

namespace Magic.Application.Service.GoodsService
{
    public interface IGoodsService : IDynamicApiController
    {
        /// <summary>
        /// 获取营销商品列表
        /// </summary>
        System.Threading.Tasks.Task<dynamic> GetGoods([FromQuery] GetGoodsInput input);
        
        /// <summary>
        /// 添加营销商品
        /// </summary>
        System.Threading.Tasks.Task AddGoods(AddGoodsInput input);
        
        /// <summary>
        /// 删除营销商品
        /// </summary>
        System.Threading.Tasks.Task DeleteGoods(DeleteGoodsInput input);
        
        /// <summary>
        /// 根据id查询营销商品详情
        /// </summary>
        System.Threading.Tasks.Task<dynamic> GoodsDetail(string id);

        /// <summary>
        /// 修改营销商品
        /// </summary>
        [HttpPost("/goods/update")]
        Task UpdateGoods(UpdateGoodsInput input);

        /// <summary>
        /// 修改营销商品上下架状态
        /// </summary>
        System.Threading.Tasks.Task UpdateGoodsStatus(UpdateGoodsStatusInput input);

        /// <summary>
        /// 创建营销商品分成信息
        /// </summary>
        /// <param name="input">分成信息</param>
        /// <returns>商品ID</returns>
        Task SetShareBenefit([FromBody] CreateMarketingGoodsShareInput input);

        /// <summary>
        /// 获取指定渠道的营销商品列表
        /// </summary>
        Task<List<ChannelGoodsOutput>> GetChannelGoods(string channelName);

        /// <summary>
        /// 导出营销商品数据
        /// </summary>
        System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> ExportGoods(ExportGoodsInput input);
    }
}
