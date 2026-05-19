namespace GaragePro.DTOs.Responses;

public class NotificationResponse
{
    public int Id { get; set; }
    public string NotificationType { get; set; } = string.Empty;
    public string RecipientRole { get; set; } = string.Empty;
    public int? CustomerId { get; set; }
    public int? PartId { get; set; }
    public int? InvoiceId { get; set; }
    public string Message { get; set; } = string.Empty;
    public bool IsSent { get; set; }
    public bool IsRead { get; set; }
    public DateTime? AcknowledgedAt { get; set; }
    public DateTime CreatedAt { get; set; }
}
