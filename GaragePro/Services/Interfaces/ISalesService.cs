using GaragePro.DTOs.Requests;
using GaragePro.DTOs.Responses;

namespace GaragePro.Services.Interfaces;

public interface ISalesService
{
    Task<SaleInvoiceResponse?> GetByOrderIdAsync(int orderId);
    Task<(bool Success, string Message, SaleInvoiceResponse? Data)> CreateAsync(CreateSaleRequest request);
}
