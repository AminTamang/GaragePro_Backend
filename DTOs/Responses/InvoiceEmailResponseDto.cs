namespace GaragePro.DTOs.Responses;

public class InvoiceEmailResponseDto
{
    public int InvoiceId { get; set; }
    public bool InvoiceEmailed { get; set; }
    public string DeliveryMode { get; set; } = string.Empty;
    public string RecipientEmail { get; set; } = string.Empty;
}
