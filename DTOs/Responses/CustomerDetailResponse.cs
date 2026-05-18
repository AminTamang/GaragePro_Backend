namespace GaragePro.DTOs.Responses;

public class CustomerDetailResponse
{
    public CustomerSummaryResponse Customer { get; set; } = new();
    public List<VehicleResponse> Vehicles { get; set; } = new();
    public List<CustomerInvoiceSummaryResponse> Invoices { get; set; } = new();
    public List<CustomerOrderSummaryResponse> Orders { get; set; } = new();
    public List<AppointmentResponse> Appointments { get; set; } = new();
    public List<ReviewResponse> Reviews { get; set; } = new();
    public List<UnavailablePartRequestResponse> UnavailablePartRequests { get; set; } = new();
}

public class CustomerInvoiceSummaryResponse
{
    public int InvoiceId { get; set; }
    public DateTime InvoiceDate { get; set; }
    public decimal InvoiceTotal { get; set; }
    public decimal DiscountPct { get; set; }
    public bool IsPaid { get; set; }
    public DateTime? DueDate { get; set; }
    public bool InvoiceEmailed { get; set; }
}

public class CustomerOrderSummaryResponse
{
    public int OrderId { get; set; }
    public DateTime OrderDate { get; set; }
    public string OrderStatus { get; set; } = string.Empty;
    public string VehiclePlate { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public int TotalItems { get; set; }
}
