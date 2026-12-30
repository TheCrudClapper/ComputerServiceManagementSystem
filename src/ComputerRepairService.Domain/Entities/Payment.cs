using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ComputerRepairService.Domain.Entities;

public partial class Payment
{
    [Key]
    public int Id { get; set; }

    public int InvoiceId { get; set; }

    public DateOnly PaymentDate { get; set; }

    [StringLength(10)]
    public string Currency { get; set; } = null!;

    public int PaymentMethod { get; set; }

    public decimal Amount { get; set; }

    public bool IsActive { get; set; }

    public DateTime DateCreated { get; set; }

    public DateTime? DateEdited { get; set; }

    public DateTime? DateDeleted { get; set; }

    [ForeignKey("InvoiceId")]
    [InverseProperty("Payments")]
    public virtual Invoice Invoice { get; set; } = null!;

    [ForeignKey("PaymentMethod")]
    [InverseProperty("Payments")]
    public virtual PaymentMethod PaymentMethodNavigation { get; set; } = null!;
}
