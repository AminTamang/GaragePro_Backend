namespace GaragePro.DTOs.Responses;

public class CustomerSearchResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public List<VehicleResponse> Vehicles { get; set; } = new();
}
