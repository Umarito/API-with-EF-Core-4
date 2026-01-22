using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class StudentSubjectsController(IStudentSubjectService StudentSubjectService) : ControllerBase
{
    [HttpPost]
    public async Task<Response<string>> AddAsync(StudentSubjectInsertDto StudentSubject)
    {
        return await StudentSubjectService.AddStudentSubjectAsync(StudentSubject);
    }
    [HttpPut("{studentSubjectId}")]
    public async Task<Response<string>> UpdateAsync(int studentSubjectId,StudentSubjectUpdateDto StudentSubject)
    {
        return await StudentSubjectService.UpdateAsync( studentSubjectId,StudentSubject);
    }
    [HttpDelete("{StudentSubjectId}")]
    public async Task<Response<string>> DeleteAsync(int StudentSubjectId)
    {
        return await StudentSubjectService.DeleteAsync(StudentSubjectId);
    }
    [HttpGet]
    public async Task<Response<List<StudentSubjectGetDto>>> GetStudentSubjectsAsync()
    {
        return await StudentSubjectService.GetAllStudentSubjectsAsync();
    }
    
    [HttpGet("{StudentSubjectId}")]
    public async Task<List<StudentSubject>> GetStudentWithSubjectsByIdAsync(int StudentSubjectId)
    {
        return await StudentSubjectService.GetStudentWithSubjectsAsync(StudentSubjectId);
    }
    [HttpPatch("{StudentSubjectId}")]
    public async Task<Response<string>> SoftDeleteAsync(int StudentSubjectId)
    {
        return await StudentSubjectService.SoftDeleteAsync(StudentSubjectId);
    }
}