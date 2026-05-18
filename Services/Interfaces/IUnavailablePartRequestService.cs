using GaragePro.DTOs.Requests;
using GaragePro.DTOs.Responses;

namespace GaragePro.Services.Interfaces;

public interface IUnavailablePartRequestService
{
    Task<List<UnavailablePartRequestResponse>> GetAllAsync(int? customerId = null);
    Task<(bool Success, string Message, UnavailablePartRequestResponse? Data)> CreateAsync(CreateUnavailablePartRequest request);
}
