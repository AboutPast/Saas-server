using Magic.Application.Service.RefundApplication.Dto;
using System.Threading.Tasks;

namespace Magic.Application.Service.RefundApplication
{
    /// <summary>
    /// 退款申请接口
    /// </summary>
    public interface IRefundApplicationService
    {
        Task<dynamic> GetRefundAsync(GetRefundApplicationInput input);
        Task AddRefundAsync(AddRefundApplicationInput input);
        Task DeleteRefundAsync(DeleteRefundApplicationInput input);
        Task<dynamic> RefundDetailAsync(RefundApplicationDetailInput input);
        Task UpdateRefundAsync(UpdateRefundApplicationInput input);
    }
}
