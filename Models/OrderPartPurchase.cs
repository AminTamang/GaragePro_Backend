namespace GaragePro.Models;

public class OrderPartPurchase
{
    public int OrderId { get; set; }
    public int PartId { get; set; }
    public int InvoiceId { get; set; }
    public int PurchaseId { get; set; }

    public OrderPartInvoice? OrderPartInvoice { get; set; }
    public Purchase? Purchase { get; set; }
    public ICollection<OrderPartPurchaseAppt> OrderPartPurchaseAppts { get; set; } = new List<OrderPartPurchaseAppt>();
}
