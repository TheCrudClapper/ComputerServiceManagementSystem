using ComputerRepairService.Presentation.Common;
using ComputerRepairService.Domain.Entities;
using ComputerRepairService.Application.Dtos;
using ComputerRepairService.Application.Services;
using ComputerRepairService.Presentation.ViewModels.Single;

namespace ComputerRepairService.Presentation.ViewModels.Single
{
    public class AddNewPositionViewModel : BaseCreateViewModel<RoleService, RoleDto, Role>
    {
        public string RoleName
        {
            get => Model.RoleName;
            set
            {
                if (Model.RoleName != value)
                {
                    Model.RoleName = value;
                    OnPropertyChanged(() => RoleName);
                }
            }
        }
        public string? RoleDescription
        {
            get => Model.RoleDescription;
            set
            {
                if (Model.RoleDescription != value)
                {
                    Model.RoleDescription = value;
                    OnPropertyChanged(() => RoleDescription);
                }
            }
        }
        public int _numberOfActiveRoles;
        public int NumberOfActiveRoles
        {
            get => _numberOfActiveRoles;
            set
            {
                if (_numberOfActiveRoles != value)
                {
                    _numberOfActiveRoles = value;
                    OnPropertyChanged(() => NumberOfActiveRoles);
                }
            }
        }
        public AddNewPositionViewModel(RoleService service, IViewModelFactory viewModelFactory) : base(service, "Position", viewModelFactory)
        {
            ClearInputsCommand = new BaseCommand(() => ClearInputFields());
            NumberOfActiveRoles = Service.InitializeNumberOfActiveRoles();
        }
        public AddNewPositionViewModel(RoleService service, IViewModelFactory viewModelFactory, int id) : base(service, id, "Position", viewModelFactory)
        {
            ClearInputsCommand = new BaseCommand(() => ClearInputFields());
            NumberOfActiveRoles = Service.InitializeNumberOfActiveRoles();
        }
        public override void ClearInputFields()
        {
            RoleName = "";
            RoleDescription = "";
        }
    }
}
