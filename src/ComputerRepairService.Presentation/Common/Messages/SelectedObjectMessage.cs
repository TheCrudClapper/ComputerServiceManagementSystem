namespace ComputerRepairService.Presentation.Common.Messages;

public class SelectedObjectMessage<SelectedObjectType>
{
    public SelectedObjectMessage(object? whoRequestedToSelect, SelectedObjectType selectedObject)
    {
        WhoRequestedToSelect = whoRequestedToSelect;
        SelectedObject = selectedObject;
    }

    public object? WhoRequestedToSelect { get; }

    public SelectedObjectType SelectedObject { get; }
}
