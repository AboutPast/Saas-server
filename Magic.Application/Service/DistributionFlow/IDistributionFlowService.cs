using Magic.Application.Service.DistributionFlow.Dto;
using System.Threading.Tasks;

namespace Magic.Application.Service.DistributionFlow
{
    /// <summary>
    /// 分账流水接口
    /// </summary>
    public interface IDistributionFlowService
    {
        Task<dynamic> GetDistributionAsync(GetDistributionFlowInput input);
        Task AddDistributionAsync(AddDistributionFlowInput input);
        Task DeleteDistributionAsync(DeleteDistributionFlowInput input);
        Task<dynamic> DistributionDetailAsync(DistributionFlowDetailInput input);
        Task UpdateDistributionAsync(UpdateDistributionFlowInput input);
    }
}
