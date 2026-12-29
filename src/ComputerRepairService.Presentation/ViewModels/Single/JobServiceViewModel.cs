using ComputerRepairService.Presentation.Common.Messages;
using CommunityToolkit.Mvvm.Messaging;
using ComputerRepairService.Presentation.Common;
using ComputerRepairService.Domain.Entities;
using ComputerRepairService.Application.Dtos;
using ComputerRepairService.Application.Services;
using ComputerRepairService.Presentation.ViewModels.Many;
using System.Windows.Input;

namespace ComputerRepairService.Presentation.ViewModels.Single
{
    public class JobServiceViewModel : BaseCreateViewModel<JobServiceService, JobServiceDto, JobService>
    {
        public ICommand SelectServiceCommand { get; set; } = null!;
        public int JobId
        {
            get => Model.JobId;
            set
            {
                if (Model.JobId != value)
                {
                    Model.JobId = value;
                    OnPropertyChanged(() => JobId);
                }
            }
        }
        public int ServiceId
        {
            get => Model.ServiceId;
            set
            {
                if (Model.ServiceId != value)
                {
                    Model.ServiceId = value;
                    OnPropertyChanged(() => ServiceId);
                    Cost = Service.GetServiceCostByServiceId(value);
                }
            }
        }
        public decimal Cost
        {
            get => Model.Cost;
            set
            {
                if (Model.Cost != value)
                {
                    Model.Cost = value;
                    OnPropertyChanged(() => Cost);
                }
            }
        }

        private string? _ServiceName { get; set; } = null!;
        public string? ServiceName
        {
            get => _ServiceName;
            set
            {
                if (_ServiceName != value)
                {
                    _ServiceName = value;
                    OnPropertyChanged(() => ServiceName);
                }
            }
        }
        private int _NumberOfActiveServices;
        public int NumberOfActiveServices
        {
            get => _NumberOfActiveServices;
            set
            {
                if (_NumberOfActiveServices != value)
                {
                    _NumberOfActiveServices = value;
                    OnPropertyChanged(() => NumberOfActiveServices);
                }
            }
        }
        public JobServiceViewModel(JobServiceService service, IViewModelFactory viewModelFactory)
            : base(service, "Job Service", viewModelFactory)
        {
            Initialize();
        }

        public JobServiceViewModel(JobServiceService service, IViewModelFactory viewModelFactory, int id)
            : base(service, id, "Job Service", viewModelFactory)
        {
            Initialize();
            ServiceName = Service.GetServiceNameById(ServiceId);
        }

        private void Initialize()
        {
            ServiceName = "Select Service";
            NumberOfActiveServices = Service.InitializeNumberOfActiveServices();
            SelectServiceCommand = new BaseCommand(SelectService);
            WeakReferenceMessenger.Default.Register<SelectedObjectMessage<ServiceDto>>(this, (_, message) => GetSelectedService(message));
        }
        private void SelectService()
        {
            //Send message to show servicses and select one of them
            WeakReferenceMessenger.Default.Send<OpenViewMessage>(new OpenViewMessage()
            {
                Sender = this,
                ViewModelToBeOpened = ViewModelFactory.Create<ServicesWithCallbackViewModel>(this)
            });
        }
        private void GetSelectedService(SelectedObjectMessage<ServiceDto> message)
        {
            if (message.WhoRequestedToSelect == this && message.SelectedObject is not null)
            {
                ServiceId = message.SelectedObject.Id;
                ServiceName = message.SelectedObject.ServiceName;
            }
        }

        public override void ClearInputFields()
        {
            ServiceId = 0;
            ServiceName = "Select Service";
            Cost = 0;
        }
    }
}
