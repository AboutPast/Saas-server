using Magic.Core.Entity;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Magic.Core.Service;

public interface ISysOrgService
{
    Task AddOrg(AddOrgInput input);
    Task DeleteOrg(DeleteOrgInput input);
    Task<List<long>> GetDataScopeListByDataScopeType(int dataScopeType, long orgId);
    Task<SysOrg> GetOrg([FromQuery] QueryOrgInput input);
    Task<List<SysOrg>> GetOrgList([FromQuery] OrgInput input);
    Task<dynamic> GetOrgTree();
    Task<object> QueryOrgPageList([FromQuery] PageOrgInput input);
    Task UpdateOrg(UpdateOrgInput input);
    Task<List<long>> GetAllDataScopeIdList();
    Task<List<long>> GetChildIdListWithSelfById(long id);
}
