using GaragePro.DTOs.Requests;
using GaragePro.DTOs.Responses;
using GaragePro.Helpers;

namespace GaragePro.Services.Interfaces;

public interface ISalesService
{
    Task<(bool Success, string Message, SaleResponse? Data)> CreateSaleAsync(CreateSaleRequest request, string? staffEmail);
    Task<PagedResult<SaleListItemResponse>> GetSalesHistoryAsync(PagedQuery query);
}
