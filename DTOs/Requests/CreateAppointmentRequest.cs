using System.ComponentModel.DataAnnotations;

namespace GaragePro.DTOs.Requests;

public class CreateAppointmentRequest
{
    [Required]
    public int CustomerId { get; set; }

    [Required]
    [StringLength(20)]
    public string VehiclePlate { get; set; } = string.Empty;

    [Required]
    public DateTime AppointmentDate { get; set; }

    [StringLength(60)]
    public string? ServiceType { get; set; }

    [StringLength(20)]
    public string? Status { get; set; }

    [StringLength(500)]
    public string? Notes { get; set; }
}
