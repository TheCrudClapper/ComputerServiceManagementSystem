using ComputerRepairService.Application.Services;
using ComputerRepairService.Domain.Entities;
using Xunit;

namespace ComputerRepairService.Tests;

public class DateFilterTests
{
    [Fact]
    public void DateCreatedTo_IncludesRecordsCreatedLaterThatDay()
    {
        using var uow = new SqliteTestUnitOfWork();
        var day = new DateTime(2026, 5, 10);

        uow.Context.Customers.Add(new Customer
        {
            FirstName = "Anna",
            Surname = "Nowak",
            IsActive = true,
            DateCreated = day.AddHours(16).AddMinutes(30),
            Address = new Address { PostalCity = "Warsaw", PostalCode = "00-001", Country = "Poland", IsActive = true }
        });
        uow.Context.Customers.Add(new Customer
        {
            FirstName = "Piotr",
            Surname = "Zieliński",
            IsActive = true,
            DateCreated = day.AddDays(1),
            Address = new Address { PostalCity = "Warsaw", PostalCode = "00-001", Country = "Poland", IsActive = true }
        });
        uow.SaveChanges();

        var service = new CustomerService(uow) { DateCreatedTo = day };

        var result = service.GetModels();

        Assert.Single(result);
        Assert.Equal("Anna", result[0].FirstName);
    }

    [Fact]
    public void PartCategorySearch_UsesPartialMatch()
    {
        using var uow = new SqliteTestUnitOfWork();
        uow.Context.PartCategories.Add(new PartCategory
        {
            CategoryName = "Graphic Cards",
            IsActive = true,
            DateCreated = DateTime.Now
        });
        uow.SaveChanges();

        var service = new PartCategoryService(uow)
        {
            SearchProperty = nameof(PartCategory.CategoryName),
            SearchInput = "Graphic"
        };

        Assert.Single(service.GetModels());
    }
}
