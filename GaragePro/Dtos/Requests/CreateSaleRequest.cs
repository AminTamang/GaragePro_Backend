using System.ComponentModel.DataAnnotations;

namespace GaragePro.DTOs.Requests;

public class CreateSaleRequest
{
    [Range(1, int.MaxValue)]
    public int CustomerId { get; set; }

    [Required]
    [StringLength(20)]
    public string VehiclePlate { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int StaffId { get; set; }

    public bool IsPaid { get; set; }
    public DateTime? DueDate { get; set; }

    [MinLength(1)]
    public List<CreateSaleItemRequest> Items { get; set; } = new();
}

public class CreateSaleItemRequest
{
    [Range(1, int.MaxValue)]
    public int PartId { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
}
