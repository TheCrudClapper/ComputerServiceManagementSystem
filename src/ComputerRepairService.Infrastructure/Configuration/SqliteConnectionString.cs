using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;

namespace ComputerRepairService.Infrastructure.Configuration;

public static class SqliteConnectionString
{
    public const string DefaultConnectionStringName = "DefaultConnection";
    public const string DefaultDataSource = @"%LOCALAPPDATA%\ComputerRepairService\ComputerRepairShop.db";

    /// <summary>
    /// Resolves the configured SQLite connection string, expanding environment variables
    /// and creating the database directory when needed.
    /// </summary>
    public static string Resolve(IConfiguration? configuration)
    {
        var raw = configuration?.GetConnectionString(DefaultConnectionStringName);
        if (string.IsNullOrWhiteSpace(raw))
        {
            raw = $"Data Source={DefaultDataSource}";
        }

        var builder = new SqliteConnectionStringBuilder(raw);
        builder.DataSource = ResolveDataSource(builder.DataSource);
        return builder.ToString();
    }

    private static string ResolveDataSource(string dataSource)
    {
        if (string.Equals(dataSource, ":memory:", StringComparison.OrdinalIgnoreCase))
        {
            return dataSource;
        }

        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var expanded = dataSource
            .Replace("%LOCALAPPDATA%", localAppData, StringComparison.OrdinalIgnoreCase)
            .Replace("${LOCALAPPDATA}", localAppData, StringComparison.OrdinalIgnoreCase);
        expanded = Environment.ExpandEnvironmentVariables(expanded);

        if (!Path.IsPathRooted(expanded))
        {
            expanded = Path.Combine(AppContext.BaseDirectory, expanded);
        }

        var directory = Path.GetDirectoryName(expanded);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        return expanded;
    }
}
