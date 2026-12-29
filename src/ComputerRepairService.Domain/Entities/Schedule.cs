using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ComputerRepairService.Domain.Entities;

public partial class Schedule
{
    [Key]
    public int Id { get; set; }

    public int EmployeeId { get; set; }

    public int JobId { get; set; }

    public DateTime DateAssigned { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public bool IsActive { get; set; }

    public DateTime DateCreated { get; set; }

    public DateTime? DateEdited { get; set; }

    public DateTime? DateDeleted { get; set; }

    [ForeignKey("EmployeeId")]
    [InverseProperty("Schedules")]
    public virtual Employee Employee { get; set; } = null!;

    [ForeignKey("JobId")]
    [InverseProperty("Schedules")]
    public virtual RepairJob Job { get; set; } = null!;
}
