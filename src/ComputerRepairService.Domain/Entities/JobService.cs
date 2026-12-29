using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ComputerRepairService.Domain.Entities;

public partial class JobService
{
    [Key]
    public int Id { get; set; }

    public int JobId { get; set; }

    public int ServiceId { get; set; }

    public decimal Cost { get; set; }

    public bool IsActive { get; set; }

    public DateTime DateCreated { get; set; }

    public DateTime? DateEdited { get; set; }

    public DateTime? DateDeleted { get; set; }

    [ForeignKey("JobId")]
    [InverseProperty("JobServices")]
    public virtual RepairJob Job { get; set; } = null!;

    [ForeignKey("ServiceId")]
    [InverseProperty("JobServices")]
    public virtual Service Service { get; set; } = null!;
}
