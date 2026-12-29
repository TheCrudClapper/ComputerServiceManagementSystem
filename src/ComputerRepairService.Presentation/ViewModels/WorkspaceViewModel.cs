using ComputerRepairService.Presentation.Common;
using System.Windows.Input;

namespace ComputerRepairService.Presentation.ViewModels;

/// <summary>
/// Base for every tab/workspace shown in the main window.
/// </summary>
public class WorkspaceViewModel : BaseViewModel
{
    private readonly IViewModelFactory _viewModelFactory;
    private BaseCommand? _closeCommand;

    public WorkspaceViewModel(string displayName, IViewModelFactory viewModelFactory)
    {
        DisplayName = displayName;
        _viewModelFactory = viewModelFactory;
    }

    public string DisplayName { get; }

    protected IViewModelFactory ViewModelFactory => _viewModelFactory;

    public ICommand CloseCommand => _closeCommand ??= new BaseCommand(OnRequestClose);

    public event EventHandler? RequestClose;

    public void OnRequestClose() => RequestClose?.Invoke(this, EventArgs.Empty);

    public void ReleaseScope() => _viewModelFactory.Release(this);
}
