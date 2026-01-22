using System.ComponentModel.DataAnnotations;

public class Student : BaseEntity
{
    public string FullName{get;set;}=null!;
    public DateTime BirthDate{get;set;}
    public string Phone{get;set;}=null!;
    public string Email{get;set;}=null!;
    public bool IsActive{get;set;}=true;
    public int GroupId{get;set;}
    public Group? Group{get;set;}
    public List<Grade>? Grades{get;set;}
    public List<StudentSubject>? StudentSubjects{get;set;}
}