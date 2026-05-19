using GaragePro.Data;
using GaragePro.DTOs.Requests;
using GaragePro.DTOs.Responses;
using GaragePro.Models;
using GaragePro.Services.Interfaces;
using GaragePro.Helpers;
using Microsoft.EntityFrameworkCore;

namespace GaragePro.Services.Implementations;

public class AppointmentService : IAppointmentService
{
    private readonly AppDbContext _context;

    public AppointmentService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<AppointmentResponse>> GetAllAsync(int? customerId = null)
    {
        var query = _context.Appointments
            .Include(x => x.Customer)
            .AsQueryable();

        if (customerId.HasValue)
        {
            query = query.Where(x => x.CustomerId == customerId.Value);
        }

        return await query
            .OrderByDescending(x => x.ApptDate)
            .Select(MapAppointmentResponse())
            .ToListAsync();
    }

    public async Task<AppointmentResponse?> GetByIdAsync(int id)
    {
        return await _context.Appointments
            .Include(x => x.Customer)
            .Where(x => x.AppointmentId == id)
            .Select(MapAppointmentResponse())
            .FirstOrDefaultAsync();
    }

    public async Task<(bool Success, string Message, AppointmentResponse? Data)> CreateAsync(CreateAppointmentRequest request)
    {
        var customer = await _context.Customers.FindAsync(request.CustomerId);
        if (customer is null)
        {
            return (false, "Customer not found.", null);
        }

        var vehicle = await _context.Vehicles.FirstOrDefaultAsync(x => x.CustomerId == request.CustomerId && x.VehiclePlate == request.VehiclePlate);
        if (vehicle is null)
        {
            return (false, "Vehicle not found for this customer.", null);
        }

        var appointment = new Appointment
        {
            CustomerId = request.CustomerId,
            VehiclePlate = request.VehiclePlate,
            ApptDate = request.AppointmentDate,
            ApptStatus = string.IsNullOrWhiteSpace(request.Status) ? "Scheduled" : request.Status.Trim(),
            ServiceType = request.ServiceType?.Trim(),
            ApptNotes = request.Notes?.Trim()
        };

        _context.Appointments.Add(appointment);
        await _context.SaveChangesAsync();

        return (true, "Appointment created successfully.", await GetByIdAsync(appointment.AppointmentId));
    }

    public async Task<(bool Success, string Message, AppointmentResponse? Data)> UpdateAsync(int id, UpdateAppointmentRequest request)
    {
        var appointment = await _context.Appointments.FindAsync(id);
        if (appointment is null)
        {
            return (false, "Appointment not found.", null);
        }

        appointment.ApptDate = request.AppointmentDate;
        appointment.ApptStatus = string.IsNullOrWhiteSpace(request.Status) ? appointment.ApptStatus : request.Status.Trim();
        appointment.ApptNotes = request.Notes?.Trim();

        await _context.SaveChangesAsync();

        return (true, "Appointment updated successfully.", await GetByIdAsync(id));
    }

    public async Task<(bool Success, string Message, AppointmentResponse? Data)> PatchAsync(int id, UpdateAppointmentStatusRequest request)
    {
        var appointment = await _context.Appointments.FindAsync(id);
        if (appointment is null)
        {
            return (false, "Appointment not found.", null);
        }

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            appointment.ApptStatus = request.Status.Trim();
        }

        if (request.AppointmentDate.HasValue)
        {
            appointment.ApptDate = request.AppointmentDate.Value;
        }

        if (!string.IsNullOrWhiteSpace(request.ServiceType))
        {
            appointment.ServiceType = request.ServiceType.Trim();
        }

        if (request.Notes is not null)
        {
            appointment.ApptNotes = request.Notes.Trim();
        }

        await _context.SaveChangesAsync();
        return (true, "Appointment updated successfully.", await GetByIdAsync(id));
    }

    private static System.Linq.Expressions.Expression<Func<Appointment, AppointmentResponse>> MapAppointmentResponse()
    {
        return appointment => new AppointmentResponse
        {
            AppointmentId = appointment.AppointmentId,
            CustomerId = appointment.CustomerId,
            CustomerName = appointment.Customer != null ? appointment.Customer.CustomerName : string.Empty,
            VehiclePlate = appointment.VehiclePlate,
            AppointmentDate = appointment.ApptDate,
            Status = appointment.ApptStatus,
            ServiceType = appointment.ServiceType,
            Notes = appointment.ApptNotes
        };
    }
}
