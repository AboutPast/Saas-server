using Magic.Application.Plugins.Dxjd.Dto;
using Magic.Application.Service.Order.Dto;
using Microsoft.AspNetCore.Authorization;

namespace Magic.Application.Service.Order
{
    /// <summary>
    /// 订单管理接口
    /// </summary>
    public interface IOrderService
    {
        Task<dynamic> GetOrderAsync(GetOrderInput input);
        Task<Entity.Order> AddOrderAsync(AddOrderInput input);
        Task DeleteOrderAsync(DeleteOrderInput input);
        Task<dynamic> OrderDetailAsync(string id);
        //Task UpdateOrderAsync(UpdateOrderInput input);
        /// <summary>
        /// 申请支付宝H5支付参数
        /// </summary>
        /// <param name="input">支付参数</param>
        /// <returns>支付信息</returns>
        Task<ApplyAlipayH5PayOutput> ApplyAlipay([FromBody] ApplyAlipayH5PayInput input);
        ///// <summary>
        ///// 申请微信H5支付参数
        ///// </summary>
        ///// <param name="input">支付参数</param>
        ///// <returns>支付信息</returns>
        //Task<ApplyWechatH5PayOutput> WechatH5Pay([FromBody] ApplyWechatH5PayInput input);
        Task PayNotify(PaymentCallbackModel input);
    }
}
