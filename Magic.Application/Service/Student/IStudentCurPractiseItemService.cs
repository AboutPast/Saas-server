using Magic.Application.Service.Student.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Magic.Application.Service.Student
{
    public interface IStudentCurPractiseItemService
    {
        Task AddStudentCurPractise(AddStudentCurPractiseItemInput input);
        Task DeleteStudentCurPractise(DeleteStudentCurPractiseItemInput input);
        Task<dynamic> GetStudentCurPractise([FromQuery] QueryStudentCurPractiseItemInput input);
        Task<object> QueryStudentCurPractisePageList([FromQuery] StudentCurPractiseItemInput input);
        Task UpdateStudentCurPractise(UpdateStudentCurPractiseItemInput input);
    }
}
