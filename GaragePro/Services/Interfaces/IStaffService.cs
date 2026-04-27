using GaragePro.DTOs.Requests;
using GaragePro.DTOs.Responses;

namespace GaragePro.Services.Interfaces;

public interface IStaffService
{
    Task<List<StaffResponse>> GetAllAsync();
    Task<StaffResponse?> GetByIdAsync(int id);
    Task<(bool Success, string Message, StaffResponse? Data)> CreateAsync(CreateStaffRequest request);
    Task<(bool Success, string Message, StaffResponse? Data)> UpdateAsync(int id, UpdateStaffRequest request);
    Task<(bool Success, string Message)> DeleteAsync(int id);
}
