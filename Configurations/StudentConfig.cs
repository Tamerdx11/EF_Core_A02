using EF_Core_A02.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EF_Core_A02.Configurations;

internal class StudentConfig : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.ToTable("Students", e =>
        {
            e.HasCheckConstraint("CK_Students_Age", "[Age] >= 18 AND [Age] <= 28");
        });

        builder.HasKey(s => s.Id);

        builder.Property(s => s.FName)
            .IsRequired()
            .HasMaxLength(30)
            .HasColumnType("NVarChar");

        builder.Property(s => s.LName)
            .IsRequired()
            .HasMaxLength(30)
            .HasColumnType("NVarChar");

        builder.Property(s => s.Address)
            .IsRequired()
            .HasMaxLength(50)
            .HasColumnType("NVarChar");

        builder.HasOne(s => s.Department)
            .WithMany(d => d.Students)
            .HasForeignKey(s => s.Dep_Id)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
