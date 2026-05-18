namespace GaragePro.Services.Interfaces;

public interface IAppointmentService
{
    Task<AppointmentResult>       BookAsync(int customerId, BookAppointmentDto dto);
    Task<List<AppointmentResult>> GetByCustomerAsync(int customerId);
    Task<bool>                    CancelAsync(int customerId, int appointmentId);
}

public class BookAppointmentDto
{
    public DateTime ApptDate { get; set; }
    public string? ApptNotes { get; set; }
    public string? VehiclePlate { get; set; }
}
public record AppointmentResult(int AppointmentId, DateTime ApptDate, string ApptStatus, string? ApptNotes, string? VehiclePlate);
