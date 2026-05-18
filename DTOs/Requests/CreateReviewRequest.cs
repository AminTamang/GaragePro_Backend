using System.ComponentModel.DataAnnotations;

namespace GaragePro.DTOs.Requests;

public class CreateReviewRequest
{
    [Required]
    public int CustomerId { get; set; }

    public int? AppointmentId { get; set; }

    [StringLength(20)]
    public string? VehiclePlate { get; set; }

    [Range(1, 5)]
    public byte Rating { get; set; }

    [StringLength(500)]
    public string? Comment { get; set; }
}
