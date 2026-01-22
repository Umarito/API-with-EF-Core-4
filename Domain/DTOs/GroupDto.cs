public class GroupInsertDto
{
    public string Name{get;set;}=null!;
    public DateTime StartDate{get;set;}
    public DateTime EndDate{get;set;}
    public bool IsActive{get;set;}=true;
    public int CuratorTeacherId{get;set;}
}
public class GroupUpdateDto
{
    public int Id{get;set;}
    public string Name{get;set;}=null!;
    public DateTime StartDate{get;set;}
    public DateTime EndDate{get;set;}
    public bool IsActive{get;set;}=true;
    public int CuratorTeacherId{get;set;}
}
public class GroupGetDto
{
    public int Id{get;set;}
    public string Name{get;set;}=null!;
    public DateTime StartDate{get;set;}
    public DateTime EndDate{get;set;}
    public bool IsActive{get;set;}=true;
    public int CuratorTeacherId{get;set;}
    public DateTime CreatedAt{get;set;}=DateTime.UtcNow;
}