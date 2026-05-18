namespace GaragePro.DTOs.Responses;

public class CustomerHistoryResponse
{
    public CustomerSummaryResponse Customer { get; set; } = new();
    public List<CustomerOrderSummaryResponse> Orders { get; set; } = new();
    public List<CustomerInvoiceSummaryResponse> Invoices { get; set; } = new();
    public List<AppointmentResponse> Appointments { get; set; } = new();
    public List<ReviewResponse> Reviews { get; set; } = new();
}
