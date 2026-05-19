namespace GaragePro.DTOs.Responses;

public class StockMovementResponse
{
    public int StockMovementId { get; set; }
    public int PartId { get; set; }
    public string PartName { get; set; } = string.Empty;
    public string MovementType { get; set; } = string.Empty;
    public int QuantityChange { get; set; }
    public int QuantityAfter { get; set; }
    public int? ReferenceId { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
}
