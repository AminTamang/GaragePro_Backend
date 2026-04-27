using GaragePro.DTOs.Responses;

namespace GaragePro.Services.Interfaces;

public interface IReportService
{
    Task<List<HighSpenderReportResponse>> GetHighSpendersAsync();
    Task<List<RegularCustomerReportResponse>> GetRegularCustomersAsync();
    Task<List<PendingCreditReportResponse>> GetPendingCreditsAsync();
}
