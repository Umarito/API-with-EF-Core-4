public class Grade : BaseEntity
{
    public int StudentId{get;set;}
    public Student? Student{get;set;}
    public int SubjectId{get;set;}
    public Subject? Subject{get;set;}
    public int TeacherId{get;set;}
    public Teacher? Teacher{get;set;}
    public int GradeValue{get;set;}
    public string GradeType{get;set;}=null!;
    public DateTime GradedAt{get;set;}
    public string? Comment{get;set;}
}