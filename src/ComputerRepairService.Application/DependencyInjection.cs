using ComputerRepairService.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ComputerRepairService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<CustomerService>();
        services.AddScoped<EmployeeService>();
        services.AddScoped<FeedbackService>();
        services.AddScoped<InvoiceService>();
        services.AddScoped<JobPartService>();
        services.AddScoped<JobServiceService>();
        services.AddScoped<JobStatusesService>();
        services.AddScoped<PartCategoryService>();
        services.AddScoped<PartOrderService>();
        services.AddScoped<PartService>();
        services.AddScoped<RepairJobService>();
        services.AddScoped<RoleService>();
        services.AddScoped<ScheduleService>();
        services.AddScoped<ServiceService>();
        services.AddScoped<SupplierService>();
        services.AddScoped<DashboardService>();
        services.AddScoped<RaportService>();

        return services;
    }
}
