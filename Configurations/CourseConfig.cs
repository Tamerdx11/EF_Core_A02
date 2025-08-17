using EF_Core_A02.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EF_Core_A02.Configurations;

internal class CourseConfig : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.ToTable("Courses", t =>
        {
            t.HasCheckConstraint("CK_Course_Duration", "Duration >= 10 AND Duration <= 120");
        });

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(30)
            .HasColumnType("NVarChar");

        builder.Property(c => c.Duration)
            .IsRequired();

        builder.Property(c => c.Description)
            .HasMaxLength(200)
            .HasColumnType("NVarChar");

        builder.HasOne(c => c.Topic)
            .WithMany(t => t.Courses)
            .HasForeignKey(c => c.Top_Id)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
