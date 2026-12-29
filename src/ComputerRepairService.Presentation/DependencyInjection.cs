using ComputerRepairService.Presentation.Common;
using ComputerRepairService.Presentation.ViewModels;
using ComputerRepairService.Presentation.Views;
using Microsoft.Extensions.DependencyInjection;

namespace ComputerRepairService.Presentation;

public static class DependencyInjection
{
    public static IServiceCollection AddPresentation(this IServiceCollection services)
    {
        services.AddSingleton<IViewModelFactory, ViewModelFactory>();

        services.AddTransient<MainWindowViewModel>();
        services.AddTransient<MainWindow>();

        var viewModelTypes = typeof(WorkspaceViewModel).Assembly.GetTypes()
            .Where(type => type.IsClass && !type.IsAbstract && typeof(WorkspaceViewModel).IsAssignableFrom(type));

        foreach (var viewModelType in viewModelTypes)
        {
            services.AddTransient(viewModelType);
        }

        return services;
    }
}
