using Magic.Application.Entity.Student;
using Magic.Application.Service.Student.Dto;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Service.Student
{
    public interface IStudentPassItemService
    {
        Task<dynamic> AddStudentPassItem(AddStudentPassItemInput input);
        Task DeleteStudentPassItem(DeleteStudentPassItemInput input);
        Task<dynamic> GetStudentPassItemData([FromQuery] QueryStudentPassItemInput input);
        Task<object> QueryStudentPassItemPageList([FromQuery] StudentPassItemInput input);
        //Task UpdateStudentPassItem(UpdateStudentPassItemInput input);
        //Task SaveStudentPassItem(AddStudentPassItemInput input);
    }
}
