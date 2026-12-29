using ComputerRepairService.Infrastructure.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace ComputerRepairService.Infrastructure.Persistence;

/// <summary>
/// Design-time factory used by "dotnet ef migrations" and "dotnet ef database update".
/// </summary>
public class DatabaseContextFactory : IDesignTimeDbContextFactory<DatabaseContext>
{
    public DatabaseContext CreateDbContext(string[] args)
    {
        var basePath = Directory.GetCurrentDirectory();
        var candidates = new[]
        {
            Path.Combine(AppContext.BaseDirectory, "appsettings.json"),
            Path.Combine(basePath, "appsettings.json"),
            Path.Combine(basePath, "src", "ComputerRepairService.Presentation", "appsettings.json"),
        };

        IConfigurationRoot? configuration = null;
        foreach (var path in candidates)
        {
            if (File.Exists(path))
            {
                configuration = new ConfigurationBuilder()
                    .SetBasePath(Path.GetDirectoryName(path)!)
                    .AddJsonFile(path, optional: false)
                    .Build();
                break;
            }
        }

        var connectionString = SqliteConnectionString.Resolve(configuration);
        var options = new DbContextOptionsBuilder<DatabaseContext>()
            .UseSqlite(connectionString)
            .Options;

        return new DatabaseContext(options);
    }
}
