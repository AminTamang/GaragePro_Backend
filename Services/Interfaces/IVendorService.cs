using GaragePro.DTOs.Requests;
using GaragePro.Helpers;

namespace GaragePro.Services.Interfaces;

public interface IVendorService
{
    Task<ApiResponse> GetAllAsync();
    Task<ApiResponse> GetByIdAsync(int id);
    Task<ApiResponse> GetHistoryAsync(int id, PagedQuery query);
    Task<ApiResponse> CreateAsync(CreateVendorRequestDto request);
    Task<ApiResponse> UpdateAsync(int id, UpdateVendorRequestDto request);
    Task<ApiResponse> DeleteAsync(int id);
}
