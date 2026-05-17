namespace GaragePro.Models;

public class OrderPartPurchaseApptReviewAiAlertNotification
{
    public int OrderId { get; set; }
    public int PartId { get; set; }
    public int InvoiceId { get; set; }
    public int PurchaseId { get; set; }
    public int AppointmentId { get; set; }
    public int ReviewId { get; set; }
    public int AiAlertId { get; set; }
    public int NotificationId { get; set; }

    public OrderPartPurchaseApptReviewAiAlert? OrderPartPurchaseApptReviewAiAlert { get; set; }
    public Notification? Notification { get; set; }
}
