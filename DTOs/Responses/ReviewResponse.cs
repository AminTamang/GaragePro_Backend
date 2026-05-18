namespace GaragePro.DTOs.Responses;

public class ReviewResponse
{
    public int ReviewId { get; set; }
    public int? CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public int? AppointmentId { get; set; }
    public string? VehiclePlate { get; set; }
    public byte Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime ReviewDate { get; set; }
}
