using System.ComponentModel.DataAnnotations;

namespace GaragePro.DTOs.Requests;

public class CreateSaleRequest
{
    [Required]
    public int CustomerId { get; set; }

    [Required]
    [StringLength(20)]
    public string VehiclePlate { get; set; } = string.Empty;

    public int? StaffId { get; set; }
    public int? VendorId { get; set; }

    [MinLength(1)]
    [Required]
    public List<CreateSaleItemRequest> Items { get; set; } = new();
}

public class CreateSaleItemRequest
{
    [Required]
    public int PartId { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
}
