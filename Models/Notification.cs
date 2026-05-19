using System.ComponentModel.DataAnnotations;

namespace GaragePro.Models;

public class Notification
{
    public int NotificationId { get; set; }

    [Required]
    [StringLength(50)]
    public string NotifType { get; set; } = string.Empty;

    public string NotifMessage { get; set; } = string.Empty;
    public bool NotifSent { get; set; }
    public bool IsRead { get; set; }
    public DateTime? AcknowledgedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int? CustomerId { get; set; }
    public int? PartId { get; set; }
    public int? InvoiceId { get; set; }

    public ICollection<OrderPartPurchaseApptReviewAiAlertNotification> OrderPartPurchaseApptReviewAiAlertNotifications { get; set; } = new List<OrderPartPurchaseApptReviewAiAlertNotification>();
}
