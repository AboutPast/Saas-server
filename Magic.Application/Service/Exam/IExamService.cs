using Magic.Application.Service.Exam.Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magic.Application.Service.Exam
{
    public interface IExamService
    {
        Task AddExam(AddExamInput input);
        Task DeleteExam(DeleteExamInput input);
        Task<dynamic> GetExamData([FromQuery] QueryExamInput input);
        Task<object> QueryExamPageList([FromQuery] ExamInput input);
        Task<object> QueryExamList(QueryExamListInput input);
        Task<object> QueryStudentExamList([FromQuery] long studentid);
        Task UpdateExam(UpdateExamInput input);
        Task<IActionResult> ExportExam(QueryExamListInput input);
        Task ImportExam(IFormFile file);
        Task ExamAudits(ExamAuditsInput input);
        Task UpateStudnentState();
        Task DeleteExamRange(DeleteExamRangeInput input);
    }
}
