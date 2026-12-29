using ComputerRepairService.Presentation.Common;
using ComputerRepairService.Domain.Entities;
using ComputerRepairService.Application.Dtos;
using ComputerRepairService.Application.Services;

namespace ComputerRepairService.Presentation.ViewModels.Single
{
    public class AddServiceViewModel : BaseCreateViewModel<ServiceService, ServiceDto, Service>
    {
        public string ServiceName
        {
            get => Model.ServiceName;
            set
            {
                if (Model.ServiceName != value)
                {
                    Model.ServiceName = value;
                    OnPropertyChanged(() => ServiceName);
                }
            }
        }
        public decimal BasePrice
        {
            get => Model.BasePrice;
            set
            {
                if (Model.BasePrice != value)
                {
                    Model.BasePrice = value;
                    OnPropertyChanged(() => BasePrice);
                }
            }
        }
        public string? ServiceDescription
        {
            get => Model.ServiceDescription;
            set
            {
                if (Model.ServiceDescription != value)
                {
                    Model.ServiceDescription = value;
                    OnPropertyChanged(() => ServiceDescription);
                }
            }
        }
        private int _numberOfActiveServices;
        public int NumberOfActiveServices
        {
            get => _numberOfActiveServices;
            set
            {
                if (_numberOfActiveServices != value)
                {
                    _numberOfActiveServices = value;
                    OnPropertyChanged(() => NumberOfActiveServices);
                }
            }
        }

        public override void ClearInputFields()
        {
            ServiceName = string.Empty;
            ServiceDescription = string.Empty;
            BasePrice = 0;
        }
        public AddServiceViewModel(ServiceService service, IViewModelFactory viewModelFactory) : base(service, "New Service", viewModelFactory)
        {
            ClearInputsCommand = new BaseCommand(() => ClearInputFields());
            NumberOfActiveServices = Service.InitializeNumberOfActiveServices();
        }
        public AddServiceViewModel(ServiceService service, IViewModelFactory viewModelFactory, int id) : base(service, id, "Service", viewModelFactory)
        {
            ClearInputsCommand = new BaseCommand(() => ClearInputFields());
            NumberOfActiveServices = Service.InitializeNumberOfActiveServices();
        }
    }
}
