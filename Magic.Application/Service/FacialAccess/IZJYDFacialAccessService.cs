using Magic.Application.Service.FacialAccess.Dto;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Service.FacialAccess
{
    public interface IZJYDFacialAccessService
    {
        Task<dynamic> AddZJYDFacialAccess(AddZJYDFacialAccessInput input);
        Task<dynamic> DeleteZJYDFacialAccess(DeleteZJYDFacialAccessInput input);
        Task<object> QueryZJYDFacialAccess([FromQuery] QueryZJYDFacialAccessInput input);
        Task<dynamic> GetZJYDDoorInfo();
        Task<dynamic> ZJYFFacialAccessDetail(ZJYFFacialAccessDetailInput input);
        Task UpdateZJYDFacialAccess(UpdateZJYDFacialAccessInput input);
        Task DoorInfoSyn();
    }
}
