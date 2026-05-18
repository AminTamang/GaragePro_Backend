using System.ComponentModel.DataAnnotations;

namespace GaragePro.Models;

public class UnavailablePartRequest
{
    public int UnavailablePartRequestId { get; set; }

    public int CustomerId { get; set; }

    [StringLength(20)]
    public string? VehiclePlate { get; set; }

    [Required]
    [StringLength(100)]
    public string PartName { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Description { get; set; }

    [Required]
    [StringLength(30)]
    public string Status { get; set; } = "Pending";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Customer? Customer { get; set; }
    public Vehicle? Vehicle { get; set; }
}
