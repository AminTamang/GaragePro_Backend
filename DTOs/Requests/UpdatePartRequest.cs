using System.ComponentModel.DataAnnotations;

namespace GaragePro.DTOs.Requests;

public class UpdatePartRequest
{
    [Required]
    [StringLength(100)]
    public string PartName { get; set; } = string.Empty;

    [StringLength(50)]
    public string? PartSku { get; set; }

    [StringLength(50)]
    public string? PartCategory { get; set; }

    [Range(0.01, double.MaxValue)]
    public decimal PartUnitPrice { get; set; }

    [Range(0, int.MaxValue)]
    public int PartStockQty { get; set; }
}
