using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class StudentSubjectConfiguration : IEntityTypeConfiguration<StudentSubject>
{
    public void Configure(EntityTypeBuilder<StudentSubject> builder)
    {
        builder.ToTable("StudentSubjects");
        builder.HasKey(g => g.Id);
        builder.Property(g => g.IsActive).HasDefaultValueSql("true");
        builder.Property(ss => ss.EnrolledAt).HasDefaultValueSql("NOW()");
    }
}