using GaragePro.DTOs.Requests;
using GaragePro.DTOs.Responses;

namespace GaragePro.Services.Interfaces;

public interface IPartService
{
    Task<List<PartResponse>> GetAllAsync();
    Task<PartResponse?> GetByIdAsync(int id);
    Task<(bool Success, string Message, PartResponse? Data)> CreateAsync(CreatePartRequest request);
    Task<(bool Success, string Message, PartResponse? Data)> UpdateAsync(int id, CreatePartRequest request);
    Task<(bool Success, string Message)> DeleteAsync(int id);
}
