using ComputerRepairService.Application.Common.Interfaces;
using ComputerRepairService.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ComputerRepairService.Tests;

/// <summary>
/// Creates an isolated SQLite in-memory database (with the real EF migration model) per test.
/// </summary>
internal sealed class SqliteTestUnitOfWork : IUnitOfWork, IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly DatabaseContext _context;
    private readonly UnitOfWork _unitOfWork;

    public SqliteTestUnitOfWork(string? databaseName = null)
    {
        var name = databaseName ?? Guid.NewGuid().ToString("N");
        _connection = new SqliteConnection($"Data Source=file:{name};Mode=Memory;Cache=Shared");
        _connection.Open();

        // Unit tests focus on query/calculation logic and seed minimal rows.
        using (var pragma = _connection.CreateCommand())
        {
            pragma.CommandText = "PRAGMA foreign_keys = OFF;";
            pragma.ExecuteNonQuery();
        }

        var options = new DbContextOptionsBuilder<DatabaseContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new DatabaseContext(options);
        _context.Database.EnsureCreated();
        _unitOfWork = new UnitOfWork(_context);
    }

    public DatabaseContext Context => _context;

    public IRepository<TEntity> Repository<TEntity>() where TEntity : class => _unitOfWork.Repository<TEntity>();

    public int SaveChanges() => _unitOfWork.SaveChanges();

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _unitOfWork.SaveChangesAsync(cancellationToken);

    public void ExecuteInTransaction(Action action)
    {
        action();
        _unitOfWork.SaveChanges();
    }

    public void Dispose()
    {
        _unitOfWork.Dispose();
        _context.Dispose();
        _connection.Dispose();
    }
}
