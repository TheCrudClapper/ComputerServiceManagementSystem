using ComputerRepairService.Domain.Entities;
using ComputerRepairService.Application.Common.Interfaces;
using ComputerRepairService.Application.Dtos;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
namespace ComputerRepairService.Application.Services
{
    public class InvoiceService : BaseService<InvoiceDto, Invoice>
    {
        public readonly JobServiceService JobServiceService;
        public readonly JobPartService JobPartService;
        public DateTime? DateCreatedFrom { get; set; }
        public DateTime? DateCreatedTo { get; set; }
        public decimal? TotalCostFrom { get; set; }
        public decimal? TotalCostTo { get; set; }

        public InvoiceService(
            IUnitOfWork unitOfWork,
            JobServiceService jobServiceService,
            JobPartService jobPartService) : base(unitOfWork)
        {
            JobServiceService = jobServiceService;
            JobPartService = jobPartService;
        }
        public override void AddOrUpdateModel(Invoice model)
        {
            if (model.Id == default)
            {
                Repository<Invoice>().Add(model);
                UnitOfWork.SaveChanges();
            }
            else
            {
                UpdateModel(model);
            }
        }

        public override void DeleteModel(InvoiceDto model)
        {
            var invoice = Set<Invoice>().FirstOrDefault(item => item.Id == model.Id);
            if (invoice is null)
            {
                return;
            }

            invoice.IsActive = false;
            invoice.DateEdited = DateTime.Now;
            invoice.DateDeleted = DateTime.Now;
            UnitOfWork.SaveChanges();
        }

        public override Invoice GetModel(int id)
        {
            return Set<Invoice>().First(item => item.Id == id);
        }

        public override List<InvoiceDto> GetModels()
        {
            IQueryable<Invoice> invoices = Set<Invoice>().Include(item => item.Job).Where(item => item.IsActive);
            if (!string.IsNullOrEmpty(SearchInput))
            {
                var search = SearchInput;
                var jobId = int.TryParse(search, out var parsedJobId) ? parsedJobId : (int?)null;
                switch (SearchProperty)
                {
                    case nameof(Invoice.JobId):
                        invoices = invoices.Where(item => jobId.HasValue && item.JobId == jobId.Value);
                        break;
                    case nameof(Invoice.Job.Customer.Surname):
                        invoices = invoices.Where(item => item.Job.Customer.Surname != null && item.Job.Customer.Surname.Contains(search));
                        break;
                    case nameof(Invoice.PaymentStatus):
                        invoices = invoices.Where(item => item.PaymentStatus != null && item.PaymentStatus != null && item.PaymentStatus.Contains(search));
                        break;
                    case nameof(Invoice.Job.IssueDescription):
                        invoices = invoices.Where(item => item.Job.IssueDescription != null && item.Job.IssueDescription != null && item.Job.IssueDescription.Contains(search));
                        break;
                }
            }
            if (DateCreatedFrom != null)
            {
                invoices = invoices.Where(item => item.DateCreated >= DateCreatedFrom);
            }
            if (DateCreatedTo != null)
            {
                var endOfDay = DateCreatedTo.Value.Date.AddDays(1).AddTicks(-1);
                invoices = invoices.Where(item => item.DateCreated <= endOfDay);
            }
            if (TotalCostFrom != null)
            {
                invoices = invoices.Where(item => item.TotalCost >= TotalCostFrom);
            }
            if (TotalCostTo != null)
            {
                invoices = invoices.Where(item => item.TotalCost <= TotalCostTo);
            }
            IQueryable<InvoiceDto> invoicesDto = invoices.Select(item => new InvoiceDto()
            {
                Id = item.Id,
                JobId = item.JobId,
                Customer = item.Job.Customer.FirstName + " " + item.Job.Customer.Surname,
                IssueDate = item.DateOfIssue,
                IssueDescription = item.Job.IssueDescription,
                DateCreated = item.DateCreated,
                DateEdited = item.DateEdited,
                PaymentStatus = item.PaymentStatus,
                TotalCost = item.TotalCost
            });
            switch (OrderProperty)
            {
                case nameof(InvoiceDto.Customer):
                    invoicesDto = OrderAscending ? invoicesDto.OrderBy(item => item.Customer) : invoicesDto.OrderByDescending(item => item.Customer);
                    break;
                case nameof(InvoiceDto.PaymentStatus):
                    invoicesDto = OrderAscending ? invoicesDto.OrderBy(item => item.PaymentStatus) : invoicesDto.OrderByDescending(item => item.PaymentStatus);
                    break;
                case nameof(InvoiceDto.IssueDate):
                    invoicesDto = OrderAscending ? invoicesDto.OrderBy(item => item.IssueDate) : invoicesDto.OrderByDescending(item => item.IssueDate);
                    break;

            }
            return invoicesDto.ToList();
        }

        public override Invoice CreateModel()
        {
            return new Invoice()
            {
                IsActive = true,
                DateCreated = DateTime.Now,
            };
        }

        public override void UpdateModel(Invoice model)
        {
            model.DateEdited = DateTime.Now;
            Repository<Invoice>().Update(model);
            UnitOfWork.SaveChanges();
        }

        public (decimal TotalCost, decimal? TotalPartsCost, decimal TotalServicesCost) CalculateTotalCosts(int RepairJobId)
        {
            decimal totalServicesCost = Read<JobService>()
                .Where(item => item.IsActive && item.JobId == RepairJobId)
                .Sum(item => item.Cost);

            decimal? totalPartsCost = Read<JobPart>()
                .Where(item => item.IsActive && item.JobId == RepairJobId)
                .Sum(item => (item.Cost ?? 0) * item.QuantityUsed);

            decimal? totalCost = totalServicesCost + totalPartsCost;
            return (totalCost.GetValueOrDefault(), totalPartsCost, totalServicesCost);
        }
        public ObservableCollection<string> InitializePaymentStatuses()
        {
            return new ObservableCollection<string>()
            {
                "Pending",
                "Completed",
                "Failed",
                "Declined",
                "Refunded",
            };
        }
        public CustomerInvoiceDto GetCustomerDetailsById(int RepairJobId)
        {
            return Read<RepairJob>()
                .Where(item => item.Id == RepairJobId)
                .Select(item => new CustomerInvoiceDto
                {
                    Id = item.Customer.Id,
                    FirstName = item.Customer.FirstName,
                    Surname = item.Customer.Surname,
                    PhoneNumber = item.Customer.PhoneNumber,
                    Email = item.Customer.Email,
                    Nip = item.Customer.Nip,
                    Place = item.Customer.Address != null ? item.Customer.Address.Place : null,
                    Street = item.Customer.Address != null ? item.Customer.Address.Street : null,
                }).FirstOrDefault() ?? new CustomerInvoiceDto();
        }

        public override List<SearchComboBoxDto> GetSearchComboBoxDtos()
        {
            return new List<SearchComboBoxDto>()
            {
                new SearchComboBoxDto()
                {
                    PropertyTitle = nameof(Invoice.JobId),
                    DisplayName = "Job Id"
                },
                new SearchComboBoxDto()
                {
                    PropertyTitle = nameof(Invoice.Job.Customer.Surname),
                    DisplayName = "Customer Surname"
                },
                new SearchComboBoxDto()
                {
                    DisplayName = "Payment Status",
                    PropertyTitle = nameof(Invoice.PaymentStatus)
                },
                new SearchComboBoxDto()
                {
                    PropertyTitle = nameof(Invoice.Job.IssueDescription),
                    DisplayName = "Issue",
                },
            };
        }

        public override List<SearchComboBoxDto> GetOrderByComboBoxDtos()
        {
            return new List<SearchComboBoxDto>
            {
                new SearchComboBoxDto()
                {
                    DisplayName = "Customer",
                    PropertyTitle = nameof(InvoiceDto.Customer),
                },
                new SearchComboBoxDto()
                {
                    DisplayName = "Payment Status",
                    PropertyTitle = nameof(InvoiceDto.PaymentStatus),
                },
                new SearchComboBoxDto()
                {
                    DisplayName = "Issue Date",
                    PropertyTitle = nameof(InvoiceDto.IssueDate),
                },

            };
        }
        public override string ValidateProperty(string columnName, Invoice model)
        {
            if (columnName == nameof(Invoice.DateOfIssue))
            {
                if (model.DateOfIssue == default(DateTime))
                {
                    return "DateOfIssue is required";
                }
                if (model.Id == default && model.DateOfIssue < DateTime.Today)
                {
                    return "Can't set date in past";
                }
            }
            if (columnName == nameof(Invoice.PaymentStatus))
            {
                if (string.IsNullOrWhiteSpace(model.PaymentStatus))
                {
                    return "Payment Status is required";
                }
            }
            if (columnName == nameof(Invoice.TotalCost))
            {
                if (model.TotalCost == default)
                {
                    return "Total cost is required";
                }
                if (model.TotalCost < 0)
                {
                    return "Total can't be negative";
                }
            }
            return string.Empty;
        }
    }
}
