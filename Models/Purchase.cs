namespace GaragePro.Models;

public class Purchase
{
    public int PurchaseId { get; set; }
    public DateTime PurchaseDate { get; set; } = DateTime.UtcNow;
    public decimal PurchaseTotal { get; set; }
    public int? VendorId { get; set; }

    public Vendor? Vendor { get; set; }
    public ICollection<OrderPartPurchase> OrderPartPurchases { get; set; } = new List<OrderPartPurchase>();
}
