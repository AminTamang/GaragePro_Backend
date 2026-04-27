namespace GaragePro.DTOs.Responses;

public class PartResponse
{
    public int PartId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Sku { get; set; }
    public string? Category { get; set; }
    public decimal Price { get; set; }
    public int StockQty { get; set; }
}
