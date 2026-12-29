using ComputerRepairService.Application.Services;
using ComputerRepairService.Domain.Entities;
using ComputerRepairService.Domain.Enums;
using Xunit;

namespace ComputerRepairService.Tests;

public class CustomerValidationTests
{
    [Fact]
    public void IsValid_CatchesNestedAddressErrors()
    {
        using var uow = new SqliteTestUnitOfWork();
        var service = new CustomerService(uow);

        var customer = new Customer
        {
            FirstName = "Jan",
            Surname = "Kowalski",
            Address = new Address { PostalCity = "12", PostalCode = "", Country = "", HouseNumber = "" }
        };

        var errors = service.ValidateAll(customer);

        Assert.Contains("Postal City cannot be a number", errors);
        Assert.Contains("Postal Code is required", errors);
        Assert.Contains("Country is required", errors);
        Assert.Contains("House Number is required", errors);
        Assert.False(service.IsValid(customer));
    }

    [Fact]
    public void ValidateProperty_DoesNotThrowWhenAddressIsNull()
    {
        using var uow = new SqliteTestUnitOfWork();
        var service = new CustomerService(uow);

        var errors = service.ValidateAll(new Customer { FirstName = "Jan", Surname = "Kowalski" });

        Assert.All(errors, error => Assert.Equal("Address is required", error));
    }

    [Fact]
    public void ValidateProperty_AcceptsInternationalPhoneAndAlphanumericHouseNumber()
    {
        using var uow = new SqliteTestUnitOfWork();
        var service = new CustomerService(uow);

        var customer = CreateValidCustomer();
        customer.PhoneNumber = "+48 123-456-789";
        customer.Address.HouseNumber = "12A";

        Assert.Empty(service.ValidateAll(customer));
    }

    [Fact]
    public void HasPhoneNumber_DefaultsToNoFilter()
    {
        using var uow = new SqliteTestUnitOfWork();
        var service = new CustomerService(uow);

        Assert.Equal(YesNoEnum.NoFilter, service.HasPhoneNumber);
    }

    internal static Customer CreateValidCustomer() => new()
    {
        FirstName = "Jan",
        Surname = "Kowalski",
        Email = "jan@example.com",
        PhoneNumber = "123456789",
        IsActive = true,
        Address = new Address
        {
            PostalCity = "Warsaw",
            PostalCode = "00-001",
            Country = "Poland",
            HouseNumber = "12A",
            IsActive = true,
        }
    };
}
