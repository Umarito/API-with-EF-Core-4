public interface IGradeService
{
    Task<Response<string>> AddGradeAsync(GradeInsertDto gradeInsertDto);
    Task<Response<GradeGetDto>> GetGradeByIdAsync(int gradeId);
    Task<Response<List<GradeGetDto>>> GetAllGradesAsync();
    Task<Response<string>> DeleteAsync(int gradeId);
    Task<Response<string>> UpdateAsync(int gradeId,GradeUpdateDto gradeUpdateDto);
    Task<List<Grade>> GetGradesOfStudentAsync(int studentId);
    // Task<Response<string>> UpdateCommentAsync(string comm,int gradeId);
}