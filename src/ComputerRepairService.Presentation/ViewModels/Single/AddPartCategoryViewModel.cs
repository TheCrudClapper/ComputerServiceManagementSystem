using ComputerRepairService.Presentation.Common;
using ComputerRepairService.Domain.Entities;
using ComputerRepairService.Application.Dtos;
using ComputerRepairService.Application.Services;
using ComputerRepairService.Presentation.ViewModels.Single;

namespace ComputerRepairService.Presentation.ViewModels.Single
{
    public class AddPartCategoryViewModel : BaseCreateViewModel<PartCategoryService, PartCategoryDto, PartCategory>
    {
        public string CategoryName
        {
            get => Model.CategoryName;
            set
            {
                if (Model.CategoryName != value)
                {
                    Model.CategoryName = value;
                    OnPropertyChanged(() => CategoryName);
                }
            }
        }
        public string? CategoryDescription
        {
            get => Model.CategoryDescription;
            set
            {
                if (Model.CategoryDescription != value)
                {
                    Model.CategoryDescription = value;
                    OnPropertyChanged(() => CategoryDescription);
                }
            }
        }
        private int _numberOfActiveCategories;
        public int NumberOfActiveCategories
        {
            get => _numberOfActiveCategories;
            set
            {
                if (_numberOfActiveCategories != value)
                {
                    _numberOfActiveCategories = value;
                    OnPropertyChanged(() => NumberOfActiveCategories);
                }
            }
        }

        public AddPartCategoryViewModel(PartCategoryService service, IViewModelFactory viewModelFactory) : base(service, "New Category", viewModelFactory)
        {
            ClearInputsCommand = new BaseCommand(() => ClearInputFields());
            NumberOfActiveCategories = Service.InitializeNumberOfActivePartCategories();
        }
        public AddPartCategoryViewModel(PartCategoryService service, IViewModelFactory viewModelFactory, int id) : base(service, id, "Category", viewModelFactory)
        {
            ClearInputsCommand = new BaseCommand(() => ClearInputFields());
            NumberOfActiveCategories = Service.InitializeNumberOfActivePartCategories();
        }
        public override void ClearInputFields()
        {
            CategoryDescription = String.Empty;
            CategoryName = String.Empty;
        }
    }
}
