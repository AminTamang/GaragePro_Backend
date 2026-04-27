namespace GaragePro.DTOs.Responses;

public class PurchaseHistoryResponse
{
    public int OrderId { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal InvoiceTotal { get; set; }
    public decimal DiscountPct { get; set; }
    public List<PurchaseHistoryItemResponse> Items { get; set; } = new();
}

public class PurchaseHistoryItemResponse
{
    public int PartId { get; set; }
    public string PartName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal LineTotal { get; set; }
}

public class ServiceHistoryResponse
{
    public int AppointmentId { get; set; }
    public DateTime AppointmentDate { get; set; }
    public string? AppointmentStatus { get; set; }
    public string? AppointmentNotes { get; set; }
    public string? VehiclePlate { get; set; }
    public List<ServiceReviewResponse> Reviews { get; set; } = new();
}

public class ServiceReviewResponse
{
    public int ReviewId { get; set; }
    public byte Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime ReviewDate { get; set; }
}
