using Magic.Application.Service.Student.Dto;
using Models;
using System.Threading.Tasks;

namespace Magic.Application.Service.Student
{
    public interface IStudentAddressService
    {
        Task AddStudentAddress(AddStudentAddressInput input);
        Task UpdateStudentAddress(UpdateStudentAddressInput input);
        Task<StudentAddress> GetStudentAddress(GetStudentAddressInput input);
        Task<bool> StudentAddressAny(long StudentId);
    }
}
