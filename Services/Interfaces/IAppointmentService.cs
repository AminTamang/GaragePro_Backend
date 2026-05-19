using GaragePro.DTOs.Requests;
using GaragePro.DTOs.Responses;

namespace GaragePro.Services.Interfaces;

public interface IAppointmentService
{
    Task<List<AppointmentResponse>> GetAllAsync(int? customerId = null);
    Task<AppointmentResponse?> GetByIdAsync(int id);
    Task<(bool Success, string Message, AppointmentResponse? Data)> CreateAsync(CreateAppointmentRequest request);
    Task<(bool Success, string Message, AppointmentResponse? Data)> UpdateAsync(int id, UpdateAppointmentRequest request);
    Task<(bool Success, string Message, AppointmentResponse? Data)> PatchAsync(int id, UpdateAppointmentStatusRequest request);
}
