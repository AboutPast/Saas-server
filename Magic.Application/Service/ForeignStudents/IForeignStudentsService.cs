using Magic.Application.Service.ForeignStudents.Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Magic.Application.Service.ForeignStudents
{
    public interface IForeignStudentsService
    {
        Task AddForeignStudents(AddForeignStudentsInput input);
        Task DeleteForeignStudents(DeleteForeignStudentsInput input);
        Task<dynamic> GetForeignStudents([FromQuery] GetForeignStudentsInput input);
        Task<dynamic> ForeignStudentsDetail(ForeignStudentsDetailInput input);
        Task UpdateForeignStudents(UpdateForeignStudentsInput input);
        Task<IActionResult> ExportForeignStudents([FromQuery] ExportForeignStudentsInput input);
        Task ImportForeignStudents(IFormFile file);
        Task QualifiedInspection();
    }
}
