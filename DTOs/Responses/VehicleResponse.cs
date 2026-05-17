namespace GaragePro.DTOs.Responses;

public class VehicleResponse
{
    public string VehiclePlate { get; set; } = string.Empty;
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string? VehicleType { get; set; }
    public int? ManufactureYear { get; set; }
}
