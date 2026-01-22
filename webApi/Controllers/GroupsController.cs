using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class GroupsController(IGroupService GroupService) : ControllerBase
{
    [HttpPost]
    public async Task<Response<string>> AddAsync(GroupInsertDto Group)
    {
        return await GroupService.AddGroupAsync(Group);
    }
    [HttpPut("{groupId}")]
    public async Task<Response<string>> UpdateAsync(int groupId,GroupUpdateDto Group)
    {
        return await GroupService.UpdateAsync( groupId,Group);
    }
    [HttpDelete("{GroupId}")]
    public async Task<Response<string>> DeleteAsync(int GroupId)
    {
        return await GroupService.DeleteAsync(GroupId);
    }
    [HttpGet]
    public async Task<Response<List<GroupGetDto>>> GetGroupsAsync()
    {
        return await GroupService.GetAllGroupsAsync();
    }
    
    [HttpGet("{GroupId}")]
    public async Task<Group> GetGroupWithStudentsAsync(int GroupId)
    {
        return await GroupService.GetGroupWithStudents(GroupId);
    }
    // [HttpPut("{name}/{gradeId}")]
    // public async Task<Response<string>> UpdateNameAsync(string name,int gradeId)
    // {
    //     return await GroupService.UpdateNameAsync(name,gradeId);
    // }
    [HttpPatch("{groupId}")]
    public async Task<Response<string>> SoftDeleteAsync(int groupId)
    {
        return await GroupService.SoftDeleteAsync(groupId);
    }
}