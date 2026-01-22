public interface ITeacherService
{
    Task<Response<string>> AddTeacherAsync(TeacherInsertDto TeacherInsertDto);
    Task<Response<TeacherGetDto>> GetTeacherByIdAsync(int TeacherId);
    Task<Response<List<TeacherGetDto>>> GetAllTeachersAsync();
    Task<Response<string>> DeleteAsync(int TeacherId);
    Task<Response<string>> UpdateAsync(int teacherId,TeacherUpdateDto TeacherUpdateDto);
    // Task<Response<string>> UpdateNameAsync(string name,int teacherId);
    Task<Response<string>> SoftDeleteAsync(int teacherId);
}