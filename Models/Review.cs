using System.ComponentModel.DataAnnotations;

namespace GaragePro.Models;

public class Review
{
    public int ReviewId { get; set; }
    public int? CustomerId { get; set; }
    public byte Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime ReviewDate { get; set; } = DateTime.UtcNow;

    public Customer? Customer { get; set; }
    public ICollection<OrderPartPurchaseApptReview> OrderPartPurchaseApptReviews { get; set; } = new List<OrderPartPurchaseApptReview>();
}
