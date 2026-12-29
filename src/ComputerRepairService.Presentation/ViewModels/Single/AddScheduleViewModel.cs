using ComputerRepairService.Presentation.Common.Messages;
using CommunityToolkit.Mvvm.Messaging;
using ComputerRepairService.Presentation.Common;
using ComputerRepairService.Domain.Entities;
using ComputerRepairService.Application.Dtos;
using ComputerRepairService.Application.Services;
using ComputerRepairService.Presentation.ViewModels.Many;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace ComputerRepairService.Presentation.ViewModels.Single
{
    public class AddScheduleViewModel : BaseCreateViewModel<ScheduleService, ScheduleDto, Schedule>
    {
        public ICommand SelectRepairJobCommand { get; set; }
        public int EmployeeId
        {
            get => Model.EmployeeId;
            set
            {
                if (Model.EmployeeId != value)
                {
                    Model.EmployeeId = value;
                    OnPropertyChanged(() => EmployeeId);
                }
            }
        }
        public DateTime DateAssigned
        {
            get => Model.DateAssigned;
            set
            {
                if (Model.DateAssigned != value)
                {
                    Model.DateAssigned = value;
                    OnPropertyChanged(() => DateAssigned);
                }
            }
        }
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
        public DateTime StartDate
        {
            get => Model.StartDate;
            set
            {
                if (Model.StartDate != value)
                {
                    Model.StartDate = value;
                    OnPropertyChanged(() => StartDate);
                }
            }
        }
        public DateTime? EndDate
        {
            get => Model.EndDate;
            set
            {
                if (Model.EndDate != value)
                {
                    Model.EndDate = value;
                    OnPropertyChanged(() => EndDate);
                }
            }
        }
        private ObservableCollection<ComboBoxDto> _Employees { get; set; } = null!;
        public ObservableCollection<ComboBoxDto> Employees
        {
            get => _Employees;
            set
            {
                if (_Employees != value)
                {
                    _Employees = value;
                    OnPropertyChanged(() => Employees);
                }
            }
        }
        public int _NumberOfActiveSchedules { get; set; }
        public int NumberOfActiveSchedules
        {
            get => _NumberOfActiveSchedules;
            set
            {
                if (_NumberOfActiveSchedules != value)
                {
                    _NumberOfActiveSchedules = value;
                    OnPropertyChanged(() => NumberOfActiveSchedules);
                }
            }
        }
        public AddScheduleViewModel(ScheduleService service, IViewModelFactory viewModelFactory) : base(service, "Schedule", viewModelFactory)
        {
            DateAssigned = DateTime.Now;
            StartDate = DateTime.Now;
            EndDate = DateTime.Now;
            NumberOfActiveSchedules = Service.InitializeNumberOfActiveSchedules();
            ClearInputsCommand = new BaseCommand(() => ClearInputFields());
            Employees = Service.InitializeEmployeesComboBox();
            SelectRepairJobCommand = new BaseCommand(() => SelectRepairJob());
            WeakReferenceMessenger.Default.Register<SelectedObjectMessage<RepairJobDto>>(this, (recipient, message) => GetSelectedRepairJob(message));
        }
        public AddScheduleViewModel(ScheduleService service, IViewModelFactory viewModelFactory, int id) : base(service, id, "Schedule", viewModelFactory)
        {
            NumberOfActiveSchedules = Service.InitializeNumberOfActiveSchedules();
            ClearInputsCommand = new BaseCommand(() => ClearInputFields());
            Employees = Service.InitializeEmployeesComboBox();
            SelectRepairJobCommand = new BaseCommand(() => SelectRepairJob());
            WeakReferenceMessenger.Default.Register<SelectedObjectMessage<RepairJobDto>>(this, (recipient, message) => GetSelectedRepairJob(message));
        }
        private void SelectRepairJob()
        {
            WeakReferenceMessenger.Default.Send<OpenViewMessage>(new OpenViewMessage()
            {
                Sender = this,
                ViewModelToBeOpened = ViewModelFactory.Create<RepairsWithCallbackViewModel>(this)
            });
        }
        private void GetSelectedRepairJob(SelectedObjectMessage<RepairJobDto> message)
        {
            if (message.WhoRequestedToSelect == this && message.SelectedObject is not null)
            {
                JobId = message.SelectedObject.Id;
            }
        }

        public override void ClearInputFields()
        {
            EmployeeId = 0;
            JobId = 0;
            DateAssigned = DateTime.Now;
            StartDate = DateTime.Now;
            EndDate = null;
        }
    }
}
