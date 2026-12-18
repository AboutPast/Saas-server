using Magic.Application.Service.FacialAccess.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Service.FacialAccess
{
    public interface IZHTFacialAccessService
    {
        Task<dynamic> AddOrganization();
        Task<ZHTAccessResult<AddPersonResult>> BatchAddPersonnel(BatchAddPersonnelInput input);
        Task<ZHTAccessResult<EditAcmsResult>> BatchDeletePersonnel(DeletePersonnelInput input);
        Task<object> QueryOwnerInfo(QueryOwnerInfoInput Input);
        Task<QueryDoorInfoResult> QueryDoorInfo();
        Task<object> QueryUsefulExternalDeviceList(ExternalDeviceListInput input);
        Task<ZHTAccessResult<EditAcmsResult>> EditAcmsPrivilege(EditAcms input);
        Task<dynamic> EditAcmsPrivilegeWithTime(EditAcmsTime input);
        Task<ZHTAccessResult<AddFaceResult>> BatchAddFaceAccessWayConfig(BatchAddFaceAccessInput input);
        Task<dynamic> BatchDeleteFaceAccessWayConfig(DeleteFaceAccessInput input);
    }
}
