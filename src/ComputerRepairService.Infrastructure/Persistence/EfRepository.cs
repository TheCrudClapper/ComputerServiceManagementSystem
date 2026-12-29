using ComputerRepairService.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ComputerRepairService.Infrastructure.Persistence;

public sealed class EfRepository<TEntity> : IRepository<TEntity> where TEntity : class
{
    private readonly DatabaseContext _context;

    public EfRepository(DatabaseContext context) => _context = context;

    public IQueryable<TEntity> AsQueryable(bool asNoTracking = true) =>
        asNoTracking ? _context.Set<TEntity>().AsNoTracking() : _context.Set<TEntity>();

    public TEntity? GetById(int id) => _context.Set<TEntity>().Find(id);

    public void Add(TEntity entity) => _context.Set<TEntity>().Add(entity);

    public void Update(TEntity entity) => _context.Set<TEntity>().Update(entity);

    public void Remove(TEntity entity) => _context.Set<TEntity>().Remove(entity);
}
