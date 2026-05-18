using System.ComponentModel.DataAnnotations;

namespace GaragePro.DTOs.Requests;

public class UpdateAppointmentRequest
{
    [Required]
    public DateTime AppointmentDate { get; set; }

    [StringLength(20)]
    public string? Status { get; set; }

    [StringLength(500)]
    public string? Notes { get; set; }
}
