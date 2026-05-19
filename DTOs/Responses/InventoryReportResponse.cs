namespace GaragePro.DTOs.Responses;

public class InventoryReportResponse
{
    public int TotalParts { get; set; }
    public int LowStockCount { get; set; }
    public int OutOfStockCount { get; set; }
    public decimal TotalInventoryValue { get; set; }
    public List<InventoryPartSummary> Parts { get; set; } = new();
}

public class InventoryPartSummary
{
    public int PartId { get; set; }
    public string PartName { get; set; } = string.Empty;
    public string? PartSku { get; set; }
    public string? PartCategory { get; set; }
    public int StockQty { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal StockValue { get; set; }
    public string StockStatus { get; set; } = string.Empty;
}
