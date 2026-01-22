using System.Net;
using Microsoft.Extensions.Logging;
using Dapper;
using Microsoft.EntityFrameworkCore;
using AutoMapper;

public class SubjectService(ApplicationDBContext applicationDBContext,ILogger<SubjectService> logger,IMapper mapper) : ISubjectService
{
    private readonly IMapper _mapper = mapper;
    private readonly ApplicationDBContext _context = applicationDBContext;
    private readonly ILogger<SubjectService> _logger = logger;

    public async Task<Response<string>> AddSubjectAsync(SubjectInsertDto SubjectInsertDto)
    {
        try
        {
            var Subject = _mapper.Map<Subject>(SubjectInsertDto);
            _context.Subjects.Add(Subject);
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Subject was added successfully");
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> DeleteAsync(int SubjectId)
    {
        try
        {
            var delete = await _context.Subjects.FindAsync(SubjectId);
            _context.RemoveRange(delete);
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Subject was deleted successfully");
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<List<SubjectGetDto>>> GetAllSubjectsAsync()
    {
        var result = await _context.Subjects.ToListAsync();
        return new Response<List<SubjectGetDto>>(HttpStatusCode.OK,"ok",_mapper.Map<List<SubjectGetDto>>(result));
    }

    public async Task<Response<SubjectGetDto>> GetSubjectByIdAsync(int SubjectId)
    {
        try
        {
            var res = await _context.Subjects.FindAsync(SubjectId);
            return new Response<SubjectGetDto>(HttpStatusCode.OK,"The data that you were searching for:",_mapper.Map<SubjectGetDto>(res));
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<SubjectGetDto>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> UpdateAsync(int SubjectId,SubjectUpdateDto SubjectUpdateDto)
    {
        try
        {
            var Subject1 = _mapper.Map<Subject>(SubjectUpdateDto);
            await _context.Subjects.FindAsync(SubjectId);
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Subject was updated successfully");
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }
    // public async Task<Response<string>> UpdateCommentAsync(string comm,int SubjectId)
    // {
    //     try
    //     {
    //         var conn = _context.Connection();
    //         var query = "update Subjects set comment=@comment where id = @id";
    //         var res = await conn.ExecuteAsync(query,new{comment=comm,id=SubjectId});
    //         if(res == 0)
    //         {   
    //             _logger.LogWarning("Something went wrong in the process of updating Subject");
    //             return new Response<string>(HttpStatusCode.InternalServerError, "Subject not updated");
    //         }
    //         else
    //         {
    //             _logger.LogInformation("In the process of updating Subject nothing went wrong");
    //             return new Response<string>(HttpStatusCode.OK, "Subject was updated successfully");
    //         }
    //     }
    //     catch(Exception ex)
    //     {
    //         _logger.LogWarning(ex.Message);
    //         return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
    //     }
    // }
}