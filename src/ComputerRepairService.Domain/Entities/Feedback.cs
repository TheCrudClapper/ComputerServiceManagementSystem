using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ComputerRepairService.Domain.Entities;

public partial class Feedback
{
    [Key]
    public int Id { get; set; }

    public int JobId { get; set; }

    [StringLength(255)]
    public string FeedbackText { get; set; } = null!;

    public double Rating { get; set; }

    public bool IsActive { get; set; }

    public DateTime DateCreated { get; set; }

    public DateTime? DateEdited { get; set; }

    public DateTime? DateDeleted { get; set; }

    [ForeignKey("JobId")]
    [InverseProperty("Feedbacks")]
    public virtual RepairJob Job { get; set; } = null!;
}
