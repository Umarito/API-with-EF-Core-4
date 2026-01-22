public class Subject : BaseEntity
{
    public string Name{get;set;}=null!;
    public string Description{get;set;}=null!;
    public int Hours{get;set;}=1;
    public List<StudentSubject>? StudentSubjects{get;set;}
    public List<Grade>? Grades{get;set;}
}