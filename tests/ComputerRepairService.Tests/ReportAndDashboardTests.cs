using ComputerRepairService.Application.Services;
using ComputerRepairService.Domain.Entities;
using Xunit;

namespace ComputerRepairService.Tests;

public class ReportAndDashboardTests
{
    [Fact]
    public void Raport_CountsOrderedPartQuantityAndExcludesFinishedRepairs()
    {
        using var uow = new SqliteTestUnitOfWork();
        var now = DateTime.Now;

        uow.Context.JobStatuses.RemoveRange(uow.Context.JobStatuses);
        uow.SaveChanges();

        uow.Context.PartOrders.Add(new PartOrder
        {
            QuantityOrdered = 7,
            SupplierId = 1,
            PartId = 1,
            OrderDate = now,
            IsActive = true,
            DateCreated = now
        });
        uow.Context.JobStatuses.Add(new JobStatus { Id = 1, StatusName = "Finished", IsActive = true, DateCreated = now });
        uow.Context.JobStatuses.Add(new JobStatus { Id = 2, StatusName = "Pending", IsActive = true, DateCreated = now });
        uow.Context.RepairJobs.Add(new RepairJob { CustomerId = 1, JobStatus = 1, IsActive = true, DateCreated = now });
        uow.Context.RepairJobs.Add(new RepairJob { CustomerId = 1, JobStatus = 2, IsActive = true, DateCreated = now });
        uow.SaveChanges();

        var report = new RaportService(uow).GetRaportDto();

        Assert.Equal(7, report.TotalOrderedParts);
        Assert.Equal(1, report.ActiveRepairs);
    }

    [Fact]
    public void Dashboard_FeedbackLabelsAreZeroPaddedAndSorted()
    {
        using var uow = new SqliteTestUnitOfWork();
        var earlier = DateTime.Today.AddMonths(-4);
        var later = DateTime.Today.AddMonths(-2);
        uow.Context.Feedbacks.AddRange(
            new Feedback { JobId = 1, FeedbackText = "Good", Rating = 4, IsActive = true, DateCreated = earlier },
            new Feedback { JobId = 1, FeedbackText = "Great", Rating = 5, IsActive = true, DateCreated = later },
            new Feedback { JobId = 1, FeedbackText = "Bad", Rating = 1, IsActive = false, DateCreated = later.AddDays(1) });
        uow.SaveChanges();

        var result = new DashboardService(uow).GetAvgFeedbackValueInTime();

        Assert.Equal(2, result.Count);
        Assert.Equal($"{earlier.Year:D4}-{earlier.Month:D2}", result[0].Label);
        Assert.Equal($"{later.Year:D4}-{later.Month:D2}", result[1].Label);
        Assert.Equal(5, result[1].Value);
    }

    [Fact]
    public void Dashboard_InvoiceValuesIncludeTodaysInvoices()
    {
        using var uow = new SqliteTestUnitOfWork();
        var today = DateTime.Now;
        uow.Context.Invoices.Add(new Invoice
        {
            JobId = 1,
            TotalCost = 250m,
            PaymentStatus = "Pending",
            IsActive = true,
            DateOfIssue = today,
            DateCreated = today
        });
        uow.SaveChanges();

        var result = new DashboardService(uow).GetInvoiceValuesInTime();

        Assert.Single(result);
        Assert.Equal(250, result[0].Value);
    }
}
