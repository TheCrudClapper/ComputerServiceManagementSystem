using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ComputerRepairService.Domain.Entities;

public partial class JobStatus
{
    [Key]
    public int Id { get; set; }

    [StringLength(100)]
    public string StatusName { get; set; } = null!;

    [StringLength(255)]
    public string? StatusDescription { get; set; }

    public bool IsActive { get; set; }

    public DateTime DateCreated { get; set; }

    public DateTime? DateEdited { get; set; }

    public DateTime? DateDeleted { get; set; }

    [InverseProperty("JobStatusNavigation")]
    public virtual ICollection<RepairJob> RepairJobs { get; set; } = new List<RepairJob>();
}
