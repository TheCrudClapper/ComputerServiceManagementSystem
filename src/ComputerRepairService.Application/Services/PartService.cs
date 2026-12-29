using ComputerRepairService.Domain.Entities;
using ComputerRepairService.Application.Common.Interfaces;
using ComputerRepairService.Application.Dtos;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;

namespace ComputerRepairService.Application.Services
{
    public class PartService : BaseService<PartDto, Part>
    {
        public PartService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
        public decimal? PartPriceFrom { get; set; }
        public decimal? PartPriceTo { get; set; }
        public bool HasDescription { get; set; }
        public override void AddOrUpdateModel(Part model)
        {
            if (model.Id == default)
            {
                Repository<Part>().Add(model);
                UnitOfWork.SaveChanges();
            }
            else
            {
                UpdateModel(model);
            }
        }

        public override void DeleteModel(PartDto model)
        {
            Part part = Set<Part>().First(item => item.Id == model.Id);
            part.IsActive = false;
            part.DateEdited = DateTime.Now;
            part.DateDeleted = DateTime.Now;
            UnitOfWork.SaveChanges();
        }

        public override Part GetModel(int id)
        {
            return Set<Part>().First(item => item.Id == id);
        }

        public override List<PartDto> GetModels()
        {
            IQueryable<Part> parts = Set<Part>().Include(item => item.PartCategory).Where(item => item.IsActive);
            if (!string.IsNullOrEmpty(SearchInput))
            {
                switch (SearchProperty)
                {
                    case nameof(Part.PartName):
                        parts = parts.Where(item => item.PartName.Contains(SearchInput));
                        break;
                    case nameof(Part.PartCategory.CategoryName):
                        parts = parts.Where(item => item.PartCategory.CategoryName != null && item.PartCategory.CategoryName.Contains(SearchInput));
                        break;
                    case nameof(Part.PartDescription):
                        parts = parts.Where(item => item.PartDescription != null && item.PartDescription.Contains(SearchInput));
                        break;
                }
            }
            if (HasDescription)
            {
                parts = parts.Where(item => !string.IsNullOrEmpty(item.PartDescription));
            }
            if (PartPriceFrom != null)
            {
                parts = parts.Where(item => item.UnitPrice >= PartPriceFrom);
            }
            if (PartPriceTo != null)
            {
                parts = parts.Where(item => item.UnitPrice <= PartPriceTo);
            }
            IQueryable<PartDto> partDtos = parts.Select(item => new PartDto()
            {
                Id = item.Id,
                DateCreated = item.DateCreated,
                DateEdited = item.DateEdited,
                PartCategory = item.PartCategory.CategoryName,
                PartName = item.PartName,
                PartDescription = item.PartDescription,
                QuantityInStock = item.QuantityInStock,
                UnitPrice = item.UnitPrice,
                IsActive = item.IsActive,
            });
            switch (OrderProperty)
            {
                case nameof(Part.PartCategory):
                    partDtos = OrderAscending ? partDtos.OrderBy(item => item.PartCategory) : partDtos.OrderByDescending(item => item.PartCategory);
                    break;
                case nameof(Part.PartName):
                    partDtos = OrderAscending ? partDtos.OrderBy(item => item.PartName) : partDtos.OrderByDescending(item => item.PartName);
                    break;
                case nameof(Part.UnitPrice):
                    partDtos = OrderAscending ? partDtos.OrderBy(item => item.UnitPrice) : partDtos.OrderByDescending(item => item.UnitPrice);
                    break;
            }
            return partDtos.ToList();
        }

        public override Part CreateModel()
        {
            return new Part()
            {
                IsActive = true,
                DateCreated = DateTime.Now,
            };
        }

        public override void UpdateModel(Part model)
        {
            model.DateEdited = DateTime.Now;
            Repository<Part>().Update(model);
            UnitOfWork.SaveChanges();
        }
        public ObservableCollection<ComboBoxDto> InitializePartCategoriesComboBox()
        {
            IQueryable<PartCategory> partCategories = Set<PartCategory>().Where(item => item.IsActive);
            IQueryable<ComboBoxDto> comboboxDto = partCategories.Select(item => new ComboBoxDto()
            {
                Id = item.Id,
                Title = item.CategoryName,
            });
            return new ObservableCollection<ComboBoxDto>(comboboxDto);
        }
        public int InitializeNumberOfActiveParts()
        {
            return Set<Part>().Where(item => item.IsActive).Count();
        }

        public override List<SearchComboBoxDto> GetSearchComboBoxDtos()
        {
            return new List<SearchComboBoxDto>()
            {
                new SearchComboBoxDto()
                {
                    PropertyTitle = nameof(Part.PartName),
                    DisplayName = "Part Name"
                },
                new SearchComboBoxDto()
                {
                    PropertyTitle = nameof(Part.PartCategory.CategoryName),
                    DisplayName = "Part Category"
                },
                new SearchComboBoxDto()
                {
                    PropertyTitle = nameof(Part.PartDescription),
                    DisplayName = "Part Description"
                }
            };
        }

        public override List<SearchComboBoxDto> GetOrderByComboBoxDtos()
        {
            return new List<SearchComboBoxDto>
            {
                new SearchComboBoxDto()
                {
                    PropertyTitle = nameof(Part.PartName),
                    DisplayName = "Part Name",
                },
                 new SearchComboBoxDto()
                {
                    PropertyTitle = nameof(Part.PartCategory),
                    DisplayName = "Category",
                },
                  new SearchComboBoxDto()
                {
                    PropertyTitle = nameof(Part.UnitPrice),
                    DisplayName = "Unit Price",
                },
            };
        }
        public override string ValidateProperty(string columnName, Part model)
        {
            if (columnName == nameof(Part.PartName))
            {
                if (string.IsNullOrEmpty(model.PartName))
                {
                    return "Part name is required";
                }
            }
            if (columnName == nameof(Part.UnitPrice))
            {
                if (model.UnitPrice <= 0)
                {
                    return "Price can't be 0 or negative";
                }
            }
            if (columnName == nameof(Part.QuantityInStock))
            {
                if (model.QuantityInStock <= 0)
                {
                    return "Quantity can't be 0 or negative";
                }
            }
            if (columnName == nameof(Part.PartCategoryId))
            {
                if (model.PartCategoryId <= 0)
                {
                    return "Part category is required";
                }
            }
            return string.Empty;
        }
    }
}

