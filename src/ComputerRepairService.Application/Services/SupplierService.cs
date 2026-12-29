using ComputerRepairService.Application.Common;
using ComputerRepairService.Domain.Entities;
using ComputerRepairService.Application.Common.Interfaces;
using ComputerRepairService.Application.Dtos;
using Microsoft.EntityFrameworkCore;
namespace ComputerRepairService.Application.Services
{
    public class SupplierService : BaseService<SupplierDto, Supplier>
    {
        public SupplierService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
        public DateTime? DateCreatedFrom { get; set; }
        public DateTime? DateCreatedTo { get; set; }
        public override void AddOrUpdateModel(Supplier model)
        {
            if (model.Id == default)
            {
                Repository<Supplier>().Add(model);
                UnitOfWork.SaveChanges();
            }
            else
            {
                UpdateModel(model);
            }
        }
        public override void DeleteModel(SupplierDto model)
        {
            Supplier supplier = Set<Supplier>().First(item => item.Id == model.Id);
            supplier.IsActive = false;
            supplier.DateEdited = DateTime.Now;
            supplier.DateDeleted = DateTime.Now;
            UnitOfWork.SaveChanges();
        }

        public override Supplier GetModel(int id)
        {
            return Set<Supplier>().Include(item => item.Address).First(item => item.Id == id);
        }

        public override List<SupplierDto> GetModels()
        {
            IQueryable<Supplier> suppliers = Set<Supplier>().Include(item => item.Address).Where(item => item.IsActive);
            if (!string.IsNullOrEmpty(SearchInput))
            {
                switch (SearchProperty)
                {
                    case nameof(Supplier.Title):
                        suppliers = suppliers.Where(item => item.Title != null && item.Title.Contains(SearchInput));
                        break;
                    case nameof(Supplier.PhoneNumber):
                        suppliers = suppliers.Where(item => item.PhoneNumber != null && item.PhoneNumber.Contains(SearchInput));
                        break;
                    case nameof(Supplier.Address.Place):
                        suppliers = suppliers.Where(item => item.Address.Place != null && item.Address.Place.Contains(SearchInput));
                        break;
                }
            }
            if (DateCreatedFrom != null)
            {
                suppliers = suppliers.Where(item => item.DateCreated >= DateCreatedFrom);
            }
            if (DateCreatedTo != null)
            {
                var endOfDay = DateCreatedTo.Value.Date.AddDays(1).AddTicks(-1);
                suppliers = suppliers.Where(item => item.DateCreated <= endOfDay);
            }
            IQueryable<SupplierDto> suppliersDto = suppliers.Select(item => new SupplierDto()
            {
                Id = item.Id,
                Nip = item.Nip,
                Title = item.Title,
                Street = item.Address.Street,
                Place = item.Address.Place,
                Email = item.Email,
                PhoneNumber = item.PhoneNumber,
                HouseNumber = item.Address.HouseNumber,
                DateCreated = item.DateCreated,
                DateEdited = item.DateEdited,
            });
            switch (OrderProperty)
            {
                case nameof(SupplierDto.Title):
                    suppliersDto = OrderAscending ? suppliersDto.OrderBy(item => item.Title) : suppliersDto.OrderByDescending(item => item.Title);
                    break;
                case nameof(SupplierDto.Place):
                    suppliersDto = OrderAscending ? suppliersDto.OrderBy(item => item.Place) : suppliersDto.OrderByDescending(item => item.Place);
                    break;
                case nameof(SupplierDto.Email):
                    suppliersDto = OrderAscending ? suppliersDto.OrderBy(item => item.Email) : suppliersDto.OrderByDescending(item => item.Email);
                    break;
                case nameof(SupplierDto.Nip):
                    suppliersDto = OrderAscending ? suppliersDto.OrderBy(item => item.Nip) : suppliersDto.OrderByDescending(item => item.Nip);
                    break;
            }
            return suppliersDto.ToList();
        }

        public override Supplier CreateModel()
        {
            return new Supplier()
            {
                IsActive = true,
                DateCreated = DateTime.Now,
                Address = new()
                {
                    IsActive = true,
                    DateCreated = DateTime.Now,
                }
            };
        }

        public override void UpdateModel(Supplier model)
        {
            model.DateEdited = DateTime.Now;
            Repository<Supplier>().Update(model);
            UnitOfWork.SaveChanges();
        }
        public int InitializeNumberOfActiveSuppliers()
        {
            return Set<Supplier>().Where(item => item.IsActive).Count();
        }

        public override List<SearchComboBoxDto> GetSearchComboBoxDtos()
        {
            return new List<SearchComboBoxDto>()
            {
                new SearchComboBoxDto()
                {
                    DisplayName = "Title",
                    PropertyTitle = nameof(Supplier.Title),
                },
                new SearchComboBoxDto()
                {
                    DisplayName = "Phone Number",
                    PropertyTitle = nameof(Supplier.PhoneNumber),
                },
                new SearchComboBoxDto()
                {
                    DisplayName = "Place",
                    PropertyTitle = nameof(Supplier.Address.Place),
                }

            };
        }

        public override List<SearchComboBoxDto> GetOrderByComboBoxDtos()
        {
            return new List<SearchComboBoxDto>()
            {

                new SearchComboBoxDto()
                {
                    PropertyTitle = nameof(SupplierDto.Title),
                    DisplayName = "Title"
                },
                new SearchComboBoxDto()
                {
                    PropertyTitle = nameof(SupplierDto.Place),
                    DisplayName = "Place"
                },
                new SearchComboBoxDto()
                {
                    PropertyTitle = nameof(SupplierDto.Email),
                    DisplayName = "Email"
                },
                new SearchComboBoxDto()
                {
                    PropertyTitle = nameof(SupplierDto.Nip),
                    DisplayName = "Nip"
                },

            };
        }
        public override IEnumerable<string> GetValidatedProperties() =>
            base.GetValidatedProperties().Concat(ValidationHelpers.AddressPropertyNames);

        public override string ValidateProperty(string columnName, Supplier model)
        {
            if (columnName == nameof(Supplier.Title))
            {
                if (string.IsNullOrWhiteSpace(model.Title))
                {
                    return "Title is required";
                }
            }
            else if (columnName == nameof(Supplier.PhoneNumber))
            {
                return ValidationHelpers.ValidatePhoneNumber(model.PhoneNumber) ?? string.Empty;
            }
            else if (columnName == nameof(Supplier.Email))
            {
                return ValidationHelpers.ValidateEmail(model.Email) ?? string.Empty;
            }
            else if (ValidationHelpers.AddressPropertyNames.Contains(columnName))
            {
                return ValidationHelpers.ValidateAddressField(model.Address, columnName) ?? string.Empty;
            }

            return string.Empty;
        }
    }
}

