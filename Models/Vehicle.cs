using System.ComponentModel.DataAnnotations;

namespace GaragePro.Models;

public class Vehicle
{
    [Key]
    [Required]
    [StringLength(20)]
    public string VehiclePlate { get; set; } = string.Empty;

    [Required]
    public int CustomerId { get; set; }

    [Required]
    [StringLength(50)]
    public string VehicleMake { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string VehicleModel { get; set; } = string.Empty;

    [StringLength(50)]
    public string? VehicleType { get; set; }

    public short? VehicleYear { get; set; }

    public Customer? Customer { get; set; }
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public ICollection<AiAlert> AiAlerts { get; set; } = new List<AiAlert>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    public ICollection<UnavailablePartRequest> UnavailablePartRequests { get; set; } = new List<UnavailablePartRequest>();
}
