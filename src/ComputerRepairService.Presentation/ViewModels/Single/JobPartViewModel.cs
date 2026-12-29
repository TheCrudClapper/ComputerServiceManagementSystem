using ComputerRepairService.Presentation.Common.Messages;
using CommunityToolkit.Mvvm.Messaging;
using ComputerRepairService.Presentation.Common;
using ComputerRepairService.Domain.Entities;
using ComputerRepairService.Application.Dtos;
using ComputerRepairService.Application.Services;
using ComputerRepairService.Presentation.ViewModels.Many;
using System.Windows;
using System.Windows.Input;

namespace ComputerRepairService.Presentation.ViewModels.Single
{
    public class JobPartViewModel : BaseCreateViewModel<JobPartService, JobPartDto, JobPart>
    {
        public ICommand SelectPartCommand { get; set; } = null!;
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
        public int AvailablePartQuantity
        {
            get => Service.availablePartQuantity;
            set
            {
                if (Service.availablePartQuantity != value)
                {
                    Service.availablePartQuantity = value;
                    OnPropertyChanged(() => AvailablePartQuantity);
                }
            }
        }
        public int PartId
        {
            get => Model.PartId;
            set
            {
                if (Model.PartId != value)
                {
                    Model.PartId = value;
                    OnPropertyChanged(() => PartId);
                    //whenewer part id changes we download default price from unit price
                    Cost = Service.GetPartCostByPartId(value);
                    AvailablePartQuantity = Service.GetPartAvailableQuantity(value);
                }
            }
        }
        public int QuantityUsed
        {
            get => Model.QuantityUsed;
            set
            {
                if (Model.QuantityUsed != value)
                {
                    Model.QuantityUsed = value;
                    OnPropertyChanged(() => QuantityUsed);
                }
            }
        }
        public decimal? Cost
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
        private string? _PartName { get; set; } = null!;
        public string? PartName
        {
            get => _PartName;
            set
            {
                if (_PartName != value)
                {
                    _PartName = value;
                    OnPropertyChanged(() => PartName);
                }
            }
        }
        private int _NumberOfActiveParts;
        public int NumberOfActiveParts
        {
            get => _NumberOfActiveParts;
            set
            {
                if (_NumberOfActiveParts != value)
                {
                    _NumberOfActiveParts = value;
                    OnPropertyChanged(() => NumberOfActiveParts);
                }
            }
        }
        public JobPartViewModel(JobPartService service, IViewModelFactory viewModelFactory)
            : base(service, "Job Part", viewModelFactory)
        {
            Initialize();
        }

        public JobPartViewModel(JobPartService service, IViewModelFactory viewModelFactory, int id)
            : base(service, id, "Job Part", viewModelFactory)
        {
            Initialize();

            PartId = Model.PartId;
            Cost = Model.Cost;
            AvailablePartQuantity = Service.GetPartAvailableQuantity(Model.PartId);
            PartName = Service.GetPartNameById(Model.PartId);
        }

        private void Initialize()
        {
            PartName = "Select Part";
            SelectPartCommand = new BaseCommand(SelectPart);
            NumberOfActiveParts = Service.InitializeNumberOfActivePart();
            WeakReferenceMessenger.Default.Register<SelectedObjectMessage<PartDto>>(this, (_, message) => GetSelectedPart(message));
        }

        public void SelectPart()
        {
            WeakReferenceMessenger.Default.Send(new OpenViewMessage
            {
                Sender = this,
                ViewModelToBeOpened = ViewModelFactory.Create<PartsWithCallbackViewModel>(this)
            });
        }

        public void GetSelectedPart(SelectedObjectMessage<PartDto> message)
        {
            if (message.WhoRequestedToSelect == this && message.SelectedObject is not null)
            {
                PartId = message.SelectedObject.Id;
                PartName = message.SelectedObject.PartName;
            }
        }

        public override void ClearInputFields()
        {
            PartId = 0;
            PartName = "Select Part";
            QuantityUsed = 0;
            Cost = 0;
        }
    }
}

