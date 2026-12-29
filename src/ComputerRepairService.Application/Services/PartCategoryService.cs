using Microsoft.EntityFrameworkCore;
using ComputerRepairService.Domain.Entities;
using ComputerRepairService.Application.Common.Interfaces;
using ComputerRepairService.Application.Dtos;
namespace ComputerRepairService.Application.Services
{
    public class PartCategoryService : BaseService<PartCategoryDto, PartCategory>
    {
        public PartCategoryService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
        public bool HasDescription { get; set; }
        public DateTime? DateCreatedFrom { get; set; }
        public DateTime? DateCreatedTo { get; set; }

        public override void AddOrUpdateModel(PartCategory model)
        {
            if (model.Id == default)
            {
                Repository<PartCategory>().Add(model);
                UnitOfWork.SaveChanges();
            }
            else
            {
                UpdateModel(model);
            }
        }

        public override void DeleteModel(PartCategoryDto model)
        {
            PartCategory partCategory = Set<PartCategory>().First(item => item.Id == model.Id);
            partCategory.IsActive = false;
            partCategory.DateEdited = DateTime.Now;
            partCategory.DateDeleted = DateTime.Now;
            UnitOfWork.SaveChanges();
        }

        public override PartCategory GetModel(int id)
        {
            return Set<PartCategory>().First(item => item.Id == id);
        }

        public override List<PartCategoryDto> GetModels()
        {
            IQueryable<PartCategory> partCategories = Set<PartCategory>().Where(item => item.IsActive);
            if (!string.IsNullOrEmpty(SearchInput))
            {
                var search = SearchInput;
                var id = int.TryParse(search, out var parsedId) ? parsedId : (int?)null;
                switch (SearchProperty)
                {
                    case nameof(PartCategory.CategoryName):
                        partCategories = partCategories.Where(item => item.CategoryName.Contains(search));
                        break;
                    case nameof(PartCategory.CategoryDescription):
                        partCategories = partCategories.Where(item => item.CategoryDescription != null && item.CategoryDescription.Contains(search));
                        break;
                    case nameof(PartCategory.Id):
                        partCategories = partCategories.Where(item => id.HasValue && item.Id == id.Value);
                        break;
                }
            }
            if (HasDescription)
            {
                partCategories = partCategories.Where(item => !string.IsNullOrEmpty(item.CategoryDescription));
            }
            if (DateCreatedFrom != null)
            {
                partCategories = partCategories.Where(item => item.DateCreated >= DateCreatedFrom);
            }
            if (DateCreatedTo != null)
            {
                var endOfDay = DateCreatedTo.Value.Date.AddDays(1).AddTicks(-1);
                partCategories = partCategories.Where(item => item.DateCreated <= endOfDay);
            }
            IQueryable<PartCategoryDto> partCategoryDtos = partCategories.Select(item => new PartCategoryDto()
            {
                Id = item.Id,
                CategoryDescription = item.CategoryDescription,
                CategoryName = item.CategoryName,
                DateCreated = item.DateCreated,
                DateEdited = item.DateEdited,
            });
            switch (OrderProperty)
            {
                case nameof(PartCategory.CategoryName):
                    partCategoryDtos = OrderAscending ? partCategoryDtos.OrderBy(item => item.CategoryName) : partCategoryDtos.OrderByDescending(item => item.CategoryName);
                    break;
                case nameof(PartCategory.DateCreated):
                    partCategoryDtos = OrderAscending ? partCategoryDtos.OrderBy(item => item.DateCreated) : partCategoryDtos.OrderByDescending(item => item.DateCreated);
                    break;
                case nameof(PartCategory.CategoryDescription):
                    partCategoryDtos = OrderAscending ? partCategoryDtos.OrderBy(item => item.CategoryDescription) : partCategoryDtos.OrderByDescending(item => item.CategoryDescription);
                    break;
            }
            return partCategoryDtos.ToList();
        }

        public override PartCategory CreateModel()
        {
            return new PartCategory()
            {
                IsActive = true,
                DateCreated = DateTime.Now,
            };
        }

        public override void UpdateModel(PartCategory model)
        {
            model.DateEdited = DateTime.Now;
            Repository<PartCategory>().Update(model);
            UnitOfWork.SaveChanges();
        }
        public int InitializeNumberOfActivePartCategories()
        {
            return Set<PartCategory>().Where(item => item.IsActive).Count();
        }

        public override List<SearchComboBoxDto> GetSearchComboBoxDtos()
        {
            return new List<SearchComboBoxDto>()
            {
                new SearchComboBoxDto()
                {
                    PropertyTitle = nameof(PartCategory.CategoryName),
                    DisplayName = "Category Name"
                },
                new SearchComboBoxDto()
                {
                    PropertyTitle = nameof(PartCategory.CategoryDescription),
                    DisplayName = "Description"
                },
                 new SearchComboBoxDto()
                {
                    PropertyTitle = nameof(PartCategory.Id),
                    DisplayName = "Category ID"
                },
            };
        }

        public override List<SearchComboBoxDto> GetOrderByComboBoxDtos()
        {
            return new List<SearchComboBoxDto>()
            {
                new SearchComboBoxDto()
                {
                    PropertyTitle = nameof(PartCategory.CategoryName),
                    DisplayName = "Category Name"
                },
                new SearchComboBoxDto()
                {
                    PropertyTitle = nameof(PartCategory.DateCreated),
                    DisplayName = "Date Created"
                },
                new SearchComboBoxDto()
                {
                    PropertyTitle = nameof(PartCategory.CategoryDescription),
                    DisplayName = "Description"
                },
            };
        }
        public override string ValidateProperty(string columnName, PartCategory model)
        {
            if (columnName == nameof(PartCategory.CategoryName))
            {
                if (string.IsNullOrWhiteSpace(model.CategoryName))
                {
                    return "Category Name is required";
                }
                if (model.CategoryName.Length < 3)
                {
                    return "Category Name must be at least 3 chars long";
                }
                if (model.CategoryName.All(char.IsDigit))
                {
                    return "Category Name can't be number";
                }
            }
            return string.Empty;
        }
    }
}
