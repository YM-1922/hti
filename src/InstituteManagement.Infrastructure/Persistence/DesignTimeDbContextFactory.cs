using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace InstituteManagement.Infrastructure.Persistence;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<InstituteDbContext>
{
    public InstituteDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<InstituteDbContext>();
        var connectionString = Environment.GetEnvironmentVariable("HTI_CONNECTION_STRING")
            ?? "Server=.\\SQLEXPRESS;Database=InstituteManagementDB;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true";

        optionsBuilder.UseSqlServer(connectionString, b =>
            b.MigrationsAssembly(typeof(InstituteDbContext).Assembly.FullName));

        return new InstituteDbContext(optionsBuilder.Options);
    }
}
