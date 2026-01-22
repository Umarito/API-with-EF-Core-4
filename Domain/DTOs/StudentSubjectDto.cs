public class StudentSubjectInsertDto
{
    public int StudentId{get;set;}
    public int SubjectId{get;set;}
    public DateTime EnrolledAt{get;set;}
    public bool IsActive{get;set;}=true;
}
public class StudentSubjectUpdateDto
{
    public int Id{get;set;}
    public int StudentId{get;set;}
    public int SubjectId{get;set;}
    public DateTime EnrolledAt{get;set;}
    public bool IsActive{get;set;}=true;
}
public class StudentSubjectGetDto
{
    public int Id{get;set;}
    public int StudentId{get;set;}
    public int SubjectId{get;set;}
    public DateTime EnrolledAt{get;set;}
    public bool IsActive{get;set;}=true;
    public DateTime CreatedAt{get;set;}=DateTime.UtcNow;
}