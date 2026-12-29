using ComputerRepairService.Application.Common.Interfaces;

namespace ComputerRepairService.Infrastructure.Persistence;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly DatabaseContext _context;
    private readonly Dictionary<Type, object> _repositories = new();

    public UnitOfWork(DatabaseContext context) => _context = context;

    public IRepository<TEntity> Repository<TEntity>() where TEntity : class
    {
        if (!_repositories.TryGetValue(typeof(TEntity), out var repository))
        {
            repository = new EfRepository<TEntity>(_context);
            _repositories.Add(typeof(TEntity), repository);
        }

        return (IRepository<TEntity>)repository;
    }

    public int SaveChanges() => _context.SaveChanges();

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);

    public void ExecuteInTransaction(Action action)
    {
        using var transaction = _context.Database.BeginTransaction();
        try
        {
            action();
            _context.SaveChanges();
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void Dispose() => _context.Dispose();
}
