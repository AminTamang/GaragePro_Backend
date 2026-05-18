using System.ComponentModel.DataAnnotations;

namespace GaragePro.DTOs.Requests;

public class CreateUnavailablePartRequest
{
    [Required]
    public int CustomerId { get; set; }

    [StringLength(20)]
    public string? VehiclePlate { get; set; }

    [Required]
    [StringLength(100)]
    public string PartName { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Description { get; set; }
}
