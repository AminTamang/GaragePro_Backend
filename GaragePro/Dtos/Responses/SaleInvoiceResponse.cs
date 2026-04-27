namespace GaragePro.DTOs.Responses;

public class SaleInvoiceResponse
{
    public int InvoiceId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string VehiclePlate { get; set; } = string.Empty;
    public int StaffId { get; set; }
    public string StaffName { get; set; } = string.Empty;
    public DateTime InvoiceDate { get; set; }
    public decimal Subtotal { get; set; }
    public decimal DiscountPct { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal InvoiceTotal { get; set; }
    public bool IsPaid { get; set; }
    public DateTime? DueDate { get; set; }
    public List<SaleInvoiceItemResponse> Items { get; set; } = new();
}

public class SaleInvoiceItemResponse
{
    public int PartId { get; set; }
    public string PartName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}
