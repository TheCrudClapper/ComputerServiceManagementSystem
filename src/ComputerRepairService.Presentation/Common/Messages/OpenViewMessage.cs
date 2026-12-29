using ComputerRepairService.Presentation.ViewModels;

namespace ComputerRepairService.Presentation.Common.Messages;

public class OpenViewMessage
{
    public object? Sender { get; init; }

    public required WorkspaceViewModel ViewModelToBeOpened { get; init; }
}
