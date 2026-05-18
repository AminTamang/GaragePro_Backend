namespace GaragePro.DTOs.Responses;

public class CustomerReportItemResponse
{
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string? CustomerPhone { get; set; }
    public int OrderCount { get; set; }
    public int InvoiceCount { get; set; }
    public decimal TotalSpent { get; set; }
    public decimal PendingCreditTotal { get; set; }
    public DateTime? LastPurchaseDate { get; set; }
}
