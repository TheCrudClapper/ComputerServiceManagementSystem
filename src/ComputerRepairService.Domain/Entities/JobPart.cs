using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ComputerRepairService.Domain.Entities;

public partial class JobPart
{
    [Key]
    public int Id { get; set; }

    public int JobId { get; set; }

    public int PartId { get; set; }

    public int QuantityUsed { get; set; }

    public decimal? Cost { get; set; }

    public bool IsActive { get; set; }

    public DateTime DateCreated { get; set; }

    public DateTime? DateEdited { get; set; }

    public DateTime? DateDeleted { get; set; }

    [ForeignKey("JobId")]
    [InverseProperty("JobParts")]
    public virtual RepairJob Job { get; set; } = null!;

    [ForeignKey("PartId")]
    [InverseProperty("JobParts")]
    public virtual Part Part { get; set; } = null!;
}
