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

            var selectedDate = DateTime.SpecifyKind(date.Value.Date, DateTimeKind.Utc);
            var nextDate = selectedDate.AddDays(1);
            invoices = invoices.Where(x => x.InvoiceDate >= selectedDate && x.InvoiceDate < nextDate);
            period = selectedDate.ToString("yyyy-MM-dd");
        }
        else if (reportType == "monthly")
        {
            if (!year.HasValue || !month.HasValue)
            {
                return ApiResponse.Fail("Year and month are required for monthly reports.");
            }

            var startMonth = new DateTime(year.Value, month.Value, 1, 0, 0, 0, DateTimeKind.Utc);
            var nextMonth = startMonth.AddMonths(1);
            invoices = invoices.Where(x => x.InvoiceDate >= startMonth && x.InvoiceDate < nextMonth);
            period = $"{year.Value}-{month.Value:D2}";
        }
        else if (reportType == "yearly")
        {
            if (!year.HasValue)
            {
                return ApiResponse.Fail("Year is required for yearly reports.");
            }

            var startYear = new DateTime(year.Value, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var nextYear = startYear.AddYears(1);
            invoices = invoices.Where(x => x.InvoiceDate >= startYear && x.InvoiceDate < nextYear);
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

    public async Task<ApiResponse> GetInventoryReportAsync(PagedQuery query)
    {
        const int lowStockThreshold = 10;
        var page = query.SafePage;
        var pageSize = query.SafePageSize;

        var partsQuery = _context.Parts.AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLowerInvariant();
            partsQuery = partsQuery.Where(x =>
                x.PartName.ToLower().Contains(term) ||
                (x.PartSku != null && x.PartSku.ToLower().Contains(term)) ||
                (x.PartCategory != null && x.PartCategory.ToLower().Contains(term)));
        }

        var allParts = await partsQuery.ToListAsync();
        var summaries = allParts
            .Select(part => new InventoryPartSummary
            {
                PartId = part.PartId,
                PartName = part.PartName,
                PartSku = part.PartSku,
                PartCategory = part.PartCategory,
                StockQty = part.PartStockQty,
                UnitPrice = part.PartUnitPrice,
                StockValue = part.PartUnitPrice * part.PartStockQty,
                StockStatus = part.PartStockQty <= 0 ? "Out of Stock"
                    : part.PartStockQty < lowStockThreshold ? "Low Stock"
                    : "In Stock"
            })
            .OrderBy(x => x.StockQty)
            .ToList();

        var report = new InventoryReportResponse
        {
            TotalParts = summaries.Count,
            LowStockCount = summaries.Count(x => x.StockStatus == "Low Stock"),
            OutOfStockCount = summaries.Count(x => x.StockStatus == "Out of Stock"),
            TotalInventoryValue = summaries.Sum(x => x.StockValue),
            Parts = summaries
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList()
        };

        return ApiResponse.Ok("Inventory report generated successfully.", new
        {
            report.TotalParts,
            report.LowStockCount,
            report.OutOfStockCount,
            report.TotalInventoryValue,
            Items = report.Parts,
            Page = page,
            PageSize = pageSize,
            TotalCount = summaries.Count,
            TotalPages = pageSize > 0 ? (int)Math.Ceiling(summaries.Count / (double)pageSize) : 0
        });
    }
}
