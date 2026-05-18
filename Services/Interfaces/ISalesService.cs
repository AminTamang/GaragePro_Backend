using GaragePro.DTOs.Requests;
using GaragePro.DTOs.Responses;

namespace GaragePro.Services.Interfaces;

public interface ISalesService
{
    Task<(bool Success, string Message, SaleResponse? Data)> CreateSaleAsync(CreateSaleRequest request, string? staffEmail);
}
