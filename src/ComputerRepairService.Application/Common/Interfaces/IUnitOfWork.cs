namespace ComputerRepairService.Application.Common.Interfaces;

/// <summary>
/// Coordinates repositories sharing a single database context/transaction.
/// </summary>
public interface IUnitOfWork : IDisposable
{
    IRepository<TEntity> Repository<TEntity>() where TEntity : class;

    int SaveChanges();

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    /// <summary>Executes an action and all its repository changes inside a single transaction.</summary>
    void ExecuteInTransaction(Action action);
}
