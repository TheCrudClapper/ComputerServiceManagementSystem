using System.Text.RegularExpressions;
using ComputerRepairService.Domain.Entities;

namespace ComputerRepairService.Application.Common;

public static class ValidationHelpers
{
    public static readonly string[] AddressPropertyNames =
    {
        nameof(Address.PostalCity),
        nameof(Address.PostalCode),
        nameof(Address.Country),
        nameof(Address.HouseNumber),
    };

    public static string? ValidatePhoneNumber(string? phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
        {
            return null;
        }

        if (phoneNumber.Any(character => !(char.IsDigit(character) || character is '+' or '-' or ' ')))
        {
            return "Phone number can contain only digits, '+', '-' and spaces";
        }

        var digitCount = phoneNumber.Count(char.IsDigit);
        if (digitCount is < 9 or > 15)
        {
            return "Phone number must contain between 9 and 15 digits";
        }

        return null;
    }

    public static string? ValidateEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return null;
        }

        return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")
            ? null
            : "Please, provide valid email";
    }

    public static string? ValidateAddressField(Address? address, string columnName)
    {
        if (address is null)
        {
            return "Address is required";
        }

        if (columnName == nameof(Address.PostalCity))
        {
            if (string.IsNullOrWhiteSpace(address.PostalCity))
            {
                return "Postal City is required";
            }

            if (address.PostalCity.All(char.IsDigit))
            {
                return "Postal City cannot be a number";
            }
        }
        else if (columnName == nameof(Address.PostalCode))
        {
            if (string.IsNullOrWhiteSpace(address.PostalCode))
            {
                return "Postal Code is required";
            }
        }
        else if (columnName == nameof(Address.Country))
        {
            if (string.IsNullOrWhiteSpace(address.Country))
            {
                return "Country is required";
            }
        }
        else if (columnName == nameof(Address.HouseNumber))
        {
            if (string.IsNullOrWhiteSpace(address.HouseNumber))
            {
                return "House Number is required";
            }

            if (address.HouseNumber.Length > 16)
            {
                return "House Number is too long";
            }
        }

        return null;
    }
}
