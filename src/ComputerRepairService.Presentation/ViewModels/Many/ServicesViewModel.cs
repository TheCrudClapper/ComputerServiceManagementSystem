using ComputerRepairService.Presentation.Common.Messages;
using CommunityToolkit.Mvvm.Messaging;
using ComputerRepairService.Presentation.Common;
using ComputerRepairService.Domain.Entities;
using ComputerRepairService.Application.Dtos;
using ComputerRepairService.Application.Services;
using ComputerRepairService.Presentation.ViewModels.Single;
namespace ComputerRepairService.Presentation.ViewModels.Many
{
    public class ServicesViewModel : BaseManyViewModel<ServiceService, ServiceDto, Service>
    {
        public decimal? ServicePartCostFrom
        {
            get => Service.ServicePartCostFrom;
            set
            {
                if (Service.ServicePartCostFrom != value)
                {
                    Service.ServicePartCostFrom = value;
                    OnPropertyChanged(() => ServicePartCostFrom);
                }
            }
        }
        public decimal? ServicePartCostTo
        {
            get => Service.ServicePartCostTo;
            set
            {
                if (Service.ServicePartCostTo != value)
                {
                    Service.ServicePartCostTo = value;
                    OnPropertyChanged(() => ServicePartCostTo);
                }
            }
        }
        public ServicesViewModel(ServiceService service, IViewModelFactory viewModelFactory) : base(service, "Services", viewModelFactory)
        {
        }

        protected override void ClearFilters()
        {
            ServicePartCostFrom = null;
            ServicePartCostTo = null;
            SearchProperty = SearchComboBoxDto.FirstOrDefault()?.PropertyTitle;
            SearchInput = null;
            OrderProperty = OrderComboBoxDto.FirstOrDefault()?.PropertyTitle;
            OrderAscending = false;
            Refresh();
        }

        protected override void HandleSelect()
        {
            if (SelectedModel != null)
            {
                WeakReferenceMessenger.Default.Send<OpenViewMessage>(new OpenViewMessage()
                {
                    Sender = this,
                    ViewModelToBeOpened = ViewModelFactory.Create<AddServiceViewModel>(SelectedModel.Id)
                });
            }
        }
        protected override void CreateNew()
        {
            WeakReferenceMessenger.Default.Send<OpenViewMessage>(new OpenViewMessage()
            {
                Sender = this,
                ViewModelToBeOpened = ViewModelFactory.Create<AddServiceViewModel>()
            });
        }

    }
}
