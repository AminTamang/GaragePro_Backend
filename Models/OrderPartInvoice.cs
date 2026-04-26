namespace GaragePro.Models;

public class OrderPartInvoice
{
    public int OrderId { get; set; }
    public int PartId { get; set; }
    public int InvoiceId { get; set; }

    public OrderPart? OrderPart { get; set; }
    public Invoice? Invoice { get; set; }
    public ICollection<OrderPartPurchase> OrderPartPurchases { get; set; } = new List<OrderPartPurchase>();
}
