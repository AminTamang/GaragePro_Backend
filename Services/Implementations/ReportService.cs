using GaragePro.Data;
using GaragePro.DTOs.Responses;
using GaragePro.Helpers;
using GaragePro.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GaragePro.Services.Implementations;

public class ReportService : IReportService
{
    private readonly AppDbContext _context;

    public ReportService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ApiResponse> GetFinancialReportAsync(string type, DateTime? date, int? year, int? month)
    {
        if (string.IsNullOrWhiteSpace(type))
        {
            return ApiResponse.Fail("Report type is required.");
        }

        var reportType = type.Trim().ToLowerInvariant();
        var invoices = _context.Invoices.AsQueryable();
        string period;

        if (reportType == "daily")
        {
            if (!date.HasValue)
            {
                return ApiResponse.Fail("Date is required for daily reports.");
            }

            var selectedDate = date.Value.Date;
            invoices = invoices.Where(x => x.InvoiceDate.Date == selectedDate);
            period = selectedDate.ToString("yyyy-MM-dd");
        }
        else if (reportType == "monthly")
        {
            if (!year.HasValue || !month.HasValue)
            {
                return ApiResponse.Fail("Year and month are required for monthly reports.");
            }

            invoices = invoices.Where(x => x.InvoiceDate.Year == year.Value && x.InvoiceDate.Month == month.Value);
            period = $"{year.Value}-{month.Value:D2}";
        }
        else if (reportType == "yearly")
        {
            if (!year.HasValue)
            {
                return ApiResponse.Fail("Year is required for yearly reports.");
            }

            invoices = invoices.Where(x => x.InvoiceDate.Year == year.Value);
            period = year.Value.ToString();
        }
        else
        {
            return ApiResponse.Fail("Report type must be daily, monthly, or yearly.");
        }

        var report = await invoices
            .GroupBy(x => 1)
            .Select(group => new FinancialReportResponseDto
            {
                Period = period,
                TotalSales = group.Sum(x => x.InvoiceTotal),
                InvoiceCount = group.Count(),
                DiscountTotal = group.Sum(x => x.InvoiceTotal * x.DiscountPct / 100m),
                PaidInvoiceCount = group.Count(x => x.IsPaid),
                UnpaidInvoiceCount = group.Count(x => !x.IsPaid)
            })
            .FirstOrDefaultAsync() ?? new FinancialReportResponseDto
            {
                Period = period,
                TotalSales = 0,
                InvoiceCount = 0,
                DiscountTotal = 0,
                PaidInvoiceCount = 0,
                UnpaidInvoiceCount = 0
            };

        return ApiResponse.Ok("Financial report generated successfully.", report);
    }
}
