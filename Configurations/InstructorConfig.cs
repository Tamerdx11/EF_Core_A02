using EF_Core_A02.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EF_Core_A02.Configurations;


internal class InstructorConfig : IEntityTypeConfiguration<Instructor>
{
    public void Configure(EntityTypeBuilder<Instructor> builder)
    {
        builder.ToTable("Instructors");

        builder.HasKey(i => i.Id);

        builder.Property(i => i.Name)
            .IsRequired()
            .HasMaxLength(30)
            .HasColumnType("NVarChar");

        builder.Property(i => i.Address)
            .HasMaxLength(50)
            .HasColumnType("NVarChar");

        builder.Property(i => i.Bonus)
            .HasColumnType("decimal(5,2)");

        builder.Property(i => i.Salary)
            .HasColumnType("decimal(12,2)");

        builder.Property(i => i.Hour_Rate)
            .HasColumnType("decimal(5,2)");

        builder.HasOne(i => i.Department)
            .WithMany(d => d.Instructors)
            .HasForeignKey(i => i.Dep_Id)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
