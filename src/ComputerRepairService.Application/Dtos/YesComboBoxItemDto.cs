using ComputerRepairService.Domain.Enums;

namespace ComputerRepairService.Application.Dtos
{
    public class YesComboBoxItemDto
    {
        public YesNoEnum SelectedOption { get; set; }
        public string OptionName { get; set; } = default!;
    }
}
