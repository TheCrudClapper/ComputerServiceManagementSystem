using CommunityToolkit.Mvvm.Messaging;
using ComputerRepairService.Presentation.Common;
using ComputerRepairService.Presentation.Common.Messages;
using ComputerRepairService.Presentation.ViewModels.Business;
using ComputerRepairService.Presentation.ViewModels.Many;
using ComputerRepairService.Presentation.ViewModels.Single;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;

namespace ComputerRepairService.Presentation.ViewModels;

public class MainWindowViewModel : BaseViewModel
{
    private readonly IViewModelFactory _viewModelFactory;

    public MainWindowViewModel(IViewModelFactory viewModelFactory)
    {
        _viewModelFactory = viewModelFactory;
        ExitAppCommand = new BaseCommand(ExitApp);
        Workspaces = new ObservableCollection<WorkspaceViewModel>();
        Workspaces.CollectionChanged += OnWorkspacesChanged;

        try
        {
            CreateView(_viewModelFactory.Create<DashboardViewModel>());
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Unable to load the dashboard. Check the database connection in appsettings.json.{Environment.NewLine}{ex.Message}",
                "Startup Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        WeakReferenceMessenger.Default.Register<OpenViewMessage>(this, (_, message) => OpenView(message));
    }

    public ICommand OpenAddCustomerView => new BaseCommand(() => CreateView(_viewModelFactory.Create<AddCustomerViewModel>()));
    public ICommand OpenCustomerManagmentView => new BaseCommand(() => CreateView(_viewModelFactory.Create<CustomersViewModel>()));
    public ICommand OpenAddEmployeeView => new BaseCommand(() => CreateView(_viewModelFactory.Create<AddEmployeeViewModel>()));
    public ICommand OpenManageEmployeeView => new BaseCommand(() => CreateView(_viewModelFactory.Create<EmployeesViewModel>()));
    public ICommand OpenAddNewPositionView => new BaseCommand(() => CreateView(_viewModelFactory.Create<AddNewPositionViewModel>()));
    public ICommand OpenManagePositionView => new BaseCommand(() => CreateView(_viewModelFactory.Create<PositionsViewModel>()));
    public ICommand OpenAddPartCategoriesView => new BaseCommand(() => CreateView(_viewModelFactory.Create<AddPartCategoryViewModel>()));
    public ICommand OpenManagePartCategoriesView => new BaseCommand(() => CreateView(_viewModelFactory.Create<PartCategoriesViewModel>()));
    public ICommand OpenManageSuppliersView => new BaseCommand(() => CreateView(_viewModelFactory.Create<SuppliersViewModel>()));
    public ICommand OpenAddSuppliersView => new BaseCommand(() => CreateView(_viewModelFactory.Create<AddSupplierViewModel>()));
    public ICommand OpenAddServicesView => new BaseCommand(() => CreateView(_viewModelFactory.Create<AddServiceViewModel>()));
    public ICommand OpenManageServicesView => new BaseCommand(() => CreateView(_viewModelFactory.Create<ServicesViewModel>()));
    public ICommand OpenAddPartView => new BaseCommand(() => CreateView(_viewModelFactory.Create<AddPartViewModel>()));
    public ICommand OpenManageParts => new BaseCommand(() => CreateView(_viewModelFactory.Create<PartsViewModel>()));
    public ICommand OpenManageInvoices => new BaseCommand(() => CreateView(_viewModelFactory.Create<InvoicesViewModel>()));
    public ICommand OpenManageFeedbacks => new BaseCommand(() => CreateView(_viewModelFactory.Create<FeedbacksViewModel>()));
    public ICommand OpenAddInvoiceView => new BaseCommand(() => CreateView(_viewModelFactory.Create<AddInvoiceViewModel>()));
    public ICommand OpenAddOrderView => new BaseCommand(() => CreateView(_viewModelFactory.Create<AddOrderViewModel>()));
    public ICommand OpenManageOrdersView => new BaseCommand(() => CreateView(_viewModelFactory.Create<OrdersViewModels>()));
    public ICommand OpenManageRepairsView => new BaseCommand(() => CreateView(_viewModelFactory.Create<RepairsViewModel>()));
    public ICommand OpenAddNewRepairView => new BaseCommand(() => CreateView(_viewModelFactory.Create<AddNewRepairViewModel>()));
    public ICommand OpenAddScheduleView => new BaseCommand(() => CreateView(_viewModelFactory.Create<AddScheduleViewModel>()));
    public ICommand OpenManageSchedulesView => new BaseCommand(() => CreateView(_viewModelFactory.Create<SchedulesViewModel>()));
    public ICommand OpenDashboardView => new BaseCommand(() => CreateView(_viewModelFactory.Create<DashboardViewModel>()));
    public ICommand OpenRaportView => new BaseCommand(() => CreateView(_viewModelFactory.Create<RaportViewModel>()));
    public ICommand OpenJobStatusesView => new BaseCommand(() => CreateView(_viewModelFactory.Create<JobStatusesViewModel>()));
    public ICommand OpenJobStatus => new BaseCommand(() => CreateView(_viewModelFactory.Create<JobStatusViewModel>()));
    public ICommand ExitAppCommand { get; }

    public ObservableCollection<WorkspaceViewModel> Workspaces { get; }

    private void OnWorkspacesChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.NewItems is not null)
        {
            foreach (WorkspaceViewModel workspace in e.NewItems)
            {
                workspace.RequestClose += OnWorkspaceRequestClose;
            }
        }

        if (e.OldItems is not null)
        {
            foreach (WorkspaceViewModel workspace in e.OldItems)
            {
                workspace.RequestClose -= OnWorkspaceRequestClose;
            }
        }
    }

    private void OnWorkspaceRequestClose(object? sender, EventArgs e)
    {
        if (sender is WorkspaceViewModel workspace && Workspaces.Remove(workspace))
        {
            WeakReferenceMessenger.Default.UnregisterAll(workspace);
            workspace.ReleaseScope();
        }
    }

    private void OpenView(OpenViewMessage message)
    {
        CreateView(message.ViewModelToBeOpened);
    }

    private void CreateView(WorkspaceViewModel workspace)
    {
        Workspaces.Add(workspace);
        SetActiveWorkspace(workspace);
    }

    private void SetActiveWorkspace(WorkspaceViewModel workspace)
    {
        Debug.Assert(Workspaces.Contains(workspace));

        ICollectionView? collectionView = CollectionViewSource.GetDefaultView(Workspaces);
        collectionView?.MoveCurrentTo(workspace);
    }

    private void ExitApp() => System.Windows.Application.Current.Shutdown();
}
