using ComputerRepairService.Presentation.Common.Messages;
using CommunityToolkit.Mvvm.Messaging;
using ComputerRepairService.Presentation.Common;
using ComputerRepairService.Domain.Entities;
using ComputerRepairService.Application.Dtos;
using ComputerRepairService.Application.Services;
using ComputerRepairService.Presentation.ViewModels.Single;

namespace ComputerRepairService.Presentation.ViewModels.Many
{
    public class SchedulesViewModel : BaseManyViewModel<ScheduleService, ScheduleDto, Schedule>
    {
        public bool HasEndDate
        {
            get => Service.HasEndDate;
            set
            {
                if (Service.HasEndDate != value)
                {
                    Service.HasEndDate = value;
                    OnPropertyChanged(() => HasEndDate);
                }
            }
        }
        public DateTime? DateDue
        {
            get => Service.DateDue;
            set
            {
                if (Service.DateDue != value)
                {
                    Service.DateDue = value;
                    OnPropertyChanged(() => DateDue);
                }
            }
        }
        public DateTime? StartDate
        {
            get => Service.StartDate;
            set
            {
                if (Service.StartDate != value)
                {
                    Service.StartDate = value;
                    OnPropertyChanged(() => StartDate);
                }
            }
        }
        public DateTime? EndDate
        {
            get => Service.EndDate;
            set
            {
                if (Service.EndDate != value)
                {
                    Service.EndDate = value;
                    OnPropertyChanged(() => EndDate);
                }
            }
        }
        public SchedulesViewModel(ScheduleService service, IViewModelFactory viewModelFactory) : base(service, "Schedules", viewModelFactory)
        {
            SearchProperty = SearchComboBoxDto.FirstOrDefault()?.PropertyTitle;
        }

        protected override void ClearFilters()
        {
            HasEndDate = false;
            StartDate = null;
            EndDate = null;
            DateDue = null;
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
                    ViewModelToBeOpened = ViewModelFactory.Create<AddScheduleViewModel>(SelectedModel.Id)
                });
            }
        }
        protected override void CreateNew()
        {
            WeakReferenceMessenger.Default.Send<OpenViewMessage>(new OpenViewMessage()
            {
                Sender = this,
                ViewModelToBeOpened = ViewModelFactory.Create<AddScheduleViewModel>()
            });
        }
    }
}
