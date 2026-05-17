namespace GaragePro.Models;

public class OrderPartPurchaseAppt
{
    public int OrderId { get; set; }
    public int PartId { get; set; }
    public int InvoiceId { get; set; }
    public int PurchaseId { get; set; }
    public int AppointmentId { get; set; }

    public OrderPartPurchase? OrderPartPurchase { get; set; }
    public Appointment? Appointment { get; set; }
    public ICollection<OrderPartPurchaseApptReview> OrderPartPurchaseApptReviews { get; set; } = new List<OrderPartPurchaseApptReview>();
}
