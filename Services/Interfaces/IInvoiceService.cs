using GaragePro.DTOs.Requests;
using GaragePro.DTOs.Responses;
using GaragePro.Helpers;

namespace GaragePro.Services.Interfaces;

public interface IInvoiceService
{
    Task<ApiResponse> SendInvoiceEmailAsync(int invoiceId, SendInvoiceEmailRequestDto request);
    Task<InvoiceDetailResponse?> GetByIdAsync(int invoiceId);
    Task<PagedResult<SaleListItemResponse>> GetInvoicesAsync(PagedQuery query);
}
