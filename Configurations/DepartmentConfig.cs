using EF_Core_A02.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EF_Core_A02.Configurations;


internal class DepartmentConfig : IEntityTypeConfiguration<Department>
{
    public void Configure(EntityTypeBuilder<Department> builder)
    {
        builder.ToTable("Departments").HasKey(d => d.Id);

        builder.Property(d => d.Name)
            .HasMaxLength(30)
            .HasColumnType("NVarChar");

        builder.Property(d => d.Hiring_Date)
            .HasDefaultValueSql("GetDate()");

        builder.HasOne(d => d.Manager)
            .WithOne(m => m.ManagedDepartment)
            .HasForeignKey<Department>(d => d.MG_Id)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
