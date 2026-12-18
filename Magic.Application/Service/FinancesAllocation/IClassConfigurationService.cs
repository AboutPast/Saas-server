using Magic.Application.Service.ClassConfiguration.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Magic.Application.Service.ClassConfiguration
{
    public interface IClassConfigurationService
    {
        Task AddClassConfiguration(AddClassConfigurationInput input);
        Task DeleteClassConfiguration(DeleteClassConfigurationInput input);
        Task<dynamic> GetClassConfiguration([FromQuery] GetClassConfigurationInput input);
        Task<dynamic> ClassConfigurationDetail(ClassConfigurationDetailInput input);
        Task UpdateClassConfiguration(UpdateClassConfigurationInput input);
        Task<dynamic> GetClassName();
        Task UpdateClassStatus(UpdateClassStatusInput input);
    }
}
