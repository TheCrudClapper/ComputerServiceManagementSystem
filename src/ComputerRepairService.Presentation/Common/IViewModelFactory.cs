namespace ComputerRepairService.Presentation.Common;

/// <summary>
/// Creates view models inside their own DI scope so that each workspace gets an isolated
/// unit of work / database context while sharing it among the services of that workspace.
/// </summary>
public interface IViewModelFactory
{
    T Create<T>(params object[] args) where T : class;

    void Release(object viewModel);
}
