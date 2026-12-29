using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;

namespace ComputerRepairService.Presentation.Common;

public sealed class ViewModelFactory : IViewModelFactory, IDisposable
{
    private readonly IServiceProvider _rootProvider;
    private readonly ConditionalWeakTable<object, IServiceScope> _scopes = new();

    public ViewModelFactory(IServiceProvider rootProvider) => _rootProvider = rootProvider;

    public T Create<T>(params object[] args) where T : class
    {
        var scope = _rootProvider.CreateScope();
        try
        {
            var viewModel = ActivatorUtilities.CreateInstance<T>(scope.ServiceProvider, args);
            _scopes.Add(viewModel, scope);
            return viewModel;
        }
        catch
        {
            scope.Dispose();
            throw;
        }
    }

    public void Release(object viewModel)
    {
        if (_scopes.TryGetValue(viewModel, out var scope))
        {
            _scopes.Remove(viewModel);
            scope.Dispose();
        }
    }

    public void Dispose()
    {
        foreach (var entry in _scopes)
        {
            entry.Value.Dispose();
        }
    }
}
