namespace GaragePro.DTOs.Responses;

public class SaleListItemResponse
{
    public int OrderId { get; set; }
    public int InvoiceId { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string VehiclePlate { get; set; } = string.Empty;
    public string StaffName { get; set; } = string.Empty;
    public decimal FinalTotal { get; set; }
    public decimal DiscountPct { get; set; }
    public bool IsPaid { get; set; }
    public DateTime InvoiceDate { get; set; }
}
