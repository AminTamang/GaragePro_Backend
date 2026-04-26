using GaragePro.DTOs.Requests;
using GaragePro.DTOs.Responses;

namespace GaragePro.Services.Interfaces;

public interface IPurchaseService
{
    Task<List<PurchaseResponse>> GetAllAsync();
    Task<PurchaseResponse?> GetByIdAsync(int id);
    Task<(bool Success, string Message, PurchaseResponse? Data)> CreateAsync(CreatePurchaseRequest request);
}
