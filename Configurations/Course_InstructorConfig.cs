using EF_Core_A02.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EF_Core_A02.Configurations;

internal class Course_InstructorConfig : IEntityTypeConfiguration<Course_Instructors>
{
    public void Configure(EntityTypeBuilder<Course_Instructors> builder)
    {
        builder.ToTable("Course_Instructors")
            .HasKey(e => new { e.Inst_Id, e.Course_Id });

        builder.Property(e => e.Evaluation)
            .HasColumnType("NVarChar");

        builder.HasOne(e => e.Course)
            .WithMany(e => e.Course_Instructors)
            .HasForeignKey(e => e.Course_Id)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(e => e.Instructor)
            .WithMany(e => e.Course_Instructors)
            .HasForeignKey(e => e.Inst_Id)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
