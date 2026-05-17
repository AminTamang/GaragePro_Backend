namespace GaragePro.DTOs.Responses;

public class FinancialReportResponseDto
{
    public string Period { get; set; } = string.Empty;
    public decimal TotalSales { get; set; }
    public int InvoiceCount { get; set; }
    public decimal DiscountTotal { get; set; }
    public int PaidInvoiceCount { get; set; }
    public int UnpaidInvoiceCount { get; set; }
}
