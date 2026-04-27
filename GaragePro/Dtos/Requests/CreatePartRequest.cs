using System.ComponentModel.DataAnnotations;

namespace GaragePro.DTOs.Requests;

public class CreatePartRequest
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(50)]
    public string? Sku { get; set; }

    [StringLength(50)]
    public string? Category { get; set; }

    [StringLength(50)]
    public string? Description { get; set; }

    [Range(0, 99999999.99)]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    public int StockQty { get; set; }
}
