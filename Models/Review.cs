using System.ComponentModel.DataAnnotations;

namespace GaragePro.Models;

public class Review
{
    public int ReviewId { get; set; }
    public byte Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime ReviewDate { get; set; } = DateTime.UtcNow;
    public int? CustomerId { get; set; }
    public int? AppointmentId { get; set; }

    [StringLength(20)]
    public string? VehiclePlate { get; set; }

    public Customer? Customer { get; set; }
    public Appointment? Appointment { get; set; }
    public Vehicle? Vehicle { get; set; }
    public ICollection<OrderPartPurchaseApptReview> OrderPartPurchaseApptReviews { get; set; } = new List<OrderPartPurchaseApptReview>();
}
