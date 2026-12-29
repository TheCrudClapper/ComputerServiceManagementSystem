using ComputerRepairService.Application.Common.Interfaces;
using ComputerRepairService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ComputerRepairService.Tests;

/// <summary>
/// Creates an isolated in-memory database and unit of work for each test.
/// </summary>
internal sealed class InMemoryUnitOfWork : IUnitOfWork, IDisposable
{
    private readonly DatabaseContext _context;
    private readonly UnitOfWork _unitOfWork;

    public InMemoryUnitOfWork(string? databaseName = null)
    {
        var options = new DbContextOptionsBuilder<DatabaseContext>()
            .UseInMemoryDatabase(databaseName ?? Guid.NewGuid().ToString())
            .Options;

        _context = new DatabaseContext(options);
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
    }
}
