namespace GaragePro.DTOs.Responses;

public class PurchaseResponse
{
    public int Id { get; set; }
    public int VendorId { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public DateTime PurchaseDate { get; set; }
    public decimal PurchaseTotal { get; set; }
    public string? Notes { get; set; }
    public List<PurchaseItemResponse> Items { get; set; } = new();
}

public class PurchaseItemResponse
{
    public int PartId { get; set; }
    public string PartName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitCost { get; set; }
    public decimal LineTotal { get; set; }
}
