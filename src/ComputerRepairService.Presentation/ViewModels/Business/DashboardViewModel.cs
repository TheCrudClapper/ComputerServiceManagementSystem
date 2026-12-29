using ComputerRepairService.Application.BusinessObjects;
using ComputerRepairService.Application.Services;
using ComputerRepairService.Presentation.Common;
using LiveCharts;
using System.Collections.ObjectModel;

namespace ComputerRepairService.Presentation.ViewModels.Business;

public class DashboardViewModel : WorkspaceViewModel
{
    private readonly DashboardService _dashboardService;

    public DashboardViewModel(DashboardService dashboardService, IViewModelFactory viewModelFactory)
        : base("Dashboard", viewModelFactory)
    {
        _dashboardService = dashboardService;

        Cards = _dashboardService.GetCards();

        var repairsInTime = _dashboardService.GetRepairsInTime();
        var averageFeedbacks = _dashboardService.GetAvgFeedbackValueInTime();
        var invoiceValues = _dashboardService.GetInvoiceValuesInTime();

        Repairs = new ChartValues<int>(repairsInTime.Select(item => (int)item.Value));
        Months = repairsInTime.Select(item => item.Label).ToList();
        FeedbacksAvg = new ChartValues<double>(averageFeedbacks.Select(item => item.Value));
        FeedbackMonths = averageFeedbacks.Select(item => item.Label).ToList();
        InvoiceValues = new ChartValues<double>(invoiceValues.Select(item => item.Value));
        InvoiceMonths = invoiceValues.Select(item => item.Label).ToList();
    }

    public ChartValues<int> Repairs { get; }

    public List<string> Months { get; }

    public ChartValues<double> FeedbacksAvg { get; }

    public List<string> FeedbackMonths { get; }

    public ChartValues<double> InvoiceValues { get; }

    public List<string> InvoiceMonths { get; }

    public ObservableCollection<CardModel> Cards { get; }
}
