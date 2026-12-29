using ComputerRepairService.Application.Common.Interfaces;
using ComputerRepairService.Application.Dtos;

namespace ComputerRepairService.Application.Services;

/// <summary>
/// Base class for CRUD/application services.
/// <typeparam name="DtoType">DTO displayed in list views.</typeparam>
/// <typeparam name="ModelType">Entity used for create/edit operations.</typeparam>
/// </summary>
public abstract class BaseService<DtoType, ModelType>
    where ModelType : class, new()
{
    protected BaseService(IUnitOfWork unitOfWork)
    {
        UnitOfWork = unitOfWork;
    }

    protected IUnitOfWork UnitOfWork { get; }

    /// <summary>Returns a tracked queryable, equivalent to a DbSet on the underlying context.</summary>
    protected IQueryable<TEntity> Set<TEntity>() where TEntity : class =>
        UnitOfWork.Repository<TEntity>().AsQueryable(asNoTracking: false);

    /// <summary>Returns a no-tracking queryable suitable for read-only projections.</summary>
    protected IQueryable<TEntity> Read<TEntity>() where TEntity : class =>
        UnitOfWork.Repository<TEntity>().AsQueryable(asNoTracking: true);

    protected IRepository<TEntity> Repository<TEntity>() where TEntity : class =>
        UnitOfWork.Repository<TEntity>();

    public string? SearchInput { get; set; }

    public string? SearchProperty { get; set; }

    public string? OrderProperty { get; set; }

    public bool OrderAscending { get; set; } = true;

    public abstract List<DtoType> GetModels();

    public abstract ModelType GetModel(int id);

    public abstract void AddOrUpdateModel(ModelType model);

    public abstract void UpdateModel(ModelType model);

    public abstract void DeleteModel(DtoType model);

    public abstract List<SearchComboBoxDto> GetSearchComboBoxDtos();

    public abstract List<SearchComboBoxDto> GetOrderByComboBoxDtos();

    public virtual ModelType CreateModel() => new();

    /// <summary>Validates one property. Returns an empty string when valid or an error message otherwise.</summary>
    public virtual string ValidateProperty(string columnName, ModelType model) => string.Empty;

    /// <summary>
    /// Property names (including nested ones) that should be validated before saving.
    /// </summary>
    public virtual IEnumerable<string> GetValidatedProperties() =>
        typeof(ModelType).GetProperties().Select(property => property.Name);

    public IReadOnlyList<string> ValidateAll(ModelType model) =>
        GetValidatedProperties()
            .Select(propertyName => ValidateProperty(propertyName, model))
            .Where(error => !string.IsNullOrEmpty(error))
            .ToList();

    public bool IsValid(ModelType model) => ValidateAll(model).Count == 0;
}
