namespace GaragePro.DTOs.Responses;

public class InvoiceDetailResponse
{
    public int InvoiceId { get; set; }
    public DateTime InvoiceDate { get; set; }
    public decimal InvoiceTotal { get; set; }
    public decimal DiscountPct { get; set; }
    public bool IsPaid { get; set; }
    public bool InvoiceEmailed { get; set; }
    public DateTime? DueDate { get; set; }
    public int? CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string StaffName { get; set; } = string.Empty;
    public int? OrderId { get; set; }
    public string VehiclePlate { get; set; } = string.Empty;
    public List<InvoiceLineItemResponse> Items { get; set; } = new();
}

public class InvoiceLineItemResponse
{
    public int PartId { get; set; }
    public string PartName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}
