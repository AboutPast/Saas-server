using Magic.Application.Service.Student.Dto;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Service.Student
{
    public interface IStudentTrainingRecordService
    {
        Task AddStudentTrainingRecord(AddStudentTrainingRecordInput input);
        Task DeleteStudentTrainingRecord(DeleteStudentTrainingRecordInput input);
        Task<dynamic> GetStudentTrainingRecord([FromQuery] QueryStudentTrainingRecordInput input);
        Task<object> QueryStudentTrainingRecordPageList([FromQuery] StudentTrainingRecordInput input);
        Task UpdateStudentTrainingRecord(UpdateStudentTrainingRecordInput input);
        Task SaveStudentTrainingRecord(AddStudentTrainingRecordInput input);
    }
}
