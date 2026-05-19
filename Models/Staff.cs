using System.ComponentModel.DataAnnotations;

namespace GaragePro.Models;

public class Staff
{
    public int StaffId { get; set; }

    [Required]
    [StringLength(100)]
    public string StaffName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string StaffEmail { get; set; } = string.Empty;

    [Phone]
    [StringLength(15)]
    public string? StaffPhone { get; set; }

    [Required]
    [StringLength(20)]
    public string StaffRole { get; set; } = "Staff";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsActive { get; set; } = true;

    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
}
