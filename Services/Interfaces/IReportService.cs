using GaragePro.Helpers;

namespace GaragePro.Services.Interfaces;

public interface IReportService
{
    Task<ApiResponse> GetFinancialReportAsync(string type, DateTime? date, int? year, int? month);
    Task<ApiResponse> GetInventoryReportAsync(PagedQuery query);
}
