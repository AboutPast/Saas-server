using Magic.Application.Service.FinancesAllocation.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Magic.Application.Service.FinancesAllocation
{
    public interface IFinancesAllocationService
    {
        Task AddFinancesAllocation(AddFinancesAllocationInput input);
        Task DeleteFinancesAllocation(DeleteFinancesAllocationInput input);
        Task<dynamic> GetFinancesAllocation([FromQuery] GetFinancesAllocationInput input);
        Task<dynamic> FinancesAllocationDetail(FinancesAllocationDetailInput input);
        Task UpdateFinancesAllocation(UpdateFinancesAllocationInput input);
    }
}
