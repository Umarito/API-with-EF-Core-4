using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class SubjectsController(ISubjectService SubjectService) : ControllerBase
{
    [HttpPost]
    public async Task<Response<string>> AddAsync(SubjectInsertDto Subject)
    {
        return await SubjectService.AddSubjectAsync(Subject);
    }
    [HttpPut("{subjectId}")]
    public async Task<Response<string>> UpdateAsync(int subjectId,SubjectUpdateDto Subject)
    {
        return await SubjectService.UpdateAsync( subjectId,Subject);
    }
    [HttpDelete("{SubjectId}")]
    public async Task<Response<string>> DeleteAsync(int SubjectId)
    {
        return await SubjectService.DeleteAsync(SubjectId);
    }
    [HttpGet]
    public async Task<Response<List<SubjectGetDto>>> GetSubjectsAsync()
    {
        return await SubjectService.GetAllSubjectsAsync();
    }
    
    [HttpGet("{SubjectId}")]
    public async Task<Response<SubjectGetDto>> GetSubjectByIdAsync(int SubjectId)
    {
        return await SubjectService.GetSubjectByIdAsync(SubjectId);
    }
    // [HttpPut("{name}/{SubjectId}")]
    // public async Task<Response<string>> UpdateNameAsync(string name,int SubjectId)
    // {
    //     return await SubjectService.UpdateNameAsync(name,SubjectId);
    // }
}