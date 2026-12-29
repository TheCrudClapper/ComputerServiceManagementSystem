using ComputerRepairService.Application.Common.Interfaces;
using ComputerRepairService.Application.Dtos;
using ComputerRepairService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ComputerRepairService.Application.Services;

public class JobPartService : BaseService<JobPartDto, JobPart>
{
    public JobPartService(IUnitOfWork unitOfWork) : base(unitOfWork)
    {
    }

    public int availablePartQuantity { get; set; }

    public override void AddOrUpdateModel(JobPart model)
    {
        UnitOfWork.ExecuteInTransaction(() =>
        {
            if (model.Id == default)
            {
                SubtractFromStock(model.PartId, model.QuantityUsed);
                model.IsActive = true;
                model.DateCreated = DateTime.Now;
                Repository<JobPart>().Add(model);
                return;
            }

            // Read the persisted values without tracking so that editing an entity already
            // tracked by the same unit of work still computes the correct stock delta.
            var original = Read<JobPart>()
                .Where(item => item.Id == model.Id)
                .Select(item => new { item.PartId, item.QuantityUsed })
                .FirstOrDefault()
                ?? throw new KeyNotFoundException($"Job part {model.Id} was not found.");

            if (original.PartId == model.PartId)
            {
                var delta = model.QuantityUsed - original.QuantityUsed;
                if (delta > 0)
                {
                    SubtractFromStock(model.PartId, delta);
                }
                else if (delta < 0)
                {
                    AddToStock(model.PartId, -delta);
                }
            }
            else
            {
                AddToStock(original.PartId, original.QuantityUsed);
                SubtractFromStock(model.PartId, model.QuantityUsed);
            }

            model.DateEdited = DateTime.Now;
            Repository<JobPart>().Update(model);
        });
    }

    public override void DeleteModel(JobPartDto model)
    {
        UnitOfWork.ExecuteInTransaction(() =>
        {
            var jobPart = Set<JobPart>().FirstOrDefault(item => item.Id == model.Id);
            if (jobPart is null)
            {
                return;
            }

            AddToStock(jobPart.PartId, jobPart.QuantityUsed);
            jobPart.IsActive = false;
            jobPart.DateEdited = DateTime.Now;
            jobPart.DateDeleted = DateTime.Now;
        });
    }

    public override JobPart GetModel(int id) =>
        Set<JobPart>().First(item => item.Id == id);

    public override List<JobPartDto> GetModels() =>
        Read<JobPart>()
            .Where(item => item.IsActive)
            .Select(ToDto())
            .ToList();

    public override JobPart CreateModel() => new()
    {
        IsActive = true,
        DateCreated = DateTime.Now,
    };

    public override void UpdateModel(JobPart model)
    {
        model.DateEdited = DateTime.Now;
        Repository<JobPart>().Update(model);
        UnitOfWork.SaveChanges();
    }

    public List<JobPartDto> GetModelsBySelectedRepairID(int repairJobId) =>
        Read<JobPart>()
            .Where(item => item.IsActive && item.JobId == repairJobId)
            .Select(ToDto())
            .ToList();

    private static System.Linq.Expressions.Expression<Func<JobPart, JobPartDto>> ToDto() => item => new JobPartDto
    {
        Id = item.Id,
        Cost = item.Cost,
        PartId = item.PartId,
        PartCategory = item.Part.PartCategory != null ? item.Part.PartCategory.CategoryName : string.Empty,
        PartName = item.Part.PartName,
        RepairJobId = item.JobId,
        QuantityUsed = item.QuantityUsed,
        TotalCost = (item.Cost ?? 0) * item.QuantityUsed,
        DateCreated = item.DateCreated,
        DateEdited = item.DateEdited,
    };

    public int InitializeNumberOfActivePart() =>
        Read<Part>().Count(item => item.IsActive);

    /// <summary>Fills the cost field with the default unit price of the selected part.</summary>
    public decimal GetPartCostByPartId(int partId) =>
        Read<Part>().Where(item => item.Id == partId).Select(item => item.UnitPrice).FirstOrDefault();

    public int GetPartAvailableQuantity(int partId) =>
        Read<Part>().Where(item => item.IsActive && item.Id == partId).Select(item => item.QuantityInStock).FirstOrDefault();

    public string GetPartNameById(int partId) =>
        Read<Part>().Where(item => item.Id == partId).Select(item => item.PartName).FirstOrDefault() ?? string.Empty;

    /// <summary>Subtracts the used quantity of a part from stock.</summary>
    public void SubstractQuantityUsedFromDatabase(int partId, int quantityUsed)
    {
        if (quantityUsed <= 0)
        {
            return;
        }

        UnitOfWork.ExecuteInTransaction(() => SubtractFromStock(partId, quantityUsed));
    }

    /// <summary>Adds back the quantity of a part to stock when it is removed from a job.</summary>
    public void RevertUsedPart(int partId, int quantityUsed)
    {
        if (quantityUsed <= 0)
        {
            return;
        }

        UnitOfWork.ExecuteInTransaction(() => AddToStock(partId, quantityUsed));
    }

    private void SubtractFromStock(int partId, int quantity)
    {
        var part = Set<Part>().FirstOrDefault(item => item.Id == partId && item.IsActive)
            ?? throw new InvalidOperationException("Selected part does not exist or is inactive.");

        if (part.QuantityInStock < quantity)
        {
            throw new InvalidOperationException($"Not enough stock for part '{part.PartName}'. Available: {part.QuantityInStock}.");
        }

        part.QuantityInStock -= quantity;
        part.DateEdited = DateTime.Now;
    }

    private void AddToStock(int partId, int quantity)
    {
        var part = Set<Part>().FirstOrDefault(item => item.Id == partId);
        if (part is null)
        {
            return;
        }

        part.QuantityInStock += quantity;
        part.DateEdited = DateTime.Now;
    }

    public override List<SearchComboBoxDto> GetSearchComboBoxDtos() => new()
    {
        new SearchComboBoxDto { DisplayName = "Part", PropertyTitle = nameof(JobPartDto.PartName) },
        new SearchComboBoxDto { DisplayName = "Category", PropertyTitle = nameof(JobPartDto.PartCategory) },
        new SearchComboBoxDto { DisplayName = "Repair Job", PropertyTitle = nameof(JobPartDto.RepairJobId) },
    };

    public override List<SearchComboBoxDto> GetOrderByComboBoxDtos() => new()
    {
        new SearchComboBoxDto { DisplayName = "Part", PropertyTitle = nameof(JobPartDto.PartName) },
        new SearchComboBoxDto { DisplayName = "Quantity", PropertyTitle = nameof(JobPartDto.QuantityUsed) },
        new SearchComboBoxDto { DisplayName = "Total Cost", PropertyTitle = nameof(JobPartDto.TotalCost) },
        new SearchComboBoxDto { DisplayName = "Date Created", PropertyTitle = nameof(JobPartDto.DateCreated) },
    };

    public override string ValidateProperty(string columnName, JobPart model)
    {
        if (columnName == nameof(JobPart.QuantityUsed))
        {
            if (model.QuantityUsed == default)
            {
                return "Part quantity can't be 0";
            }

            if (model.QuantityUsed < 0)
            {
                return "Part quantity can't be negative";
            }

            var available = availablePartQuantity > 0
                ? availablePartQuantity
                : GetPartAvailableQuantity(model.PartId);

            if (model.Id != default)
            {
                available += Read<JobPart>()
                    .Where(item => item.Id == model.Id)
                    .Select(item => item.QuantityUsed)
                    .FirstOrDefault();
            }

            if (model.QuantityUsed > available)
            {
                return "Too many parts used, correct your number";
            }
        }

        return string.Empty;
    }
}
