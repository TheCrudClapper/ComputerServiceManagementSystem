using ComputerRepairService.Application.Common;
using ComputerRepairService.Domain.Entities;
using ComputerRepairService.Application.Common.Interfaces;
using ComputerRepairService.Domain.Enums;
using ComputerRepairService.Application.Dtos;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
namespace ComputerRepairService.Application.Services
{
    public class EmployeeService : BaseService<EmployeeDto, Employee>
    {
        public EmployeeService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
        public DateTime? DateCreatedFrom { get; set; }
        public DateTime? DateCreatedTo { get; set; }
        public bool HasRole { get; set; }
        public override void AddOrUpdateModel(Employee model)
        {
            if (model.Id == default)
            {
                Repository<Employee>().Add(model);
                UnitOfWork.SaveChanges();
            }
            else
            {
                UpdateModel(model);
            }

        }

        public override void DeleteModel(EmployeeDto model)
        {
            Employee employee = Set<Employee>().First(item => item.Id == model.Id);
            employee.IsActive = false;
            employee.DateEdited = DateTime.Now;
            employee.DateDeleted = DateTime.Now;
            UnitOfWork.SaveChanges();
        }

        public override Employee GetModel(int id)
        {
            return Set<Employee>().Include(item => item.Role).First(item => item.Id == id);
        }

        public override List<EmployeeDto> GetModels()
        {
            IQueryable<Employee> employees = Set<Employee>().Include(item => item.Role).Where(item => item.IsActive);
            if (!string.IsNullOrEmpty(SearchInput))
            {
                switch (SearchProperty)
                {
                    case nameof(Employee.FirstName):
                        employees = employees.Where(item => item.FirstName.Contains(SearchInput));
                        break;
                    case nameof(Employee.Role.RoleName):
                        employees = employees.Where(item => item.Role != null && item.Role.RoleName != null && item.Role.RoleName.Contains(SearchInput));
                        break;
                    case nameof(Employee.PhoneNumber):
                        employees = employees.Where(item => item.PhoneNumber != null && item.PhoneNumber.Contains(SearchInput));
                        break;
                    case nameof(Employee.Email):
                        employees = employees.Where(item => item.Email != null && item.Email.Contains(SearchInput));
                        break;
                }

            }
            if (HasRole)
            {
                employees = employees.Where(item => item.Role != null);
            }
            if (DateCreatedFrom != null)
            {
                employees = employees.Where(item => item.DateCreated >= DateCreatedFrom);
            }
            if (DateCreatedTo != null)
            {
                var endOfDay = DateCreatedTo.Value.Date.AddDays(1).AddTicks(-1);
                employees = employees.Where(item => item.DateCreated <= endOfDay);
            }
            IQueryable<EmployeeDto> employeDto = employees.Select(item => new EmployeeDto()
            {
                Id = item.Id,
                Surname = item.Surname,
                FirstName = item.FirstName,
                DateCreated = item.DateCreated,
                DateEdited = item.DateEdited,
                Email = item.Email,
                HireDate = item.HireDate,
                Position = item.Role != null ? item.Role.RoleName : null,
                PhoneNumber = item.PhoneNumber,
                Salary = item.Salary
            });
            switch (OrderProperty)
            {
                case nameof(Employee.FirstName):
                    employeDto = OrderAscending ? employeDto.OrderBy(item => item.FirstName) : employeDto.OrderByDescending(item => item.FirstName);
                    break;
                case nameof(Employee.Surname):
                    employeDto = OrderAscending ? employeDto.OrderBy(item => item.Surname) : employeDto.OrderByDescending(item => item.Surname);
                    break;
                case nameof(Employee.Role):
                    employeDto = OrderAscending ? employeDto.OrderBy(item => item.Position) : employeDto.OrderByDescending(item => item.Position);
                    break;
                case nameof(Employee.HireDate):
                    employeDto = OrderAscending ? employeDto.OrderBy(item => item.HireDate) : employeDto.OrderByDescending(item => item.HireDate);
                    break;
            }
            return employeDto.ToList();
        }
        public override Employee CreateModel()
        {
            return new Employee()
            {
                IsActive = true,
                DateCreated = DateTime.Now,
            };
        }
        public override void UpdateModel(Employee model)
        {
            model.DateEdited = DateTime.Now;
            Repository<Employee>().Update(model);
            UnitOfWork.SaveChanges();
        }

        public ObservableCollection<ComboBoxDto> InitializeRolesComboBox()
        {
            IQueryable<ComboBoxDto> comboBoxDto = Set<Role>().Where(item => item.IsActive).Select(item => new ComboBoxDto()
            {
                Id = item.Id,
                Title = item.RoleName,
            });
            return new ObservableCollection<ComboBoxDto>(comboBoxDto.ToList());
        }
        public int InitializeNumberOfActiveEmployees()
        {
            return Set<Employee>().Where(item => item.IsActive).Count();
        }

        public override List<SearchComboBoxDto> GetSearchComboBoxDtos()
        {
            return new List<SearchComboBoxDto>()
            {
                new SearchComboBoxDto()
                {
                    PropertyTitle = nameof(Employee.FirstName),
                    DisplayName = "First Name"
                },
                new SearchComboBoxDto()
                {
                    PropertyTitle = nameof(Employee.Role.RoleName),
                    DisplayName = "Role Name"
                },
                new SearchComboBoxDto()
                {
                    PropertyTitle = nameof(Employee.PhoneNumber),
                    DisplayName = "Phone Number"
                },
                new SearchComboBoxDto()
                {
                    PropertyTitle = nameof(Employee.Email),
                    DisplayName = "Email"
                }
            };

        }

        public override List<SearchComboBoxDto> GetOrderByComboBoxDtos()
        {
            return new List<SearchComboBoxDto>
            {
                new SearchComboBoxDto()
                {
                    DisplayName = "Name",
                    PropertyTitle = nameof(Employee.FirstName),
                },
                new SearchComboBoxDto()
                {
                    DisplayName = "Surname",
                    PropertyTitle = nameof(Employee.Surname),
                },
                new SearchComboBoxDto()
                {
                    DisplayName = "Hire Date",
                    PropertyTitle = nameof(Employee.HireDate),
                },
                new SearchComboBoxDto()
                {
                    DisplayName = "Position",
                    PropertyTitle = nameof(Employee.Role),
                },

            };
        }
        public override string ValidateProperty(string columnName, Employee model)
        {
            if (columnName == nameof(Employee.FirstName))
            {
                if (string.IsNullOrWhiteSpace(model.FirstName))
                {
                    return "First Name is required !";
                }
            }
            else if (columnName == nameof(Employee.Surname))
            {
                if (string.IsNullOrWhiteSpace(model.Surname))
                {
                    return "Surname is required !";
                }
            }
            else if (columnName == nameof(Employee.RoleId))
            {
                if (model.RoleId == null)
                {
                    return "Role is required";
                }
            }
            else if (columnName == nameof(Employee.HireDate))
            {
                if (model.HireDate == default(DateOnly))
                {
                    return "Hire Date is required";
                }
                //can't put date in past for new employees
                if (model.Id == default && model.HireDate < DateOnly.FromDateTime(DateTime.Now))
                {
                    return "Date can't be in past";
                }
            }
            else if (columnName == nameof(Employee.Salary))
            {
                if (model.Salary == default)
                {
                    return "Salary can't be 0";
                }
                if (model.Salary < 4000)
                {
                    return "Salary can't be lower than 4000";
                }
            }
            else if (columnName == nameof(Employee.Email))
            {
                return ValidationHelpers.ValidateEmail(model.Email) ?? string.Empty;
            }
            else if (columnName == nameof(Employee.PhoneNumber))
            {
                return ValidationHelpers.ValidatePhoneNumber(model.PhoneNumber) ?? string.Empty;
            }
            return string.Empty;
        }

    }
}

