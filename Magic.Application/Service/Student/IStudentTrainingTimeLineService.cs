using Magic.Application.Service.Student.Dto;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Service.Student
{
    public interface IStudentTrainingTimeLineService
    {
        Task AddStudentTrainingTimeLine(AddStudentTrainingTimeLineInput input);
        Task DeleteStudentTrainingTimeLine(DeleteStudentTrainingTimeLineInput input);
        Task<dynamic> GetStudentTrainingTimeLineData([FromQuery] StudentTrainingTimeLineInput input);
        Task<object> QueryStudentTrainingTimeLinePageList([FromQuery] StudentTrainingTimeLineInput input);
        Task UpdateStudentTrainingTimeLine(UpdateStudentTrainingTimeLineInput input);
        Task SaveStudentTrainingTimeLine(AddStudentTrainingTimeLineInput input);
    }
}
