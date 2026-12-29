using ComputerRepairService.Domain.Entities;
using ComputerRepairService.Application.Common.Interfaces;
using ComputerRepairService.Application.Dtos;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
namespace ComputerRepairService.Application.Services
{
    public class ScheduleService : BaseService<ScheduleDto, Schedule>
    {
        public ScheduleService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
        public bool HasEndDate { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? DateDue { get; set; }
        public override void AddOrUpdateModel(Schedule model)
        {
            if (model.Id == default)
            {
                Repository<Schedule>().Add(model);
                UnitOfWork.SaveChanges();
            }
            else
            {
                UpdateModel(model);
            }
        }

        public override void DeleteModel(ScheduleDto model)
        {
            Schedule schedule = Set<Schedule>().First(item => item.Id == model.Id);
            schedule.IsActive = false;
            schedule.DateEdited = DateTime.Now;
            schedule.DateDeleted = DateTime.Now;
            UnitOfWork.SaveChanges();
        }

        public override Schedule GetModel(int id)
        {
            return Set<Schedule>().First(item => item.Id == id);
        }

        public override List<ScheduleDto> GetModels()
        {
            IQueryable<Schedule> schedules = Set<Schedule>().Include(item => item.Employee).Include(item => item.Job).ThenInclude(item => item.Customer).Where(item => item.IsActive);
            if (!string.IsNullOrEmpty(SearchInput))
            {
                var search = SearchInput;
                var jobId = int.TryParse(search, out var parsedJobId) ? parsedJobId : (int?)null;
                switch (SearchProperty)
                {
                    case nameof(Schedule.Employee.Surname):
                        schedules = schedules.Where(item => item.Employee.Surname != null && item.Employee.Surname.Contains(search));
                        break;
                    case nameof(Schedule.Job.Id):
                        schedules = schedules.Where(item => jobId.HasValue && item.Job.Id == jobId.Value);
                        break;
                    case nameof(Schedule.Job.IssueDescription):
                        schedules = schedules.Where(item => item.Job.IssueDescription != null && item.Job.IssueDescription.Contains(search));
                        break;
                }
            }
            if (HasEndDate)
            {
                schedules = schedules.Where(item => item.EndDate != null);
            }
            if (DateDue != null)
            {
                var dueEndOfDay = DateDue.Value.Date.AddDays(1).AddTicks(-1);
                schedules = schedules.Where(item => item.EndDate <= dueEndOfDay);
            }
            if (StartDate != null)
            {
                schedules = schedules.Where(item => item.StartDate >= StartDate);
            }
            if (EndDate != null)
            {
                var endOfDay = EndDate.Value.Date.AddDays(1).AddTicks(-1);
                schedules = schedules.Where(item => item.EndDate <= endOfDay);
            }
            IQueryable<ScheduleDto> scheduleDtos = schedules.Select(item => new ScheduleDto()
            {
                Id = item.Id,
                DateCreated = item.DateCreated,
                DateEdited = item.DateEdited,
                DateAssigned = item.DateAssigned,
                DateDeleted = item.DateDeleted,
                IssueDescription = item.Job.IssueDescription,
                EmployeeId = item.EmployeeId,
                CustomerName = item.Job.Customer.FirstName + " " + item.Job.Customer.Surname,
                EmployeeName = item.Employee.FirstName + " " + item.Employee.Surname,
                EndDate = item.EndDate,
                StartDate = item.StartDate,
                JobId = item.JobId,

            });
            switch (OrderProperty)
            {
                case nameof(Schedule.DateAssigned):
                    scheduleDtos = OrderAscending ? scheduleDtos.OrderBy(item => item.DateAssigned) : scheduleDtos.OrderByDescending(item => item.DateAssigned);
                    break;
                case nameof(ScheduleDto.EmployeeName):
                    scheduleDtos = OrderAscending ? scheduleDtos.OrderBy(item => item.EmployeeName) : scheduleDtos.OrderByDescending(item => item.EmployeeName);
                    break;
                case nameof(ScheduleDto.CustomerName):
                    scheduleDtos = OrderAscending ? scheduleDtos.OrderBy(item => item.CustomerName) : scheduleDtos.OrderByDescending(item => item.CustomerName);
                    break;
                case nameof(Schedule.Job.Id):
                    scheduleDtos = OrderAscending ? scheduleDtos.OrderBy(item => item.JobId) : scheduleDtos.OrderByDescending(item => item.JobId);
                    break;
            }
            return scheduleDtos.ToList();
        }
        public override Schedule CreateModel()
        {
            return new Schedule()
            {
                IsActive = true,
                DateCreated = DateTime.Now,
            };
        }
        public override void UpdateModel(Schedule model)
        {
            model.DateEdited = DateTime.Now;
            Repository<Schedule>().Update(model);
            UnitOfWork.SaveChanges();
        }
        public ObservableCollection<ComboBoxDto> InitializeEmployeesComboBox()
        {
            IQueryable<ComboBoxDto> comboBoxDto = Set<Employee>().Where(item => item.IsActive).Select(item => new ComboBoxDto()
            {
                Id = item.Id,
                Title = item.FirstName + " " + item.Surname
            });
            return new ObservableCollection<ComboBoxDto>(comboBoxDto.ToList());
        }
        public int InitializeNumberOfActiveSchedules()
        {
            return Set<Schedule>().Where(item => item.IsActive).Count();
        }

        public override List<SearchComboBoxDto> GetSearchComboBoxDtos()
        {
            return new List<SearchComboBoxDto>()
            {
                new SearchComboBoxDto()
                {
                    PropertyTitle = nameof(Schedule.Employee.Surname),
                    DisplayName = "Employee Surname"
                },
                new SearchComboBoxDto()
                {
                    PropertyTitle = nameof(Schedule.Job.Id),
                    DisplayName = "Job ID"
                },
                new SearchComboBoxDto()
                {
                    DisplayName = "Issue Description",
                    PropertyTitle = nameof(Schedule.Job.IssueDescription)
                }
            };
        }

        public override List<SearchComboBoxDto> GetOrderByComboBoxDtos()
        {
            return new List<SearchComboBoxDto>
            {
                new SearchComboBoxDto()
                {
                    PropertyTitle = nameof(Schedule.DateAssigned),
                    DisplayName = "Date Assigned",
                },
                new SearchComboBoxDto()
                {
                    PropertyTitle = nameof(ScheduleDto.EmployeeName),
                    DisplayName = "Employee",
                },
                new SearchComboBoxDto()
                {
                    PropertyTitle = nameof(ScheduleDto.CustomerName),
                    DisplayName = "Customer",
                },
                new SearchComboBoxDto()
                {
                    PropertyTitle = nameof(Schedule.Job.Id),
                    DisplayName = "Job ID",
                },

            };
        }
    }
}
