using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.ToTable("Students");
        builder.HasKey(g => g.Id);
        builder.Property(g => g.FullName).IsRequired().HasMaxLength(150);
        builder.Property(g => g.Phone).IsRequired().HasMaxLength(13);
        builder.HasIndex(g => g.Email).IsUnique();
        builder.Property(g => g.IsActive).HasDefaultValueSql("true");
        builder.HasOne(g => g.Group).WithMany(s => s.Students).HasForeignKey(s => s.GroupId).OnDelete(DeleteBehavior.Cascade);
    }
}