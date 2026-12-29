using ComputerRepairService.Application.Services;
using ComputerRepairService.Presentation.Common;

namespace ComputerRepairService.Presentation.ViewModels;

public abstract class BaseServiceViewModel<ServiceType, DtoType, ModelType> : WorkspaceViewModel
    where ServiceType : BaseService<DtoType, ModelType>
    where DtoType : class
    where ModelType : class, new()
{
    protected BaseServiceViewModel(
        ServiceType service,
        string displayName,
        IViewModelFactory viewModelFactory)
        : base(displayName, viewModelFactory)
    {
        Service = service;
    }

    public ServiceType Service { get; }
}
