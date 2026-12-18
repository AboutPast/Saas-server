using Magic.Application.Service.BusManagement.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Magic.Application.Service.BusManagement
{
    public interface IBusRulesService
    {
        Task AddBusRules(AddBusRulesInput input);
        Task DeleteBusRules(DeleteBusRulesInput input);
        Task<dynamic> GetBusRules([FromQuery] GetBusRulesInput input);
        Task<dynamic> BusRulesDetail(BusRulesDetailInput input);
        Task UpdateBusRules(UpdateBusRulesInput input);
    }
}
