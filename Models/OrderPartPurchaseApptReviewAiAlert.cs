namespace GaragePro.Models;

public class OrderPartPurchaseApptReviewAiAlert
{
    public int OrderId { get; set; }
    public int PartId { get; set; }
    public int InvoiceId { get; set; }
    public int PurchaseId { get; set; }
    public int AppointmentId { get; set; }
    public int ReviewId { get; set; }
    public int AiAlertId { get; set; }

    public OrderPartPurchaseApptReview? OrderPartPurchaseApptReview { get; set; }
    public AiAlert? AiAlert { get; set; }
    public ICollection<OrderPartPurchaseApptReviewAiAlertNotification> OrderPartPurchaseApptReviewAiAlertNotifications { get; set; } = new List<OrderPartPurchaseApptReviewAiAlertNotification>();
}
