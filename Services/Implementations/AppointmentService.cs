using GaragePro.Data;
using GaragePro.Models;
using GaragePro.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GaragePro.Services.Implementations;

public class AppointmentService : IAppointmentService
{
    private readonly AppDbContext _db;
    public AppointmentService(AppDbContext db) => _db = db;

    public async Task<AppointmentResult> BookAsync(int customerId, BookAppointmentDto dto)
    {
        var exists = await _db.Customers.AnyAsync(c => c.CustomerId == customerId);
        if (!exists) throw new KeyNotFoundException($"Customer {customerId} not found.");

        var appt = new Appointment
        {
            CustomerId   = customerId,
            ApptDate     = dto.ApptDate,
            ApptStatus   = "Scheduled",
            ApptNotes    = dto.ApptNotes,
            VehiclePlate = dto.VehiclePlate,
        };

        _db.Appointments.Add(appt);
        await _db.SaveChangesAsync();
        return Map(appt);
    }

    public async Task<List<AppointmentResult>> GetByCustomerAsync(int customerId)
    {
        var list = await _db.Appointments
            .Where(a => a.CustomerId == customerId)
            .OrderByDescending(a => a.ApptDate)
            .ToListAsync();

        return list.Select(Map).ToList();
    }

    public async Task<bool> CancelAsync(int customerId, int appointmentId)
    {
        var appt = await _db.Appointments
            .FirstOrDefaultAsync(a => a.AppointmentId == appointmentId && a.CustomerId == customerId);

        if (appt is null || appt.ApptStatus != "Scheduled") return false;

        appt.ApptStatus = "Cancelled";
        await _db.SaveChangesAsync();
        return true;
    }

    private static AppointmentResult Map(Appointment a) =>
        new(a.AppointmentId, a.ApptDate, a.ApptStatus ?? "Scheduled", a.ApptNotes, a.VehiclePlate);
}
