using System.ComponentModel.DataAnnotations;

namespace GaragePro.DTOs.Requests;

public class AddVehicleRequest
{
    [Required]
    [StringLength(20)]
    public string VehiclePlate { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Make { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Model { get; set; } = string.Empty;

    [StringLength(50)]
    public string? VehicleType { get; set; }

    public int? ManufactureYear { get; set; }
}
