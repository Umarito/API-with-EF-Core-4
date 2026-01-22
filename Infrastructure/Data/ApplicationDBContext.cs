using Npgsql;
using Microsoft.EntityFrameworkCore;
public class ApplicationDBContext(DbContextOptions<ApplicationDBContext> options): DbContext(options)
{
    public DbSet<Grade> Grades {get; set;}
    public DbSet<Group> Groups {get; set;}
    public DbSet<Student> Students {get; set;}
    public DbSet<Subject> Subjects {get; set;}
    public DbSet<StudentSubject> StudentSubjects {get; set;}
    public DbSet<Teacher> Teachers {get; set;}
}