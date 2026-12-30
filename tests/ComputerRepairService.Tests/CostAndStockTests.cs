using ComputerRepairService.Application.Services;
using ComputerRepairService.Domain.Entities;
using Xunit;

namespace ComputerRepairService.Tests;

public class CostAndStockTests
{
    [Fact]
    public void InvoiceAndRepairCosts_MultiplyPartCostByQuantityUsed()
    {
        using var uow = new SqliteTestUnitOfWork();
        SeedJobWithParts(uow, quantityUsed: 3, unitCost: 20m, serviceCost: 50m);

        var invoiceService = new InvoiceService(
            uow,
            new JobServiceService(uow),
            new JobPartService(uow));
        var repairService = new RepairJobService(
            uow,
            new JobServiceService(uow),
            new JobPartService(uow));

        var invoiceTotals = invoiceService.CalculateTotalCosts(1);
        var repairTotals = repairService.CalculateTotalCosts(1);

        Assert.Equal(50m, invoiceTotals.TotalServicesCost);
        Assert.Equal(60m, invoiceTotals.TotalPartsCost);
        Assert.Equal(110m, invoiceTotals.TotalCost);

        Assert.Equal(50m, repairTotals.TotalServicesCost);
        Assert.Equal(60m, repairTotals.TotalPartsCost);
        Assert.Equal(110m, repairTotals.TotalCost);
    }

    [Fact]
    public void CalculateTotalCosts_DoesNotFlushPendingChanges()
    {
        using var uow = new SqliteTestUnitOfWork("shared-db");
        SeedJobWithParts(uow, quantityUsed: 1, unitCost: 10m, serviceCost: 5m);

        var repair = uow.Context.RepairJobs.Find(1)!;
        repair.IssueDescription = "Unsaved draft";

        var service = new RepairJobService(uow, new JobServiceService(uow), new JobPartService(uow));
        service.CalculateTotalCosts(1);

        using var verify = new SqliteTestUnitOfWork("shared-db");
        Assert.Null(verify.Context.RepairJobs.Find(1)!.IssueDescription);
    }

    [Fact]
    public void JobPartService_AdjustsStockOnCreateEditAndDelete()
    {
        using var uow = new SqliteTestUnitOfWork();
        uow.Context.Parts.Add(new Part
        {
            Id = 1,
            PartName = "RAM",
            QuantityInStock = 10,
            UnitPrice = 100m,
            IsActive = true,
            DateCreated = DateTime.Now
        });
        uow.SaveChanges();

        var service = new JobPartService(uow);
        var jobPart = new JobPart { JobId = 1, PartId = 1, QuantityUsed = 3, Cost = 100m };
        service.AddOrUpdateModel(jobPart);
        Assert.Equal(7, service.GetPartAvailableQuantity(1));

        jobPart.QuantityUsed = 5;
        service.AddOrUpdateModel(jobPart);
        Assert.Equal(5, service.GetPartAvailableQuantity(1));

        service.DeleteModel(new Application.Dtos.JobPartDto { Id = jobPart.Id, PartId = 1, QuantityUsed = 5 });
        Assert.Equal(10, service.GetPartAvailableQuantity(1));
    }

    [Fact]
    public void JobPartService_EditValidationUsesCurrentStockPlusExistingUsage()
    {
        using var uow = new SqliteTestUnitOfWork();
        uow.Context.Parts.Add(new Part
        {
            Id = 1,
            PartName = "SSD",
            QuantityInStock = 5,
            UnitPrice = 100m,
            IsActive = true,
            DateCreated = DateTime.Now
        });
        uow.SaveChanges();

        var service = new JobPartService(uow);
        service.AddOrUpdateModel(new JobPart { JobId = 1, PartId = 1, QuantityUsed = 3, Cost = 100m });

        var edited = service.GetModel(1);
        edited.QuantityUsed = 5;

        Assert.Empty(service.ValidateAll(edited));
        service.AddOrUpdateModel(edited);
        Assert.Equal(0, service.GetPartAvailableQuantity(1));
    }

    private static void SeedJobWithParts(SqliteTestUnitOfWork uow, int quantityUsed, decimal unitCost, decimal serviceCost)
    {
        uow.Context.Parts.Add(new Part
        {
            Id = 1,
            PartName = "CPU",
            QuantityInStock = 10,
            UnitPrice = unitCost,
            IsActive = true,
            DateCreated = DateTime.Now
        });
        uow.Context.RepairJobs.Add(new RepairJob
        {
            Id = 1,
            CustomerId = 1,
            JobStatus = 1,
            IsActive = true,
            DateCreated = DateTime.Now,
            TotalCost = 0
        });
        uow.Context.JobParts.Add(new JobPart
        {
            JobId = 1,
            PartId = 1,
            QuantityUsed = quantityUsed,
            Cost = unitCost,
            IsActive = true,
            DateCreated = DateTime.Now
        });
        uow.Context.JobServices.Add(new JobService
        {
            JobId = 1,
            ServiceId = 1,
            Cost = serviceCost,
            IsActive = true,
            DateCreated = DateTime.Now
        });
        uow.SaveChanges();
    }
}
