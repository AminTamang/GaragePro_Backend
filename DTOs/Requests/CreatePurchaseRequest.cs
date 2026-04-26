using System.ComponentModel.DataAnnotations;

namespace GaragePro.DTOs.Requests;

public class CreatePurchaseRequest
{
    [Required]
    public int VendorId { get; set; }

    [StringLength(200)]
    public string? Notes { get; set; }

    [Required]
    [MinLength(1)]
    public List<CreatePurchaseItemRequest> Items { get; set; } = new();
}

public class CreatePurchaseItemRequest
{
    [Required]
    public int PartId { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    [Range(0.01, double.MaxValue)]
    public decimal UnitCost { get; set; }
}
