public interface IStudentSubjectService
{
    Task<Response<string>> AddStudentSubjectAsync(StudentSubjectInsertDto StudentSubjectInsertDto);
    Task<Response<StudentSubjectGetDto>> GetStudentSubjectByIdAsync(int StudentSubjectId);
    Task<Response<List<StudentSubjectGetDto>>> GetAllStudentSubjectsAsync();
    Task<Response<string>> DeleteAsync(int StudentSubjectId);
    Task<Response<string>> UpdateAsync(int studentSubjectId,StudentSubjectUpdateDto StudentSubjectUpdateDto);
    Task<Response<string>> SoftDeleteAsync(int StudentId);
    Task<List<StudentSubject>> GetStudentWithSubjectsAsync(int studentId);
}