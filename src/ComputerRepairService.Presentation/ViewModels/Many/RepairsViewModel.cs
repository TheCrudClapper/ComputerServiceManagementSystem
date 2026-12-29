using ComputerRepairService.Presentation.Common.Messages;
using CommunityToolkit.Mvvm.Messaging;
using ComputerRepairService.Presentation.Common;
using ComputerRepairService.Domain.Entities;
using ComputerRepairService.Application.Dtos;
using ComputerRepairService.Application.Services;
using ComputerRepairService.Presentation.ViewModels.Single;

namespace ComputerRepairService.Presentation.ViewModels.Many
{
    public class RepairsViewModel : BaseManyViewModel<RepairJobService, RepairJobDto, RepairJob>
    {

        public decimal? TotalCostFrom
        {
            get => Service.TotalCostFrom;
            set
            {
                if (Service.TotalCostFrom != value)
                {
                    Service.TotalCostFrom = value;
                    OnPropertyChanged(() => TotalCostFrom);
                }
            }
        }
        public decimal? TotalCostTo
        {
            get => Service.TotalCostTo;
            set
            {
                if (Service.TotalCostTo != value)
                {
                    Service.TotalCostTo = value;
                    OnPropertyChanged(() => TotalCostTo);
                }
            }
        }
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

        public RepairsViewModel(RepairJobService service, IViewModelFactory viewModelFactory) : base(service, "Repairs", viewModelFactory)
        {

        }

        protected override void ClearFilters()
        {
            TotalCostFrom = null;
            TotalCostTo = null;
            DateCreatedFrom = null;
            DateCreatedTo = null;
            SearchInput = null;
            SearchProperty = SearchComboBoxDto.FirstOrDefault()?.PropertyTitle;
            OrderAscending = false;
            OrderProperty = OrderComboBoxDto.FirstOrDefault()?.PropertyTitle;
            Refresh();
        }

        protected override void HandleSelect()
        {
            if (SelectedModel != null)
            {
                WeakReferenceMessenger.Default.Send<OpenViewMessage>(new OpenViewMessage()
                {
                    Sender = this,
                    ViewModelToBeOpened = ViewModelFactory.Create<AddNewRepairViewModel>(SelectedModel.Id)
                });
            }
        }
        protected override void CreateNew()
        {
            WeakReferenceMessenger.Default.Send<OpenViewMessage>(new OpenViewMessage()
            {
                Sender = this,
                ViewModelToBeOpened = ViewModelFactory.Create<AddNewRepairViewModel>()
            });
        }
    }
}
