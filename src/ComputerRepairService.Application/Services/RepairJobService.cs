using ComputerRepairService.Domain.Entities;
using ComputerRepairService.Application.Common.Interfaces;
using ComputerRepairService.Application.Dtos;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
namespace ComputerRepairService.Application.Services
{
    public class RepairJobService : BaseService<RepairJobDto, RepairJob>
    {
        public readonly JobServiceService _JobServiceService;

        public readonly JobPartService _JobPartService;
        public decimal? TotalCostFrom { get; set; }
        public decimal? TotalCostTo { get; set; }
        public DateTime? DateCreatedFrom { get; set; }
        public DateTime? DateCreatedTo { get; set; }

        public RepairJobService(
            IUnitOfWork unitOfWork,
            JobServiceService jobServiceService,
            JobPartService jobPartService) : base(unitOfWork)
        {
            // Shared unit of work for many-to-many repair detail views.
            _JobServiceService = jobServiceService;
            _JobPartService = jobPartService;
        }
        public override void AddOrUpdateModel(RepairJob model)
        {
            if (model.Id == default)
            {
                Repository<RepairJob>().Add(model);
                UnitOfWork.SaveChanges();
            }
            else
            {
                UpdateModel(model);
            }
        }

        public override void DeleteModel(RepairJobDto model)
        {
            var repairJob = Set<RepairJob>().FirstOrDefault(item => item.Id == model.Id);
            if (repairJob is null)
            {
                return;
            }

            repairJob.IsActive = false;
            repairJob.DateEdited = DateTime.Now;
            repairJob.DateDeleted = DateTime.Now;
            UnitOfWork.SaveChanges();
        }

        public override RepairJob GetModel(int id)
        {
            return Set<RepairJob>().First(item => item.Id == id);
        }

        public override List<RepairJobDto> GetModels()
        {

            IQueryable<RepairJob> repairJob = Set<RepairJob>().Include(item => item.Customer).Include(item => item.JobStatusNavigation).Where(item => item.IsActive);
            if (!string.IsNullOrEmpty(SearchInput))
            {
                var search = SearchInput;
                switch (SearchProperty)
                {
                    case nameof(RepairJobDto.CustomerName):
                        repairJob = repairJob.Where(item =>
                            (item.Customer.Surname != null && item.Customer.Surname.Contains(search)) ||
                            item.Customer.FirstName.Contains(search));
                        break;
                    case nameof(RepairJob.JobStatusNavigation.StatusName):
                        repairJob = repairJob.Where(item => item.JobStatusNavigation.StatusName != null && item.JobStatusNavigation.StatusName.Contains(search));
                        break;
                    case nameof(RepairJob.IssueDescription):
                        repairJob = repairJob.Where(item => item.IssueDescription != null && item.IssueDescription != null && item.IssueDescription.Contains(search));
                        break;
                }
            }
            if (DateCreatedFrom != null)
            {
                repairJob = repairJob.Where(item => item.DateCreated >= DateCreatedFrom);
            }
            if (DateCreatedTo != null)
            {
                var endOfDay = DateCreatedTo.Value.Date.AddDays(1).AddTicks(-1);
                repairJob = repairJob.Where(item => item.DateCreated <= endOfDay);
            }
            if (TotalCostFrom != null)
            {
                repairJob = repairJob.Where(item => item.TotalCost >= TotalCostFrom);
            }
            if (TotalCostTo != null)
            {
                repairJob = repairJob.Where(item => item.TotalCost <= TotalCostTo);
            }
            IQueryable<RepairJobDto> repairJobDto = repairJob.Select(item => new RepairJobDto()
            {
                Id = item.Id,
                CustomerId = item.CustomerId,
                CustomerName = item.Customer.FirstName + " " + item.Customer.Surname,
                TotalCost = item.TotalCost,
                //enity veirdly mapped foreign key
                JobStatus = item.JobStatusNavigation.StatusName,
                IssueDescription = item.IssueDescription,
                DateCreated = item.DateCreated,
                DateEdited = item.DateEdited,
            });
            switch (OrderProperty)
            {
                case nameof(RepairJobDto.CustomerName):
                    repairJobDto = OrderAscending ? repairJobDto.OrderBy(item => item.CustomerName) : repairJobDto.OrderByDescending(item => item.CustomerName);
                    break;
                case nameof(RepairJob.TotalCost):
                    repairJobDto = OrderAscending ? repairJobDto.OrderBy(item => item.TotalCost) : repairJobDto.OrderByDescending(item => item.TotalCost);
                    break;
                case nameof(RepairJob.JobStatusNavigation.StatusName):
                    repairJobDto = OrderAscending ? repairJobDto.OrderBy(item => item.JobStatus) : repairJobDto.OrderByDescending(item => item.JobStatus);
                    break;
            }
            return repairJobDto.ToList();
        }
        public void UpdateTotalCost(int repairJobId, decimal cost)
        {
            var repairJob = Set<RepairJob>().FirstOrDefault(item => item.Id == repairJobId);
            if (repairJob is null)
            {
                return;
            }

            repairJob.TotalCost = cost;
            repairJob.DateEdited = DateTime.Now;
            UnitOfWork.SaveChanges();
        }

        public override void UpdateModel(RepairJob model)
        {
            model.DateEdited = DateTime.Now;
            Repository<RepairJob>().Update(model);
            UnitOfWork.SaveChanges();
        }

        public override RepairJob CreateModel() => new()
        {
            IsActive = true,
            DateCreated = DateTime.Now,
            TotalCost = 0,
        };

        /// <summary>
        /// Pure calculation of service, part and total costs (does not persist pending edits).
        /// </summary>
        public (decimal TotalServicesCost, decimal? TotalPartsCost, decimal TotalCost) CalculateTotalCosts(int? repairJobId)
        {
            if (!repairJobId.HasValue)
            {
                return (0, 0, 0);
            }

            var id = repairJobId.Value;
            decimal servicesCost = Read<JobService>()
                .Where(item => item.IsActive && item.JobId == id)
                .Sum(item => item.Cost);

            decimal? partsCost = Read<JobPart>()
                .Where(item => item.IsActive && item.JobId == id)
                .Sum(item => (item.Cost ?? 0) * item.QuantityUsed);

            return (servicesCost, partsCost, servicesCost + (partsCost ?? 0));
        }
        public ObservableCollection<ComboBoxDto> InitializeJobStatusesComboBox()
        {
            IQueryable<ComboBoxDto> JobStatuses = Set<JobStatus>().Where(item => item.IsActive).Select(item => new ComboBoxDto()
            {
                Id = item.Id,
                Title = item.StatusName
            });
            return new ObservableCollection<ComboBoxDto>(JobStatuses);
        }
        public string GetCustomerNameById(int customerId)
        {
            return Read<Customer>()
                   .Where(item => item.Id == customerId)
                   .Select(item => item.FirstName + " " + item.Surname)
                   .FirstOrDefault() ?? string.Empty;
        }
        public override List<SearchComboBoxDto> GetSearchComboBoxDtos()
        {
            return new List<SearchComboBoxDto>()
            {
                new SearchComboBoxDto()
                {
                    DisplayName = "Customer",
                    PropertyTitle =  nameof(RepairJobDto.CustomerName)
                },
                new SearchComboBoxDto()
                {
                    DisplayName = "Job Status",
                    PropertyTitle =  nameof(RepairJob.JobStatusNavigation.StatusName)
                },
                new SearchComboBoxDto()
                {
                    DisplayName = "Issue",
                    PropertyTitle =  nameof(RepairJob.IssueDescription)
                },
            };
        }

        public override List<SearchComboBoxDto> GetOrderByComboBoxDtos()
        {
            return new List<SearchComboBoxDto>
            {
                new SearchComboBoxDto()
                {
                    PropertyTitle = nameof(RepairJobDto.CustomerName),
                    DisplayName = "Customer",
                },
                 new SearchComboBoxDto()
                {
                    PropertyTitle = nameof(RepairJob.TotalCost),
                    DisplayName = "Total Cost",
                },
                  new SearchComboBoxDto()
                {
                    PropertyTitle = nameof(RepairJob.JobStatusNavigation.StatusName),
                    DisplayName = "Status",
                },
            };
        }
    }
}
