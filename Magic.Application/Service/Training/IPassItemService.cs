using Magic.Application.Service.Student.Dto;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Service.Student
{
    public interface IPassItemService
    {
        Task AddPassItem(AddPassItemInput input);
        Task DeletePassItem(DeletePassItemInput input);
        Task<dynamic> GetPassItemData([FromQuery] QueryPassItemInput input);
        Task<object> QueryPassItemPageList([FromQuery] PassItemBaseInput input);
        Task UpdatePassItem(UpdatePassItemInput input);
    }
}
