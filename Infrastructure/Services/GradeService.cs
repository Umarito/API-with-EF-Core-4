using System.Net;
using Microsoft.Extensions.Logging;
using Dapper;
using Microsoft.EntityFrameworkCore;
using AutoMapper;

public class GradeService(ApplicationDBContext applicationDBContext,ILogger<GradeService> logger,IMapper mapper) : IGradeService
{
    private readonly ApplicationDBContext _context = applicationDBContext;
    private readonly ILogger<GradeService> _logger = logger;
    private readonly IMapper _mapper = mapper;

    public async Task<Response<string>> AddGradeAsync(GradeInsertDto gradeInsertDto)
    {
        try
        {
            var grade = _mapper.Map<Grade>(gradeInsertDto);
            _context.Grades.Add(grade);
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Grade was added successfully");
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> DeleteAsync(int gradeId)
    {
        try
        {
            var delete = await _context.Grades.FindAsync(gradeId);
            _context.RemoveRange(delete);
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Grade was deleted successfully");
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<List<GradeGetDto>>> GetAllGradesAsync()
    {
        var result = await _context.Grades.ToListAsync();
        return new Response<List<GradeGetDto>>(HttpStatusCode.OK,"ok",_mapper.Map<List<GradeGetDto>>(result));
    }

    public async Task<Response<GradeGetDto>> GetGradeByIdAsync(int gradeId)
    {
        try
        {
            var res = await _context.Grades.FindAsync(gradeId);
            return new Response<GradeGetDto>(HttpStatusCode.OK,"The data that you were searching for:",_mapper.Map<GradeGetDto>(res));
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<GradeGetDto>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> UpdateAsync(int gradeId,GradeUpdateDto gradeUpdateDto)
    {
        try
        {
            Grade grade1 = _mapper.Map<Grade>(gradeUpdateDto);
            await _context.Grades.FindAsync(gradeId);
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Grade was updated successfully");
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }
    public async Task<List<Grade>> GetGradesOfStudentAsync(int studentId)
    {
        return await _context.Grades.Include(a => a.Teacher).Include(a => a.Student).Include(a => a.Subject).Where(g => g.StudentId == studentId).ToListAsync();
    }
    // public async Task<Response<string>> UpdateCommentAsync(string comm,int gradeId)
    // {
    //     try
    //     {
    //         var conn = _context.Connection();
    //         var query = "update grades set comment=@comment where id = @id";
    //         var res = await conn.ExecuteAsync(query,new{comment=comm,id=gradeId});
    //         if(res == 0)
    //         {   
    //             _logger.LogWarning("Something went wrong in the process of updating Grade");
    //             return new Response<string>(HttpStatusCode.InternalServerError, "Grade not updated");
    //         }
    //         else
    //         {
    //             _logger.LogInformation("In the process of updating Grade nothing went wrong");
    //             return new Response<string>(HttpStatusCode.OK, "Grade was updated successfully");
    //         }
    //     }
    //     catch(Exception ex)
    //     {
    //         _logger.LogWarning(ex.Message);
    //         return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
    //     }
    // }
}