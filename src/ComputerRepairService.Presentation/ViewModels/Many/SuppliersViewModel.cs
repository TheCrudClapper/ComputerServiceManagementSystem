using ComputerRepairService.Presentation.ViewModels.Single;
using ComputerRepairService.Presentation.Common.Messages;
using CommunityToolkit.Mvvm.Messaging;
using ComputerRepairService.Presentation.Common;
using ComputerRepairService.Domain.Entities;
using ComputerRepairService.Application.Dtos;
using ComputerRepairService.Application.Services;
namespace ComputerRepairService.Presentation.ViewModels.Many
{
    public class SuppliersViewModel : BaseManyViewModel<SupplierService, SupplierDto, Supplier>
    {
        public DateTime? DateCreatedFrom
        {
            get => Service.DateCreatedFrom;
            set
            {
                if (Service.DateCreatedFrom != value)
                {
                    Service.DateCreatedFrom = value;
                    OnPropertyChanged(() => DateCreatedFrom);
                }
            }
        }

        public DateTime? DateCreatedTo
        {
            get => Service.DateCreatedTo;
            set
            {
                if (Service.DateCreatedTo != value)
                {
                    Service.DateCreatedTo = value;
                    OnPropertyChanged(() => DateCreatedTo);
                }
            }
        }

        public SuppliersViewModel(SupplierService service, IViewModelFactory viewModelFactory) : base(service, "Suppliers", viewModelFactory)
        {
            SearchProperty = SearchComboBoxDto.FirstOrDefault()?.PropertyTitle;
        }

        protected override void ClearFilters()
        {
            DateCreatedFrom = null;
            DateCreatedTo = null;
            SearchInput = null;
            SearchProperty = SearchComboBoxDto.FirstOrDefault()?.PropertyTitle;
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
                    ViewModelToBeOpened = ViewModelFactory.Create<AddSupplierViewModel>(SelectedModel.Id)
                });
            }
        }
        protected override void CreateNew()
        {
            WeakReferenceMessenger.Default.Send<OpenViewMessage>(new OpenViewMessage()
            {
                Sender = this,
                ViewModelToBeOpened = ViewModelFactory.Create<AddSupplierViewModel>()
            });
        }

    }
}
