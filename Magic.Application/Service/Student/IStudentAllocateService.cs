using Magic.Application.Entity;
using Magic.Application.Service.Student.Dto;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Service.Student
{
    public interface IStudentAllocateService
    {
        Task AddStudentAllocate(List<StudentAllocate> input);
        Task DeleteStudentAllocate(DeleteStudentAllocateInput input);
        Task<dynamic> GetStudentAllocate([FromQuery] QueryStudentAllocateInput input);
        Task<object> QueryStudentAllocatePageList([FromQuery] StudentAllocateInput input);
        Task UpdateStudentAllocate(UpdateStudentAllocateInput input);
    }
}
