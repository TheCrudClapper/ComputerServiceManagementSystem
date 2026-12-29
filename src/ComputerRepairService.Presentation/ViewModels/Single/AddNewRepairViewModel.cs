using ComputerRepairService.Presentation.Common.Messages;
using CommunityToolkit.Mvvm.Messaging;
using ComputerRepairService.Presentation.Common;
using ComputerRepairService.Domain.Entities;
using ComputerRepairService.Application.Dtos;
using ComputerRepairService.Application.Services;
using ComputerRepairService.Presentation.ViewModels.Many;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace ComputerRepairService.Presentation.ViewModels.Single
{
    public class AddNewRepairViewModel : BaseCreateViewModel<RepairJobService, RepairJobDto, RepairJob>
    {
        private JobServiceService _JobServiceService
        {
            get => Service._JobServiceService;
        }
        private JobPartService _JobPartService
        {
            get => Service._JobPartService;
        }
        public ICommand AddJobPartCommand { get; set; }
        public ICommand AddJobServiceCommand { get; set; }
        public ICommand DeleteJobServiceCommand { get; set; }
        public ICommand DeleteJobPartCommand { get; set; }
        public ICommand RefreshJobServicesCommand { get; set; }
        public ICommand RefreshJobPartsCommand { get; set; }
        public ICommand SelectRepairJobCommand { get; set; }
        public ICommand SelectCustomerCommand { get; set; }
        public AddNewRepairViewModel(RepairJobService service, IViewModelFactory viewModelFactory) : base(service, "Repair", viewModelFactory)
        {
            ClearInputsCommand = new BaseCommand(() => ClearInputFields());
            RefreshJobServicesCommand = new BaseCommand(() => RefreshJobServices());
            RefreshJobPartsCommand = new BaseCommand(() => RefreshJobParts());
            DeleteJobPartCommand = new BaseCommand(() => DeleteJobPart());
            DeleteJobServiceCommand = new BaseCommand(() => DeleteJobService());
            SelectRepairJobCommand = new BaseCommand(() => SelectRepairJob());
            SelectCustomerCommand = new BaseCommand(() => SelectCustomer());
            AddJobPartCommand = new BaseCommand(() => OpenAddJobPart());
            AddJobServiceCommand = new BaseCommand(() => OpenAddJobService());
            JobStatuses = Service.InitializeJobStatusesComboBox();
            WeakReferenceMessenger.Default.Register<SelectedObjectMessage<RepairJobDto>>(this, (recipient, message) => GetSelectedRepairJob(message));
            WeakReferenceMessenger.Default.Register<SelectedObjectMessage<CustomerDto>>(this, (recipient, message) => GetSelectedCustomer(message));
        }
        public AddNewRepairViewModel(RepairJobService service, IViewModelFactory viewModelFactory, int id) : base(service, id, "Repair", viewModelFactory)
        {
            ClearInputsCommand = new BaseCommand(() => ClearInputFields());
            RefreshJobServicesCommand = new BaseCommand(() => RefreshJobServices());
            RefreshJobPartsCommand = new BaseCommand(() => RefreshJobParts());
            DeleteJobPartCommand = new BaseCommand(() => DeleteJobPart());
            DeleteJobServiceCommand = new BaseCommand(() => DeleteJobService());
            SelectRepairJobCommand = new BaseCommand(() => SelectRepairJob());
            SelectCustomerCommand = new BaseCommand(() => SelectCustomer());
            AddJobPartCommand = new BaseCommand(() => OpenAddJobPart());
            AddJobServiceCommand = new BaseCommand(() => OpenAddJobService());
            JobStatuses = Service.InitializeJobStatusesComboBox();
            WeakReferenceMessenger.Default.Register<SelectedObjectMessage<RepairJobDto>>(this, (recipient, message) => GetSelectedRepairJob(message));
            WeakReferenceMessenger.Default.Register<SelectedObjectMessage<CustomerDto>>(this, (recipient, message) => GetSelectedCustomer(message));
            CustomerName = Service.GetCustomerNameById(CustomerId);
            SelectedRepairJobId = Model.Id;
        }
        public int CustomerId
        {
            get => Model.CustomerId;
            set
            {
                if (Model.CustomerId != value)
                {
                    Model.CustomerId = value;
                    OnPropertyChanged(() => CustomerId);
                }
            }
        }
        private int? _SelectedRepairJobId;
        public int? SelectedRepairJobId
        {
            get => _SelectedRepairJobId;
            set
            {
                if (_SelectedRepairJobId != value)
                {
                    _SelectedRepairJobId = value;
                    OnPropertyChanged(() => SelectedRepairJobId);
                    RefreshJobServices();
                    RefreshJobParts();
                    calculateTotalCosts();
                }
            }
        }
        private string _CustomerName { get; set; } = null!;
        public string CustomerName
        {
            get => _CustomerName;
            set
            {
                if (_CustomerName != value)
                {
                    _CustomerName = value;
                    OnPropertyChanged(() => CustomerName);
                }
            }
        }
        public string? IssueDescription
        {
            get => Model.IssueDescription;
            set
            {
                if (Model.IssueDescription != value)
                {
                    Model.IssueDescription = value;
                    OnPropertyChanged(() => IssueDescription);
                }
            }
        }
        public int JobStatusId
        {
            get => Model.JobStatus;
            set
            {
                if (Model.JobStatus != value)
                {
                    Model.JobStatus = value;
                    OnPropertyChanged(() => JobStatusId);
                }
            }
        }
        private ObservableCollection<ComboBoxDto> _JobStatuses { get; set; } = null!;
        public ObservableCollection<ComboBoxDto> JobStatuses
        {
            get => _JobStatuses;
            set
            {
                if (_JobStatuses != value)
                {
                    _JobStatuses = value;
                    OnPropertyChanged(() => JobStatuses);
                }
            }
        }
        private ObservableCollection<JobServiceDto> _JobServices { get; set; } = null!;
        public ObservableCollection<JobServiceDto> JobServices
        {
            get => _JobServices;
            set
            {
                if (_JobServices != value)
                {
                    _JobServices = value;
                    OnPropertyChanged(() => JobServices);
                }
            }
        }
        private ObservableCollection<JobPartDto> _JobParts { get; set; } = null!;
        public ObservableCollection<JobPartDto> JobParts
        {
            get => _JobParts;
            set
            {
                if (_JobParts != value)
                {
                    _JobParts = value;
                    OnPropertyChanged(() => JobParts);
                }
            }
        }
        public void RefreshJobServices()
        {
            if (SelectedRepairJobId.HasValue)
            {
                JobServices = new ObservableCollection<JobServiceDto>(
                    _JobServiceService.GetModelsBySelectedRepairID(SelectedRepairJobId.Value)
                );
            }
            else
            {
                JobServices = new ObservableCollection<JobServiceDto>();
            }
        }
        public void RefreshJobParts()
        {
            if (SelectedRepairJobId.HasValue)
            {
                JobParts = new ObservableCollection<JobPartDto>(
                    _JobPartService.GetModelsBySelectedRepairID(SelectedRepairJobId.Value)
                );
            }
            else
            {
                JobParts = new ObservableCollection<JobPartDto>();
            }
        }
        //property that holds total service cost value
        private decimal? _TotalServicesCost { get; set; } = null!;
        public decimal? TotalServicesCost
        {
            get => _TotalServicesCost;
            set
            {
                if (_TotalServicesCost != value)
                {
                    _TotalServicesCost = value;
                    OnPropertyChanged(() => TotalServicesCost);
                }
            }
        }

        //propterty that holds total parts cost
        private decimal? _TotalPartsCost { get; set; } = null!;
        public decimal? TotalPartsCost
        {
            get => _TotalPartsCost;
            set
            {
                if (_TotalPartsCost != value)
                {
                    _TotalPartsCost = value;
                    OnPropertyChanged(() => TotalPartsCost);
                }
            }
        }
        //property that holds total cost of parts nad services combined
        private decimal? _TotalCost { get; set; } = null!;
        public decimal? TotalCost
        {
            get => _TotalCost;
            set
            {
                if (_TotalCost != value)
                {
                    _TotalCost = value;
                    OnPropertyChanged(() => TotalCost);
                }
            }
        }
        private JobPartDto _SelectedJobPartDto { get; set; } = null!;
        public JobPartDto SelectedJobPartDto
        {
            get => _SelectedJobPartDto;
            set
            {
                if (_SelectedJobPartDto != value)
                {
                    _SelectedJobPartDto = value;
                    OnPropertyChanged(() => SelectedJobPartDto);
                }
            }
        }
        private JobServiceDto _SelectedJobServiceDto { get; set; } = null!;
        public JobServiceDto SelectedJobServiceDto
        {
            get => _SelectedJobServiceDto;
            set
            {
                if (_SelectedJobServiceDto != value)
                {
                    _SelectedJobServiceDto = value;
                    OnPropertyChanged(() => SelectedJobServiceDto);
                }
            }
        }
        //sending message to open new window in order to select repair job
        private void SelectRepairJob()
        {
            //send message to show repair job and select one of them
            WeakReferenceMessenger.Default.Send<OpenViewMessage>(new OpenViewMessage()
            {
                Sender = this,
                ViewModelToBeOpened = ViewModelFactory.Create<RepairsWithCallbackViewModel>(this)
            });
        }
        //method that gets selected repair job and assigns values to fields
        private void GetSelectedRepairJob(SelectedObjectMessage<RepairJobDto> message)
        {
            if (message.WhoRequestedToSelect == this && message.SelectedObject is not null)
            {
                SelectedRepairJobId = message.SelectedObject.Id;
                CustomerId = message.SelectedObject.CustomerId;
                CustomerName = message.SelectedObject.CustomerName;
            }
        }
        //sending message to open new window in order to select customer
        private void SelectCustomer()
        {
            WeakReferenceMessenger.Default.Send<OpenViewMessage>(new OpenViewMessage()
            {
                Sender = this,
                ViewModelToBeOpened = ViewModelFactory.Create<CustomersWithCallbackViewModel>(this)
            });

        }
        //function that gets selected customer and assigns values to fields
        private void GetSelectedCustomer(SelectedObjectMessage<CustomerDto> message)
        {
            if (message.WhoRequestedToSelect == this && message.SelectedObject is not null)
            {
                CustomerId = message.SelectedObject.Id;
                CustomerName = message.SelectedObject.FirstName + " " + message.SelectedObject.Surname;
            }
        }
        //function that calcuates total costs displayed in view 
        //using methods defined on service
        public void calculateTotalCosts()
        {
            if (SelectedRepairJobId.HasValue)
            {
                var (servicesCost, partsCost, totalCost) = Service.CalculateTotalCosts(SelectedRepairJobId.Value);
                TotalCost = totalCost;
                TotalPartsCost = partsCost;
                TotalServicesCost = servicesCost;
            }
            else
            {
                TotalPartsCost = 0;
                TotalServicesCost = 0;
                TotalCost = 0;
            }

        }
        public void DeleteJobPart()
        {
            if (SelectedJobPartDto is not null)
            {
                _JobPartService.DeleteModel(SelectedJobPartDto);
                JobParts.Remove(SelectedJobPartDto);
                SelectedJobPartDto = null!;
                calculateTotalCosts();
            }
        }
        public void DeleteJobService()
        {
            if (SelectedJobServiceDto is not null)
            {
                _JobServiceService.DeleteModel(SelectedJobServiceDto);
                JobServices.Remove(SelectedJobServiceDto);
                SelectedJobServiceDto = null!;
                calculateTotalCosts();
            }
        }
        public override void ClearInputFields()
        {
            CustomerId = 0;
            CustomerName = string.Empty;
            JobStatusId = 0;
            IssueDescription = string.Empty;
            SelectedRepairJobId = null;
            SelectedJobPartDto = null!;
            SelectedJobServiceDto = null!;
            JobParts = new ObservableCollection<JobPartDto>();
            JobServices = new ObservableCollection<JobServiceDto>();
            TotalPartsCost = 0;
            TotalServicesCost = 0;
            TotalCost = 0;
        }

        private void OpenAddJobService()
        {
            if (!SelectedRepairJobId.HasValue)
            {
                MessageBox.Show("Please, first choose repair !", "Select Repair!");
                return;
            }

            var viewModel = ViewModelFactory.Create<JobServiceViewModel>();
            viewModel.JobId = SelectedRepairJobId.Value;
            WeakReferenceMessenger.Default.Send(new OpenViewMessage
            {
                Sender = this,
                ViewModelToBeOpened = viewModel
            });
        }

        private void OpenAddJobPart()
        {
            if (!SelectedRepairJobId.HasValue)
            {
                MessageBox.Show("Please, first choose repair !", "Select Repair!");
                return;
            }

            var viewModel = ViewModelFactory.Create<JobPartViewModel>();
            viewModel.JobId = SelectedRepairJobId.Value;
            WeakReferenceMessenger.Default.Send(new OpenViewMessage
            {
                Sender = this,
                ViewModelToBeOpened = viewModel
            });
        }
    }
}
