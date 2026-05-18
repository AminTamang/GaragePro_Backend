using System.ComponentModel.DataAnnotations;

namespace GaragePro.DTOs.Requests;

public class StaffRegisterCustomerWithVehicleRequest
{
    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [Phone]
    [StringLength(20)]
    public string? PhoneNumber { get; set; }

    [StringLength(200)]
    public string? Address { get; set; }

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
