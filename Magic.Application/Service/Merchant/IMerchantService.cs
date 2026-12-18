using Magic.Application.Plugins.Dxjd.Dto;
using Magic.Application.Service.Merchant.Dto;

namespace Magic.Application.Service.Merchant
{
    /// <summary>
    /// 商户服务接口
    /// </summary>
    public interface IMerchantService : ITransient
    {
        /// <summary>
        /// 获取商户列表
        /// </summary>
        Task<dynamic> GetMerchantAsync(GetMerchantInput input);

        /// <summary>
        /// 添加商户
        /// </summary>
        Task AddMerchantAsync(AddMerchantInput input);

        ///// <summary>
        ///// 删除商户
        ///// </summary>
        //Task DeleteMerchantAsync(DeleteMerchantInput input);

        /// <summary>
        /// 根据id查询商户详情
        /// </summary>
        Task<MerchantOutput> MerchantDetailAsync();

        ///// <summary>
        ///// 审核商户
        ///// </summary>
        //Task AuditMerchantAsync(AuditMerchantInput input);

        ///// <summary>
        ///// 同步商户到第三方系统
        ///// </summary>
        //Task<dynamic> SyncMerchantAsync(SyncMerchantInput input);

        /// <summary>
        /// 手机号认证，发送手机验证码
        /// </summary>
        /// <returns>认证结果</returns>
        Task PhoneAuth();

        /// <summary>
        /// 手机验证码确认
        /// </summary>
        /// <param name="input">验证码确认参数</param>
        /// <returns>确认结果</returns>
        Task PhoneSubmit([FromBody] MerchantPhoneSubmitInput input);

        /// <summary>
        /// 电子合同签约
        /// </summary>
        /// <returns>签约页面地址</returns>
        Task<string> SignContract();

        /// <summary>
        /// 电子合同签约成功确认
        /// </summary>
        /// <returns>确认结果</returns>
        Task SignSubmit(long tenantId);

        /// <summary>
        /// 查询账户余额
        /// </summary>
        /// <returns>账户余额</returns>
        Task<QueryAccountBalanceOutput> QueryAccountBalance();

        /// <summary>
        /// 导出商户数据
        /// </summary>
        Task<IActionResult> ExportMerchantAsync(ExportMerchantInput input);
    }
}
