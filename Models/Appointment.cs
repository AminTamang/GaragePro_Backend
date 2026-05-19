using System.ComponentModel.DataAnnotations;

namespace GaragePro.Models;

public class Appointment
{
    public int AppointmentId { get; set; }
    public DateTime ApptDate { get; set; }

    [StringLength(20)]
    public string? ApptStatus { get; set; }

    public string? ApptNotes { get; set; }

    [StringLength(60)]
    public string? ServiceType { get; set; }

    public int? CustomerId { get; set; }

    [StringLength(20)]
    public string? VehiclePlate { get; set; }

    public Customer? Customer { get; set; }
    public Vehicle? Vehicle { get; set; }
    public ICollection<OrderPartPurchaseAppt> OrderPartPurchaseAppts { get; set; } = new List<OrderPartPurchaseAppt>();
}
