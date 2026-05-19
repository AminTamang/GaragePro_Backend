using System.ComponentModel.DataAnnotations;

namespace GaragePro.Models;

public class StockMovement
{
    public int StockMovementId { get; set; }

    public int PartId { get; set; }

    [Required]
    [StringLength(30)]
    public string MovementType { get; set; } = string.Empty;

    public int QuantityChange { get; set; }
    public int QuantityAfter { get; set; }
    public int? ReferenceId { get; set; }

    [StringLength(500)]
    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Part? Part { get; set; }
}
