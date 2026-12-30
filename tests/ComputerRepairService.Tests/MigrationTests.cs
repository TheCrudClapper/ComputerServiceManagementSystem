using ComputerRepairService.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ComputerRepairService.Tests;

public class MigrationTests
{
    [Fact]
    public void InitialMigration_CreatesAllTablesAndSeedsDefaultData()
    {
        var dbPath = Path.Combine(Path.GetTempPath(), $"csms-migration-{Guid.NewGuid():N}.db");
        try
        {
            var connectionString = new SqliteConnectionStringBuilder { DataSource = dbPath, Pooling = false }.ToString();
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseSqlite(connectionString)
                .Options;

            using (var context = new DatabaseContext(options))
            {
                context.Database.Migrate();

                Assert.Equal(4, context.JobStatuses.Count());
                Assert.Equal(3, context.Roles.Count());
                Assert.Contains(context.JobStatuses, status => status.StatusName == "Finished");
            }

            using var connection = new SqliteConnection(connectionString);
            connection.Open();
            var tables = new HashSet<string>();
            using (var command = connection.CreateCommand())
            {
                command.CommandText = "SELECT name FROM sqlite_master WHERE type='table'";
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    tables.Add(reader.GetString(0));
                }
            }

            string[] expectedTables =
            [
                "Addresses", "Customers", "Employees", "Feedbacks", "Invoices", "JobParts",
                "JobServices", "JobStatuses", "Parts", "PartCategories", "PartOrders",
                "Payments", "PaymentMethods", "RepairJobs", "Roles", "Schedules", "Services", "Suppliers"
            ];
            Assert.All(expectedTables, table => Assert.Contains(table, tables));
            Assert.Contains("__EFMigrationsHistory", tables);
        }
        finally
        {
            if (File.Exists(dbPath))
            {
                File.Delete(dbPath);
            }
        }
    }
}
