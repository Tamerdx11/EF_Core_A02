using EF_Core_A02.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EF_Core_A02.Configurations;

internal class Stud_CourseConfig : IEntityTypeConfiguration<Stud_Course>
{
    public void Configure(EntityTypeBuilder<Stud_Course> builder)
    {
        builder.ToTable("Stud_Courses", e =>
        {
            e.HasCheckConstraint("CK_Stud_Courses_Grade", "[Grade] >= 0 AND [Grade] <= 100");
        });

        builder.HasKey(e => new { e.Stud_Id, e.Course_Id });

        builder.Property(e => e.Grade)
            .IsRequired();

        builder.HasOne(x => x.Student)
            .WithMany(s => s.Stud_Courses)
            .HasForeignKey(x => x.Stud_Id)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Course)
            .WithMany(c => c.Stud_Courses)
            .HasForeignKey(x => x.Course_Id)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
