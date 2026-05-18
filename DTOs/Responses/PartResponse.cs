namespace GaragePro.DTOs.Responses;

public class PartResponse
{
    public int PartId { get; set; }
    public string PartName { get; set; } = string.Empty;
    public string? PartSku { get; set; }
    public string? PartCategory { get; set; }
    public decimal PartUnitPrice { get; set; }
    public int PartStockQty { get; set; }
}
