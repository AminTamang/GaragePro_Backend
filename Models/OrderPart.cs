namespace GaragePro.Models;

public class OrderPart
{
    public int OrderId { get; set; }
    public int PartId { get; set; }
    public int QtyOrdered { get; set; }
    public decimal LineTotal { get; set; }

    public Order? Order { get; set; }
    public Part? Part { get; set; }
    public ICollection<OrderPartInvoice> OrderPartInvoices { get; set; } = new List<OrderPartInvoice>();
}
