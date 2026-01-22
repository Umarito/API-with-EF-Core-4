using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class TeacherConfiguration : IEntityTypeConfiguration<Teacher>
{
    public void Configure(EntityTypeBuilder<Teacher> builder)
    {
        builder.ToTable("Teachers");
        builder.HasKey(g => g.Id);
        builder.Property(g => g.FullName).IsRequired().HasMaxLength(150);
        builder.Property(g => g.Phone).IsRequired().HasMaxLength(13);
        builder.HasIndex(g => g.Email).IsUnique();
        builder.Property(g => g.IsActive).HasDefaultValueSql("true");
    }
}