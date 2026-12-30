using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ComputerRepairService.Domain.Entities;

public partial class Invoice
{
    [Key]
    public int Id { get; set; }

    public int JobId { get; set; }

    public DateTime DateOfIssue { get; set; }

    public decimal TotalCost { get; set; }

    [StringLength(50)]
    public string PaymentStatus { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTime DateCreated { get; set; }

    public DateTime? DateEdited { get; set; }

    public DateTime? DateDeleted { get; set; }

    [ForeignKey("JobId")]
    [InverseProperty("Invoices")]
    public virtual RepairJob Job { get; set; } = null!;

    [InverseProperty("Invoice")]
    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
