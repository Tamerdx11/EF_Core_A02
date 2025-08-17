using Microsoft.EntityFrameworkCore;

namespace EF_Core_A02.Data;

internal class ITIContext : DbContext
{
    override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("server = .; database = ITI2; trusted_connection = true; TrustServerCertificate = true");
    }
    override protected void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ITIContext).Assembly);
    }
}
