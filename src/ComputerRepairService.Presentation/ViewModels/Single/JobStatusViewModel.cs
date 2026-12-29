using ComputerRepairService.Presentation.Common;
using ComputerRepairService.Presentation.Common.Messages;
using ComputerRepairService.Domain.Entities;
using ComputerRepairService.Application.Dtos;
using ComputerRepairService.Application.Services;

namespace ComputerRepairService.Presentation.ViewModels.Single
{
    public class JobStatusViewModel : BaseCreateViewModel<JobStatusesService, JobStatusDto, JobStatus>
    {
        public string StatusName
        {
            get => Model.StatusName;
            set
            {
                if (Model.StatusName != value)
                {
                    Model.StatusName = value;
                    OnPropertyChanged(() => StatusName);
                }
            }
        }
        public string? StatusDescription
        {
            get => Model.StatusDescription;
            set
            {
                if (Model.StatusDescription != value)
                {
                    Model.StatusDescription = value;
                    OnPropertyChanged(() => StatusDescription);
                }
            }
        }
        private int _ActiveJobStatuses { get; set; }
        public int ActiveJobStatuses
        {
            get => _ActiveJobStatuses;
            set
            {
                if (_ActiveJobStatuses != value)
                {
                    _ActiveJobStatuses = value;
                    OnPropertyChanged(() => ActiveJobStatuses);
                }
            }
        }
        public JobStatusViewModel(JobStatusesService service, IViewModelFactory viewModelFactory) : base(service, "Job Status", viewModelFactory)
        {
            ActiveJobStatuses = Service.GetNumberOfActiveStatuses();
        }
        public JobStatusViewModel(JobStatusesService service, IViewModelFactory viewModelFactory, int id) : base(service, id, "Job Status", viewModelFactory)
        {
            ActiveJobStatuses = Service.GetNumberOfActiveStatuses();
        }

        public override void ClearInputFields()
        {
            StatusName = string.Empty;
            StatusDescription = null;
        }
    }
}
