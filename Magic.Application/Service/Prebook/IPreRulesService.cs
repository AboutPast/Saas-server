using Magic.Application.Service.Prebook.Dto;
using System.Threading.Tasks;

namespace Magic.Application.Service.Prebook
{
    public interface IPreRulesService
    {
        Task AddPreRules(AddPreRulesInput input);
        Task<GetPreRulesOutput> GetPreRules();
        Task UpdatePreRules(UpdatePreRulesInput input);
    }
}
