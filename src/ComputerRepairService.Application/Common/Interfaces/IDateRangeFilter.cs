namespace ComputerRepairService.Application.Common.Interfaces;

/// <summary>
/// Common inclusive date-range filter used by list/report queries.
/// </summary>
public interface IDateRangeFilter
{
    DateTime? DateCreatedFrom { get; set; }

    DateTime? DateCreatedTo { get; set; }
}
