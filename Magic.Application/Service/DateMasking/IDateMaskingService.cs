using Magic.Application.Service.DateMasking.Dto;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Service.DateMasking
{
    public interface IDateMaskingService
    {
        Task AddDateMasking(AddDateMaskingInput input);
        Task DeleteDateMasking(DeleteDateMaskingInput input);
        Task<dynamic> GetDateMasking([FromQuery]GetDateMaskingInput input);
        Task<dynamic> DateMaskingDetail([FromQuery] DateMaskingDetailInput input);
        Task UpdateDateMasking(UpdateDateMaskingInput input);
    }
}
