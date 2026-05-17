using System.ComponentModel.DataAnnotations;

namespace GaragePro.Models;

public class Order
{
    public int OrderId { get; set; }

    public DateTime OrderDate { get; set; } = DateTime.UtcNow;

    [Required]
    [StringLength(20)]
    public string OrderStatus { get; set; } = "Pending";

    public int CustomerId { get; set; }

    [Required]
    [StringLength(20)]
    public string VehiclePlate { get; set; } = string.Empty;

    public int StaffId { get; set; }
    public int AdminId { get; set; }
    public int VendorId { get; set; }

    public Customer? Customer { get; set; }
    public Vehicle? Vehicle { get; set; }
    public Staff? Staff { get; set; }
    public Admin? Admin { get; set; }
    public Vendor? Vendor { get; set; }
    public ICollection<OrderPart> OrderParts { get; set; } = new List<OrderPart>();
}
