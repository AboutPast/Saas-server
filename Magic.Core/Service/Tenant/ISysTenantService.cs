using Magic.Core.Entity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Magic.Core.Service;

public interface ISysTenantService
{
    Task AddTenant(AddTenantInput input);
    Task DeleteTenant(DeleteTenantInput input);
    Task<SysTenant> GetTenant([FromQuery] DeleteTenantInput input);
    //Task GrantMenu(GrantRoleMenuInput input);
    Task InitNewTenant(SysTenant newTenant);
    //Task<List<long>> OwnMenu([FromQuery] QueryTenantInput input);
    //Task<List<OwnMenuOutput>> OwnMenu([FromQuery] QueryTenantInput input);
    Task<object> QueryTenantPageList([FromQuery] QueryTenantInput input);
    //Task ResetUserPwd(QueryTenantInput input);
    Task UpdateTenant(UpdateTenantInput input);

    /// <summary>
    /// 获取所有租户
    /// </summary>
    /// <returns></returns>
    Task<object> GetAll(TenantTypeEnum? type);
}
