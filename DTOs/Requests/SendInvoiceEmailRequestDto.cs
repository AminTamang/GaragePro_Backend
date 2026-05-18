using System.ComponentModel.DataAnnotations;

namespace GaragePro.DTOs.Requests;

public class SendInvoiceEmailRequestDto
{
    [Required]
    [StringLength(100)]
    public string Subject { get; set; } = "GaragePro Invoice";

    [Required]
    [StringLength(1000)]
    public string Message { get; set; } = "Please find your invoice details.";
}
