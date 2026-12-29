using ComputerRepairService.Application.Services;
using ComputerRepairService.Presentation.Common;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;

namespace ComputerRepairService.Presentation.ViewModels.Single;

public class BaseCreateViewModel<ServiceType, DtoType, ModelType>
    : BaseServiceViewModel<ServiceType, DtoType, ModelType>, IDataErrorInfo
    where ServiceType : BaseService<DtoType, ModelType>
    where DtoType : class
    where ModelType : class, new()
{
    private ModelType _Model;

    public BaseCreateViewModel(
        ServiceType service,
        string displayName,
        IViewModelFactory viewModelFactory)
        : base(service, displayName, viewModelFactory)
    {
        _Model = Service.CreateModel();
        SaveCommand = new BaseCommand(Save);
        CancelCommand = new BaseCommand(Cancel);
        ClearInputsCommand = new BaseCommand(ClearInputFields);
    }

    public BaseCreateViewModel(
        ServiceType service,
        int id,
        string displayName,
        IViewModelFactory viewModelFactory)
        : base(service, displayName, viewModelFactory)
    {
        _Model = Service.GetModel(id);
        SaveCommand = new BaseCommand(Save);
        CancelCommand = new BaseCommand(Cancel);
        ClearInputsCommand = new BaseCommand(ClearInputFields);
    }

    public ModelType Model
    {
        get => _Model;
        set
        {
            if (_Model != value)
            {
                _Model = value;
                OnPropertyChanged(() => Model);
            }
        }
    }

    public ICommand SaveCommand { get; set; }
    public ICommand CancelCommand { get; set; }
    public ICommand ClearInputsCommand { get; set; }

    public string Error => string.Empty;

    public string this[string columnName] => Service.ValidateProperty(columnName, Model);

    public virtual void Save()
    {
        var errors = Service.ValidateAll(Model);

        if (errors.Count > 0)
        {
            MessageBox.Show(string.Join(Environment.NewLine, errors), "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            Service.AddOrUpdateModel(Model);
            OnRequestClose();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error on save: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    public void Cancel() => OnRequestClose();

    public virtual void ClearInputFields() { }
}
