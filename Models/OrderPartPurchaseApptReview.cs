namespace GaragePro.Models;

public class OrderPartPurchaseApptReview
{
    public int OrderId { get; set; }
    public int PartId { get; set; }
    public int InvoiceId { get; set; }
    public int PurchaseId { get; set; }
    public int AppointmentId { get; set; }
    public int ReviewId { get; set; }

    public OrderPartPurchaseAppt? OrderPartPurchaseAppt { get; set; }
    public Review? Review { get; set; }
    public ICollection<OrderPartPurchaseApptReviewAiAlert> OrderPartPurchaseApptReviewAiAlerts { get; set; } = new List<OrderPartPurchaseApptReviewAiAlert>();
}
