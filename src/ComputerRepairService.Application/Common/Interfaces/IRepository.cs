namespace ComputerRepairService.Application.Common.Interfaces;

/// <summary>
/// Persistence abstraction for an aggregate/entity root.
/// Keeps Entity Framework Core confined to the infrastructure layer.
/// </summary>
public interface IRepository<TEntity> where TEntity : class
{
    IQueryable<TEntity> AsQueryable(bool asNoTracking = true);

    TEntity? GetById(int id);

    void Add(TEntity entity);

    void Update(TEntity entity);

    void Remove(TEntity entity);
}
