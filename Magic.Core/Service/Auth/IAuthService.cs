using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace Magic.Core.Service;

public interface IAuthService
{
    Task<LoginOutput> GetLoginUserAsync();
    Task LogoutAsync();

    //Task<string> SimulationLoginAsync([Required] LoginInput input);
}
