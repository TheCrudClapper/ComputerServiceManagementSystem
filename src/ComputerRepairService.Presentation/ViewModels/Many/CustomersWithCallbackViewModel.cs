using CommunityToolkit.Mvvm.Messaging;
using ComputerRepairService.Application.Dtos;
using ComputerRepairService.Application.Services;
using ComputerRepairService.Presentation.Common;
using ComputerRepairService.Presentation.Common.Messages;

namespace ComputerRepairService.Presentation.ViewModels.Many;

public class CustomersWithCallbackViewModel : CustomersViewModel
{
    public CustomersWithCallbackViewModel(
        CustomerService service,
        IViewModelFactory viewModelFactory,
        object whoRequestedToSelect)
        : base(service, viewModelFactory)
    {
        WhoRequestedToSelect = whoRequestedToSelect;
    }

    public object WhoRequestedToSelect { get; }

    protected override void HandleSelect()
    {
        if (SelectedModel is null)
        {
            return;
        }

        WeakReferenceMessenger.Default.Send(new SelectedObjectMessage<CustomerDto>(WhoRequestedToSelect, SelectedModel));
        OnRequestClose();
    }
}
