using ComputerRepairService.Domain.Entities;
using ComputerRepairService.Application.Common.Interfaces;
using ComputerRepairService.Application.Dtos;
using Microsoft.EntityFrameworkCore;

namespace ComputerRepairService.Application.Services
{
    //this class implementation need to be ended
    public class JobServiceService : BaseService<JobServiceDto, JobService>
    {
        public JobServiceService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public override void AddOrUpdateModel(JobService model)
        {
            if (model.Id == default)
            {
                Repository<JobService>().Add(model);
                UnitOfWork.SaveChanges();
            }
            else
            {
                UpdateModel(model);
            }
        }

        public override void DeleteModel(JobServiceDto model)
        {
            JobService jobService = Set<JobService>().First(item => item.Id == model.Id);
            jobService.IsActive = false;
            jobService.DateEdited = DateTime.Now;
            jobService.DateDeleted = DateTime.Now;
            UnitOfWork.SaveChanges();
        }

        public override JobService GetModel(int id)
        {
            return Set<JobService>().First(item => item.Id == id);
        }

        public override List<JobServiceDto> GetModels()
        {
            IQueryable<JobServiceDto> JobServiceDto = Set<JobService>().Where(item => item.IsActive) //Where(item => item.JobId == SelectedJobId)
            .Include(item => item.Service)
            .Select(item => new JobServiceDto()
            {
                Id = item.Id,
                DateCreated = item.DateCreated,
                DateEdited = item.DateEdited,
                RepairJobId = item.JobId,
                ServiceName = item.Service.ServiceName,
                Cost = item.Cost,
            });
            return JobServiceDto.ToList();
        }

        public override JobService CreateModel()
        {
            return new JobService()
            {
                IsActive = true,
                DateCreated = DateTime.Now,
            };
        }
        public override void UpdateModel(JobService model)
        {
            model.DateEdited = DateTime.Now;
            Repository<JobService>().Update(model);
            UnitOfWork.SaveChanges();
        }
        public List<JobServiceDto> GetModelsBySelectedRepairID(int RepairJobId)
        {
            return Set<JobService>()
            .Where(item => item.IsActive)
            .Where(item => item.JobId == RepairJobId)
            .Select(item => new JobServiceDto()
            {
                Id = item.Id,
                DateCreated = item.DateCreated,
                DateEdited = item.DateEdited,
                RepairJobId = item.JobId,
                ServiceName = item.Service.ServiceName,
                Cost = item.Cost,
            })
            .ToList();
        }
        public int InitializeNumberOfActiveServices()
        {
            return Set<Service>().Where(item => item.IsActive).Count();
        }
        //method that returns service cost based on service id
        public decimal GetServiceCostByServiceId(int serviceId)
        {
            return Set<Service>().Where(item => item.Id == serviceId).Select(item => item.BasePrice).FirstOrDefault();
        }

        public string GetServiceNameById(int serviceId)
        {
            return Set<Service>().Where(item => item.Id == serviceId).Select(item => item.ServiceName).FirstOrDefault() ?? string.Empty;
        }

        public override List<SearchComboBoxDto> GetSearchComboBoxDtos() => new()
        {
            new SearchComboBoxDto { DisplayName = "Service", PropertyTitle = nameof(JobServiceDto.ServiceName) },
            new SearchComboBoxDto { DisplayName = "Repair Job", PropertyTitle = nameof(JobServiceDto.RepairJobId) },
        };

        public override List<SearchComboBoxDto> GetOrderByComboBoxDtos() => new()
        {
            new SearchComboBoxDto { DisplayName = "Service", PropertyTitle = nameof(JobServiceDto.ServiceName) },
            new SearchComboBoxDto { DisplayName = "Cost", PropertyTitle = nameof(JobServiceDto.Cost) },
            new SearchComboBoxDto { DisplayName = "Date Created", PropertyTitle = nameof(JobServiceDto.DateCreated) },
        };
    }
}
