public interface IGroupService
{
    Task<Response<string>> AddGroupAsync(GroupInsertDto GroupInsertDto);
    Task<Response<GroupGetDto>> GetGroupByIdAsync(int GroupId);
    Task<Response<List<GroupGetDto>>> GetAllGroupsAsync();
    Task<Response<string>> DeleteAsync(int GroupId);
    Task<Response<string>> UpdateAsync(int groupId,GroupUpdateDto GroupUpdateDto);
    Task<Group> GetGroupWithStudents(int groupId);
    // Task<Response<string>> UpdateNameAsync(string name,int groupId);
    Task<Response<string>> SoftDeleteAsync(int GroupId);
}