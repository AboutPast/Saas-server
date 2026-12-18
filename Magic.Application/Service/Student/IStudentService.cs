namespace Magic.Application.Service.Student
{
    public interface IStudentService
    {
        Task AddStudent(AddStudentInput input);
        Task DeleteStudent(DeleteStudentInput input);
        Task<QueryStudentOutput> GetStudentData([FromQuery] QueryStudentInput input);
        Task<PageResult<Entity.Student.Student>> QueryStudentPageList([FromQuery] QueryStudentListInput input);
        Task UpdateStudent(UpdateStudentInput input);
        Task<IActionResult> ExportStudent([FromQuery] QueryStudentListInput input);
        Task ImportStudent(IFormFile file);
    }
}
