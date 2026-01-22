using System.Net;
using Microsoft.Extensions.Logging;
using Dapper;
using Microsoft.EntityFrameworkCore;
using AutoMapper;

public class GroupService(ApplicationDBContext applicationDBContext,ILogger<GroupService> logger,IMapper mapper) : IGroupService
{
    private readonly IMapper _mapper = mapper;
    private readonly ApplicationDBContext _context = applicationDBContext;
    private readonly ILogger<GroupService> _logger = logger;

    public async Task<Response<string>> AddGroupAsync(GroupInsertDto GroupInsertDto)
    {
        try
        {
            var group= _mapper.Map<Group>(GroupInsertDto);
            _context.Groups.Add(group);
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Group was added successfully");
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> DeleteAsync(int GroupId)
    {
        try
        {
            var delete = await _context.Groups.FindAsync(GroupId);
            _context.RemoveRange(delete);
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Group was deleted successfully");
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<List<GroupGetDto>>> GetAllGroupsAsync()
    {
        var result = await _context.Groups.ToListAsync();
        return new Response<List<GroupGetDto>>(HttpStatusCode.OK,"ok",_mapper.Map<List<GroupGetDto>>(result));
    }

    public async Task<Response<GroupGetDto>> GetGroupByIdAsync(int GroupId)
    {
        try
        {
            var res = await _context.Groups.FindAsync(GroupId);
            return new Response<GroupGetDto>(HttpStatusCode.OK,"The data that you were searching for:",_mapper.Map<GroupGetDto>(res));
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<GroupGetDto>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> UpdateAsync(int GroupId,GroupUpdateDto GroupUpdateDto)
    {
        try
        {
            var Group1 = _mapper.Map<Group>(GroupUpdateDto);
            await _context.Groups.FindAsync(GroupId);
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Group was updated successfully");
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }
    public async Task<Response<string>> SoftDeleteAsync(int groupId)
    {
        try
        {
            var Group1 = await _context.Groups.FindAsync(groupId);
            Group1.IsActive = false;
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK,"soft deleted");
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Group> GetGroupWithStudents(int groupId)
    {
        return await _context.Groups.Include(a => a.Students).FirstOrDefaultAsync(a => a.Id == groupId);
    }
    // public async Task<Response<string>> UpdateCommentAsync(string comm,int GroupId)
    // {
    //     try
    //     {
    //         var conn = _context.Connection();
    //         var query = "update Groups set comment=@comment where id = @id";
    //         var res = await conn.ExecuteAsync(query,new{comment=comm,id=GroupId});
    //         if(res == 0)
    //         {   
    //             _logger.LogWarning("Something went wrong in the process of updating Group");
    //             return new Response<string>(HttpStatusCode.InternalServerError, "Group not updated");
    //         }
    //         else
    //         {
    //             _logger.LogInformation("In the process of updating Group nothing went wrong");
    //             return new Response<string>(HttpStatusCode.OK, "Group was updated successfully");
    //         }
    //     }
    //     catch(Exception ex)
    //     {
    //         _logger.LogWarning(ex.Message);
    //         return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
    //     }
    // }

}