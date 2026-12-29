using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ComputerRepairService.Domain.Entities;

public partial class PartOrder
{
    [Key]
    public int Id { get; set; }

    public int SupplierId { get; set; }

    public int PartId { get; set; }

    public int QuantityOrdered { get; set; }

    public DateTime OrderDate { get; set; }

    public DateOnly? DeliveryDate { get; set; }

    public bool IsActive { get; set; }

    public DateTime DateCreated { get; set; }

    public DateTime? DateEdited { get; set; }

    public DateTime? DateDeleted { get; set; }

    [ForeignKey("PartId")]
    [InverseProperty("PartOrders")]
    public virtual Part Part { get; set; } = null!;

    [ForeignKey("SupplierId")]
    [InverseProperty("PartOrders")]
    public virtual Supplier Supplier { get; set; } = null!;
}
