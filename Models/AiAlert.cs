using System.ComponentModel.DataAnnotations;

namespace GaragePro.Models;

public class AiAlert
{
    public int AiAlertId { get; set; }
    public string? Prediction { get; set; }

    [StringLength(10)]
    public string? Severity { get; set; }

    public DateTime AlertDate { get; set; } = DateTime.UtcNow;
    public int? CustomerId { get; set; }

    [StringLength(20)]
    public string? VehiclePlate { get; set; }

    public Customer? Customer { get; set; }
    public Vehicle? Vehicle { get; set; }
    public ICollection<OrderPartPurchaseApptReviewAiAlert> OrderPartPurchaseApptReviewAiAlerts { get; set; } = new List<OrderPartPurchaseApptReviewAiAlert>();
}
