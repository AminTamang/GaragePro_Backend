using System.ComponentModel.DataAnnotations;

namespace GaragePro.Models;

public class Part
{
    public int PartId { get; set; }

    [Required]
    [StringLength(100)]
    public string PartName { get; set; } = string.Empty;

    [StringLength(50)]
    public string? PartSku { get; set; }

    [StringLength(50)]
    public string? PartCategory { get; set; }

    public decimal PartUnitPrice { get; set; }

    public int PartStockQty { get; set; }

    public ICollection<OrderPart> OrderParts { get; set; } = new List<OrderPart>();
    public ICollection<OrderPartInvoice> OrderPartInvoices { get; set; } = new List<OrderPartInvoice>();
    public ICollection<OrderPartPurchase> OrderPartPurchases { get; set; } = new List<OrderPartPurchase>();
}
