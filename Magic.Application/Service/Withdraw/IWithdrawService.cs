using Magic.Application.Entity;
using Magic.Application.Service.Merchant.Dto;

namespace Magic.Application.Service.Withdraws
{
    /// <summary>
    /// 提现记录服务接口
    /// </summary>
    public interface IWithdrawService
    {
        /// <summary>
        /// 账户提现申请
        /// </summary>
        /// <param name="input">提现参数</param>
        /// <returns>提现结果</returns>
        [HttpPost("/merchant/withdraw/apply")]
        Task AccountWithdrawApply(MerchantWithdrawApplyInput input);

        /// <summary>
        /// 获取提现记录列表
        /// </summary>
        /// <param name="input">查询参数</param>
        /// <returns>提现记录列表</returns>
        Task<dynamic> GetWithdrawListAsync(GetWithdrawListInput input);

        /// <summary>
        /// 根据id查询提现记录详情
        /// </summary>
        /// <param name="id">id</param>
        /// <returns>提现记录详情</returns>
        Task<Withdraw> WithdrawDetailAsync(string id);

        /// <summary>
        /// 导出提现记录数据
        /// </summary>
        /// <param name="input">导出参数</param>
        /// <returns>文件流</returns>
        Task<IActionResult> ExportWithdrawAsync(ExportWithdrawInput input);
    }
}
