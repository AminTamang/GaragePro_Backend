using System.ComponentModel.DataAnnotations;

namespace GaragePro.Models;

public class Invoice
{
    public int InvoiceId { get; set; }

    public DateTime InvoiceDate { get; set; } = DateTime.UtcNow;
    public decimal InvoiceTotal { get; set; }
    public bool InvoiceEmailed { get; set; }
    public decimal DiscountPct { get; set; }
    public bool IsPaid { get; set; }
    public DateTime? DueDate { get; set; }

    public int? CustomerId { get; set; }
    public int? StaffId { get; set; }

    public Customer? Customer { get; set; }
    public Staff? Staff { get; set; }
    public ICollection<OrderPartInvoice> OrderPartInvoices { get; set; } = new List<OrderPartInvoice>();
}
