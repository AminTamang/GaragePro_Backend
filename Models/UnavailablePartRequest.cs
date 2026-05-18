using System.ComponentModel.DataAnnotations;

namespace GaragePro.Models;

public class UnavailablePartRequest
{
    public int RequestId { get; set; }

    public int CustomerId { get; set; }

    [Required]
    [StringLength(100)]
    public string PartName { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime RequestDate { get; set; } = DateTime.UtcNow;

    [StringLength(20)]
    public string Status { get; set; } = "Pending";   // Pending | Available | Rejected

    public Customer? Customer { get; set; }
}
