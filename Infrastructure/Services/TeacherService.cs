using System.Net;
using Microsoft.Extensions.Logging;
using Dapper;
using Microsoft.EntityFrameworkCore;
using AutoMapper;

public class TeacherService(ApplicationDBContext applicationDBContext,ILogger<TeacherService> logger,IMapper mapper) : ITeacherService
{
    private readonly IMapper _mapper = mapper;
    private readonly ApplicationDBContext _context = applicationDBContext;
    private readonly ILogger<TeacherService> _logger = logger;

    public async Task<Response<string>> AddTeacherAsync(TeacherInsertDto TeacherInsertDto)
    {
        try
        {
            var Teacher = _mapper.Map<Teacher>(TeacherInsertDto);
            _context.Teachers.Add(Teacher);
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Teacher was added successfully");
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> DeleteAsync(int TeacherId)
    {
        try
        {
            var delete = await _context.Teachers.FindAsync(TeacherId);
            _context.RemoveRange(delete);
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Teacher was deleted successfully");
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<List<TeacherGetDto>>> GetAllTeachersAsync()
    {
        var result = await _context.Teachers.ToListAsync();
        return new Response<List<TeacherGetDto>>(HttpStatusCode.OK,"ok",_mapper.Map<List<TeacherGetDto>>(result));
    }

    public async Task<Response<TeacherGetDto>> GetTeacherByIdAsync(int TeacherId)
    {
        try
        {
            var res = await _context.Teachers.FindAsync(TeacherId);
            return new Response<TeacherGetDto>(HttpStatusCode.OK,"The data that you were searching for:",_mapper.Map<TeacherGetDto>(res));
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<TeacherGetDto>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> UpdateAsync(int TeacherId,TeacherUpdateDto TeacherUpdateDto)
    {
        try
        {
            var Teacher1 = _mapper.Map<Teacher>(TeacherUpdateDto);
            await _context.Teachers.FindAsync(TeacherId);
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Teacher was updated successfully");
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }
    public async Task<Response<string>> SoftDeleteAsync(int TeacherId)
    {
        try
        {
            var Teacher1 = await _context.Teachers.FindAsync(TeacherId);
            Teacher1.IsActive = false;
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK,"soft deleted");
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }
    // public async Task<Response<string>> UpdateCommentAsync(string comm,int TeacherId)
    // {
    //     try
    //     {
    //         var conn = _context.Connection();
    //         var query = "update Teachers set comment=@comment where id = @id";
    //         var res = await conn.ExecuteAsync(query,new{comment=comm,id=TeacherId});
    //         if(res == 0)
    //         {   
    //             _logger.LogWarning("Something went wrong in the process of updating Teacher");
    //             return new Response<string>(HttpStatusCode.InternalServerError, "Teacher not updated");
    //         }
    //         else
    //         {
    //             _logger.LogInformation("In the process of updating Teacher nothing went wrong");
    //             return new Response<string>(HttpStatusCode.OK, "Teacher was updated successfully");
    //         }
    //     }
    //     catch(Exception ex)
    //     {
    //         _logger.LogWarning(ex.Message);
    //         return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
    //     }
    // }
}