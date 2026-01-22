using System.ComponentModel.DataAnnotations;

public class StudentInsertDto
{
    public string? FullName{get;set;}=null!;
    public DateTime BirthDate{get;set;}
    public string Phone{get;set;}=null!;
    public string Email{get;set;}=null!;
    public bool IsActive{get;set;}=true;
    public int GroupId{get;set;}
}
public class StudentUpdateDto
{
    public int Id{get;set;}
    public string? FullName{get;set;}=null!;
    public DateTime BirthDate{get;set;}
    public string Phone{get;set;}=null!;
    public string Email{get;set;}=null!;
    public bool IsActive{get;set;}=true;
    public int GroupId{get;set;}
}
public class StudentGetDto
{
    public int Id{get;set;}
    public string? FullName{get;set;}=null!;
    public DateTime BirthDate{get;set;}
    public string Phone{get;set;}=null!;
    public string Email{get;set;}=null!;
    public bool IsActive{get;set;}=true;
    public int GroupId{get;set;}
    public DateTime CreatedAt{get;set;}=DateTime.UtcNow;
}