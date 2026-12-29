using ComputerRepairService.Application;
using ComputerRepairService.Infrastructure;
using ComputerRepairService.Presentation.Common;
using ComputerRepairService.Presentation.ViewModels;
using ComputerRepairService.Presentation.Views;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace ComputerRepairService.Presentation;

public partial class App : System.Windows.Application
{
    private ServiceProvider? _serviceProvider;
    private IViewModelFactory? _viewModelFactory;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddInfrastructure(configuration);
        services.AddApplication();
        services.AddPresentation();

        _serviceProvider = services.BuildServiceProvider();
        _viewModelFactory = _serviceProvider.GetRequiredService<IViewModelFactory>();

        var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
        mainWindow.DataContext = _serviceProvider.GetRequiredService<MainWindowViewModel>();
        mainWindow.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        (_viewModelFactory as IDisposable)?.Dispose();
        _serviceProvider?.Dispose();
        base.OnExit(e);
    }
}
