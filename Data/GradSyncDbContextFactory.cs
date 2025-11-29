using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Data
{
    public class GradSyncDbContextFactory : IDesignTimeDbContextFactory<GradSyncDbContext>
    {
        public GradSyncDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<GradSyncDbContext>();
            optionsBuilder.UseSqlServer("Server=localhost\\MSSQLSERVER07;database=GradSyncDb;Integrated Security=True;MultipleActiveResultSets=True;Encrypt=True;TrustServerCertificate=True;");

            return new GradSyncDbContext(optionsBuilder.Options);
        }
    }
}
