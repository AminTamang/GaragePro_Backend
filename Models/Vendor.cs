using System.ComponentModel.DataAnnotations;

namespace GaragePro.Models;

public class Vendor
{
    public int VendorId { get; set; }

    [Required]
    [StringLength(100)]
    public string VendorName { get; set; } = string.Empty;

    [Phone]
    [StringLength(15)]
    public string? VendorPhone { get; set; }

    [EmailAddress]
    [StringLength(150)]
    public string? VendorEmail { get; set; }

    [StringLength(200)]
    public string? Address { get; set; }

    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
}
