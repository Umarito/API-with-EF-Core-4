using System.Net;
using Microsoft.Extensions.Logging;
using Dapper;
using Microsoft.EntityFrameworkCore;
using AutoMapper;

public class StudentSubjectService(ApplicationDBContext applicationDBContext,ILogger<StudentSubjectService> logger,IMapper mapper) : IStudentSubjectService
{
    private readonly IMapper _mapper = mapper;
    private readonly ApplicationDBContext _context = applicationDBContext;
    private readonly ILogger<StudentSubjectService> _logger = logger;

    public async Task<Response<string>> AddStudentSubjectAsync(StudentSubjectInsertDto StudentSubjectInsertDto)
    {
        try
        {
            var StudentSubject = _mapper.Map<StudentSubject>(StudentSubjectInsertDto);
            _context.StudentSubjects.Add(StudentSubject);
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "StudentSubject was added successfully");
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> DeleteAsync(int StudentSubjectId)
    {
        try
        {
            var delete = await _context.StudentSubjects.FindAsync(StudentSubjectId);
            _context.RemoveRange(delete);
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "StudentSubject was deleted successfully");
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<List<StudentSubjectGetDto>>> GetAllStudentSubjectsAsync()
    {
        var result = await _context.StudentSubjects.ToListAsync();
        return new Response<List<StudentSubjectGetDto>>(HttpStatusCode.OK,"ok",_mapper.Map<List<StudentSubjectGetDto>>(result));
    }

    public async Task<Response<StudentSubjectGetDto>> GetStudentSubjectByIdAsync(int StudentSubjectId)
    {
        try
        {
            var res = await _context.StudentSubjects.FindAsync(StudentSubjectId);
            return new Response<StudentSubjectGetDto>(HttpStatusCode.OK,"The data that you were searching for:",_mapper.Map<StudentSubjectGetDto>(res));
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<StudentSubjectGetDto>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> UpdateAsync(int StudentSubjectId,StudentSubjectUpdateDto StudentSubjectUpdateDto)
    {
        try
        {
            var StudentSubject1 = _mapper.Map<StudentSubject>(StudentSubjectUpdateDto);
            await _context.StudentSubjects.FindAsync(StudentSubjectId);
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "StudentSubject was updated successfully");
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }
    public async Task<Response<string>> SoftDeleteAsync(int StudentSubjectId)
    {
        try
        {
            var StudentSubject1 = await _context.StudentSubjects.FindAsync(StudentSubjectId);
            StudentSubject1.IsActive = false;
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK,"soft deleted");
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }
    public async Task<List<StudentSubject>> GetStudentWithSubjectsAsync(int studentId)
    {
        return await _context.StudentSubjects.Include(s => s.Subject).Include(s => s.Student).Where(s => s.StudentId == studentId && s.IsActive).ToListAsync();
    }

    // public async Task<Response<string>> UpdateCommentAsync(string comm,int StudentSubjectId)
    // {
    //     try
    //     {
    //         var conn = _context.Connection();
    //         var query = "update StudentSubjects set comment=@comment where id = @id";
    //         var res = await conn.ExecuteAsync(query,new{comment=comm,id=StudentSubjectId});
    //         if(res == 0)
    //         {   
    //             _logger.LogWarning("Something went wrong in the process of updating StudentSubject");
    //             return new Response<string>(HttpStatusCode.InternalServerError, "StudentSubject not updated");
    //         }
    //         else
    //         {
    //             _logger.LogInformation("In the process of updating StudentSubject nothing went wrong");
    //             return new Response<string>(HttpStatusCode.OK, "StudentSubject was updated successfully");
    //         }
    //     }
    //     catch(Exception ex)
    //     {
    //         _logger.LogWarning(ex.Message);
    //         return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
    //     }
    // }
}