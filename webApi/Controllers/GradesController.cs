using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class GradesController(IGradeService GradeService) : ControllerBase
{
    [HttpPost]
    public async Task<Response<string>> AddAsync(GradeInsertDto Grade)
    {
        return await GradeService.AddGradeAsync(Grade);
    }
    [HttpPut("{gradeId}")]
    public async Task<Response<string>> UpdateAsync(int gradeId,GradeUpdateDto Grade)
    {
        return await GradeService.UpdateAsync(gradeId,Grade);
    }
    [HttpDelete("{GradeId}")]
    public async Task<Response<string>> DeleteAsync(int GradeId)
    {
        return await GradeService.DeleteAsync(GradeId);
    }
    [HttpGet]
    public async Task<Response<List<GradeGetDto>>> GetGradesAsync()
    {
        return await GradeService.GetAllGradesAsync();
    }
    [HttpGet("{studentId}")]
    public async Task<List<Grade>> GetGradesOfStudentAsync(int studentId)
    {
        return await GradeService.GetGradesOfStudentAsync(studentId);
    }
    // [HttpPut("{comment}/{gradeId}")]
    // public async Task<Response<string>> UpdateNameAsync(string comment,int gradeId)
    // {
    //     return await GradeService.UpdateCommentAsync(comment,gradeId);
    // }
}