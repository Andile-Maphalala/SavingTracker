using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using SavingTracker.Data.Context;

namespace SavingTracker.Data
{
    /// <summary>
    /// Used by EF Core design-time tooling (dotnet ef) only.
    /// The connection string is a placeholder - it is not used when generating migrations.
    /// </summary>
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=savingtracker_design;Username=postgres;Password=postgres");
            return new AppDbContext(optionsBuilder.Options);
        }
    }
}
