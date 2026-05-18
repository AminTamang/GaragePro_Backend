using GaragePro.DTOs.Requests;
using GaragePro.Helpers;

namespace GaragePro.Services.Interfaces;

public interface IInvoiceService
{
    Task<ApiResponse> SendInvoiceEmailAsync(int invoiceId, SendInvoiceEmailRequestDto request);
}
