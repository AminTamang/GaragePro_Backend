namespace GaragePro.DTOs.Responses;

public class AppointmentResponse
{
    public int AppointmentId { get; set; }
    public int? CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string? VehiclePlate { get; set; }
    public DateTime AppointmentDate { get; set; }
    public string? Status { get; set; }
    public string? ServiceType { get; set; }
    public string? Notes { get; set; }
}
