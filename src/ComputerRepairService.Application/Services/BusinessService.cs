using ComputerRepairService.Application.Common.Interfaces;

namespace ComputerRepairService.Application.Services;

public abstract class BusinessService
{
    protected BusinessService(IUnitOfWork unitOfWork)
    {
        UnitOfWork = unitOfWork;
    }

    protected IUnitOfWork UnitOfWork { get; }

    protected IQueryable<TEntity> Set<TEntity>() where TEntity : class =>
        UnitOfWork.Repository<TEntity>().AsQueryable(asNoTracking: false);

    protected IQueryable<TEntity> Read<TEntity>() where TEntity : class =>
        UnitOfWork.Repository<TEntity>().AsQueryable(asNoTracking: true);
}
