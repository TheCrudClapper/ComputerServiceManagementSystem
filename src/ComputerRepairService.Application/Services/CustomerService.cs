using ComputerRepairService.Application.Common;
using ComputerRepairService.Domain.Entities;
using ComputerRepairService.Application.Common.Interfaces;
using ComputerRepairService.Domain.Enums;
using ComputerRepairService.Application.Dtos;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;

namespace ComputerRepairService.Application.Services
{
    public class CustomerService : BaseService<CustomerDto, Customer>
    {
        public DateTime? DateCreatedFrom { get; set; }
        public DateTime? DateCreatedTo { get; set; }
        public bool HasNip { get; set; }
        public YesNoEnum HasPhoneNumber { get; set; }
        public CustomerService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {

        }
        public override void AddOrUpdateModel(Customer model)
        {
            if (model.Id == default)
            {
                Repository<Customer>().Add(model);
                UnitOfWork.SaveChanges();
            }
            else
            {
                UpdateModel(model);
            }
        }

        public override void DeleteModel(CustomerDto model)
        {
            Customer customer = Set<Customer>().First(item => item.Id == model.Id);
            customer.IsActive = false;
            customer.DateEdited = DateTime.Now;
            customer.DateDeleted = DateTime.Now;
            UnitOfWork.SaveChanges();
        }

        public override Customer GetModel(int id)
        {
            return Set<Customer>().Include(item => item.Address).First(item => item.Id == id);
        }

        public override List<CustomerDto> GetModels()
        {
            IQueryable<Customer> customers = Set<Customer>().Include(item => item.Address).Where(item => item.IsActive);
            if (!string.IsNullOrEmpty(SearchInput))
            {
                switch (SearchProperty)
                {
                    case nameof(Customer.FirstName):
                        customers = customers.Where(item => item.FirstName.Contains(SearchInput));
                        break;
                    case nameof(Customer.Nip):
                        customers = customers.Where(item => item.Nip != null && item.Nip.Contains(SearchInput));
                        break;
                    case nameof(Customer.Address.Place):
                        customers = customers.Where(item => item.Address.Place != null && item.Address.Place.Contains(SearchInput));
                        break;
                }
            }
            if (HasNip)
            {
                customers = customers.Where(item => !string.IsNullOrEmpty(item.Nip));
            }
            switch (HasPhoneNumber)
            {
                case YesNoEnum.Yes:
                    customers = customers.Where(item => !string.IsNullOrEmpty(item.PhoneNumber));
                    break;
                case YesNoEnum.No:
                    customers = customers.Where(item => string.IsNullOrEmpty(item.PhoneNumber));
                    break;
            }
            if (DateCreatedFrom != null)
            {
                customers = customers.Where(item => item.DateCreated >= DateCreatedFrom);
            }
            if (DateCreatedTo != null)
            {
                var endOfDay = DateCreatedTo.Value.Date.AddDays(1).AddTicks(-1);
                customers = customers.Where(item => item.DateCreated <= endOfDay);
            }
            IQueryable<CustomerDto> customerDtos = customers.Select(item => new CustomerDto()
            {
                Id = item.Id,
                DateCreated = item.DateCreated,
                DateEdited = item.DateEdited,
                Email = item.Email,
                FirstName = item.FirstName,
                Title = item.Title,
                Surname = item.Surname,
                Nip = item.Nip,
                PhoneNumber = item.PhoneNumber,
                Place = item.Address.Place,
                Street = item.Address.Street,
                HouseNumber = item.Address!.HouseNumber,
            });
            switch (OrderProperty)
            {
                case nameof(Customer.FirstName):
                    customerDtos = OrderAscending ? customerDtos.OrderBy(item => item.FirstName) : customerDtos.OrderByDescending(item => item.FirstName);
                    break;
                case nameof(Customer.Surname):
                    customerDtos = OrderAscending ? customerDtos.OrderBy(item => item.Surname) : customerDtos.OrderByDescending(item => item.Surname);
                    break;
                case nameof(Customer.Address.Place):
                    customerDtos = OrderAscending ? customerDtos.OrderBy(item => item.Place) : customerDtos.OrderByDescending(item => item.Place);
                    break;
            }
            return customerDtos.ToList();
        }
        public override Customer CreateModel()
        {
            return new Customer()
            {
                IsActive = true,
                DateCreated = DateTime.Now,
                Address = new()
                {
                    IsActive = true,
                    DateCreated = DateTime.Now,
                },
            };
        }
        public override void UpdateModel(Customer model)
        {
            model.DateEdited = DateTime.Now;
            Repository<Customer>().Update(model);
            UnitOfWork.SaveChanges();
        }
        public int InitializeNumberOfActiveCustomers()
        {
            return Set<Customer>().Where(item => item.IsActive).Count();
        }
        public ObservableCollection<string> InitializeCountriesCollection()
        {
            return new ObservableCollection<string>()
            {
                "Poland",
                "Germany",
                "Slovakia",
                "Latvia",
                "Russia",
                "United Kingdom",
                "USA",
            };
        }

        public override List<SearchComboBoxDto> GetSearchComboBoxDtos()
        {
            return new List<SearchComboBoxDto>()
            {
                new SearchComboBoxDto()
                {
                    PropertyTitle = nameof(Customer.FirstName),
                    DisplayName = "First Name",
                },
                new SearchComboBoxDto()
                {
                    PropertyTitle = nameof(Customer.Nip),
                    DisplayName = "Nip"
                },
                new SearchComboBoxDto()
                {
                    PropertyTitle = nameof(Customer.Address.Place),
                    DisplayName = "Place"
                }
            };

        }

        public override List<SearchComboBoxDto> GetOrderByComboBoxDtos()
        {
            return new List<SearchComboBoxDto>()
            {
                new SearchComboBoxDto()
                {
                    PropertyTitle = nameof(Customer.FirstName),
                    DisplayName = "Name",
                },
                new SearchComboBoxDto()
                {
                    PropertyTitle = nameof(Customer.Surname),
                    DisplayName = "Surname"
                },
                new SearchComboBoxDto()
                {
                    PropertyTitle = nameof(Customer.Address.Place),
                    DisplayName = "Place"
                }
            };
        }
        public override IEnumerable<string> GetValidatedProperties() =>
            base.GetValidatedProperties().Concat(ValidationHelpers.AddressPropertyNames);

        public override string ValidateProperty(string columnName, Customer model)
        {
            if (columnName == nameof(Customer.FirstName))
            {
                if (string.IsNullOrWhiteSpace(model.FirstName))
                {
                    return "First Name is required";
                }
            }
            else if (columnName == nameof(Customer.Surname))
            {
                if (string.IsNullOrWhiteSpace(model.Surname))
                {
                    return "Surname is required";
                }
            }
            else if (columnName == nameof(Customer.Email))
            {
                return ValidationHelpers.ValidateEmail(model.Email) ?? string.Empty;
            }
            else if (columnName == nameof(Customer.PhoneNumber))
            {
                return ValidationHelpers.ValidatePhoneNumber(model.PhoneNumber) ?? string.Empty;
            }
            else if (ValidationHelpers.AddressPropertyNames.Contains(columnName))
            {
                return ValidationHelpers.ValidateAddressField(model.Address, columnName) ?? string.Empty;
            }

            return string.Empty;
        }
    }
}
