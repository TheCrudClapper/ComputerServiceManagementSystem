using ComputerRepairService.Application.BusinessObjects;
using ComputerRepairService.Application.Services;
using ComputerRepairService.Presentation.Common;
using System.Windows.Input;

namespace ComputerRepairService.Presentation.ViewModels.Business;

public class RaportViewModel : WorkspaceViewModel
{
    private readonly RaportService _raportService;
    private RaportDto? _raport;
    private string _isVisible = "Hidden";
    private string _periodLabel = "Select a period and generate a report";

    public RaportViewModel(RaportService raportService, IViewModelFactory viewModelFactory)
        : base("Raport", viewModelFactory)
    {
        _raportService = raportService;
        IsAll = false;
        GenerateCommand = new BaseCommand(GenerateResult);
        ClearCommand = new BaseCommand(ClearFields);
    }

    public ICommand GenerateCommand { get; }

    public ICommand ClearCommand { get; }

    public string IsVisible
    {
        get => _isVisible;
        private set => SetProperty(ref _isVisible, value);
    }

    public string PeriodLabel
    {
        get => _periodLabel;
        private set => SetProperty(ref _periodLabel, value);
    }

    public RaportDto? Raport
    {
        get => _raport;
        private set => SetProperty(ref _raport, value);
    }

    public DateTime? DateFrom
    {
        get => _raportService.DateFrom;
        set
        {
            if (_raportService.DateFrom != value)
            {
                _raportService.DateFrom = value;
                OnPropertyChanged();
            }
        }
    }

    public DateTime? DateTo
    {
        get => _raportService.DateTo;
        set
        {
            if (_raportService.DateTo != value)
            {
                _raportService.DateTo = value;
                OnPropertyChanged();
            }
        }
    }

    public bool IsAll
    {
        get => _raportService.IsAll;
        set
        {
            if (_raportService.IsAll != value)
            {
                _raportService.IsAll = value;
                OnPropertyChanged();
            }
        }
    }

    public void GenerateResult()
    {
        Raport = _raportService.GetRaportDto();
        IsVisible = "Visible";
        PeriodLabel = _raportService.IsAll
            ? "CSMS Stats - All Time"
            : $"CSMS Stats From {DateFrom?.ToString("yyyy-MM-dd") ?? "beginning"} to {DateTo?.ToString("yyyy-MM-dd") ?? "today"}";
    }

    public void ClearFields()
    {
        IsAll = false;
        DateFrom = null;
        DateTo = null;
        Raport = null;
        IsVisible = "Hidden";
        PeriodLabel = "Select a period and generate a report";
    }
}
