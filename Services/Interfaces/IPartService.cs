using GaragePro.DTOs.Requests;
using GaragePro.DTOs.Responses;
using GaragePro.Helpers;

namespace GaragePro.Services.Interfaces;

public interface IPartService
{
    Task<PagedResult<PartResponse>> GetPagedAsync(PagedQuery query);
    Task<List<PartResponse>> GetAllAsync();
    Task<PartResponse?> GetByIdAsync(int id);
    Task<(bool Success, string Message, PartResponse? Data)> CreateAsync(CreatePartRequest request);
    Task<(bool Success, string Message, PartResponse? Data)> UpdateAsync(int id, UpdatePartRequest request);
    Task<(bool Success, string Message)> DeleteAsync(int id);
}
