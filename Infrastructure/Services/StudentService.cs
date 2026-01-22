using System.Net;
using Microsoft.Extensions.Logging;
using Dapper;
using Microsoft.EntityFrameworkCore;
using AutoMapper;

public class StudentService(ApplicationDBContext applicationDBContext,ILogger<StudentService> logger,IMapper mapper) : IStudentService
{
    private readonly IMapper _mapper = mapper;
    private readonly ApplicationDBContext _context = applicationDBContext;
    private readonly ILogger<StudentService> _logger = logger;

    public async Task<Response<string>> AddStudentAsync(StudentInsertDto StudentInsertDto)
    {
        try
        {
            var Student = _mapper.Map<Student>(StudentInsertDto);
            _context.Students.Add(Student);
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Student was added successfully");
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> DeleteAsync(int StudentId)
    {
        try
        {
            var delete = await _context.Students.FindAsync(StudentId);
            _context.RemoveRange(delete);
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Student was deleted successfully");
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<List<StudentGetDto>>> GetAllStudentsAsync()
    {
        var result = await _context.Students.ToListAsync();
        return new Response<List<StudentGetDto>>(HttpStatusCode.OK,"ok",_mapper.Map<List<StudentGetDto>>(result));
    }

    public async Task<Response<StudentGetDto>> GetStudentByIdAsync(int StudentId)
    {
        try
        {
            var res = await _context.Students.FindAsync(StudentId);
            return new Response<StudentGetDto>(HttpStatusCode.OK,"The data that you were searching for:",_mapper.Map<StudentGetDto>(res));
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<StudentGetDto>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> UpdateAsync(int StudentId,StudentUpdateDto StudentUpdateDto)
    {
        try
        {
            var Student1 = _mapper.Map<Student>(StudentUpdateDto);
            await _context.Students.FindAsync(StudentId);
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Student was updated successfully");
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }
    public async Task<Response<string>> SoftDeleteAsync(int StudentId)
    {
        try
        {
            var Student1 = await _context.Students.FindAsync(StudentId);
            Student1.IsActive = false;
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK,"soft deleted");
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }
    // public async Task<Response<string>> UpdateCommentAsync(string comm,int StudentId)
    // {
    //     try
    //     {
    //         var conn = _context.Connection();
    //         var query = "update Students set comment=@comment where id = @id";
    //         var res = await conn.ExecuteAsync(query,new{comment=comm,id=StudentId});
    //         if(res == 0)
    //         {   
    //             _logger.LogWarning("Something went wrong in the process of updating Student");
    //             return new Response<string>(HttpStatusCode.InternalServerError, "Student not updated");
    //         }
    //         else
    //         {
    //             _logger.LogInformation("In the process of updating Student nothing went wrong");
    //             return new Response<string>(HttpStatusCode.OK, "Student was updated successfully");
    //         }
    //     }
    //     catch(Exception ex)
    //     {
    //         _logger.LogWarning(ex.Message);
    //         return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
    //     }
    // }
}