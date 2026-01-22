public interface ISubjectService
{
    Task<Response<string>> AddSubjectAsync(SubjectInsertDto SubjectInsertDto);
    Task<Response<SubjectGetDto>> GetSubjectByIdAsync(int SubjectId);
    Task<Response<List<SubjectGetDto>>> GetAllSubjectsAsync();
    Task<Response<string>> DeleteAsync(int SubjectId);
    Task<Response<string>> UpdateAsync(int subjectId,SubjectUpdateDto SubjectUpdateDto);
    // Task<Response<string>> UpdateNameAsync(string name,int subjectId);
}