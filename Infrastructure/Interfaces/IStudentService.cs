public interface IStudentService
{
    Task<Response<string>> AddStudentAsync(StudentInsertDto StudentInsertDto);
    Task<Response<StudentGetDto>> GetStudentByIdAsync(int StudentId);
    Task<Response<List<StudentGetDto>>> GetAllStudentsAsync();
    Task<Response<string>> DeleteAsync(int StudentId);
    Task<Response<string>> UpdateAsync(int studentId,StudentUpdateDto StudentUpdateDto);
    Task<Response<string>> SoftDeleteAsync(int StudentId);
    // Task<Response<string>> UpdateNameAsync(string name,int studentId);
}