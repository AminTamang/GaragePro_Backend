using GaragePro.Data;
using GaragePro.DTOs.Responses;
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

    public async Task<List<HighSpenderReportResponse>> GetHighSpendersAsync()
    {
        return await _context.Invoices
            .Where(x => x.CustomerId != null)
            .GroupBy(x => new
            {
                CustomerId = x.CustomerId!.Value,
                CustomerName = x.Customer != null ? x.Customer.CustomerName : string.Empty
            })
            .Select(group => new HighSpenderReportResponse
            {
                CustomerId = group.Key.CustomerId,
                CustomerName = group.Key.CustomerName,
                TotalSpent = group.Sum(x => x.InvoiceTotal),
                InvoiceCount = group.Count()
            })
            .OrderByDescending(x => x.TotalSpent)
            .ToListAsync();
    }

    public async Task<List<RegularCustomerReportResponse>> GetRegularCustomersAsync()
    {
        return await _context.Orders
            .GroupBy(x => new
            {
                x.CustomerId,
                CustomerName = x.Customer != null ? x.Customer.CustomerName : string.Empty
            })
            .Select(group => new RegularCustomerReportResponse
            {
                CustomerId = group.Key.CustomerId,
                CustomerName = group.Key.CustomerName,
                OrderCount = group.Count()
            })
            .OrderByDescending(x => x.OrderCount)
            .ToListAsync();
    }

    public async Task<List<PendingCreditReportResponse>> GetPendingCreditsAsync()
    {
        return await _context.Invoices
            .Where(x => !x.IsPaid && x.CustomerId != null)
            .OrderByDescending(x => x.InvoiceDate)
            .Select(x => new PendingCreditReportResponse
            {
                InvoiceId = x.InvoiceId,
                CustomerId = x.CustomerId ?? 0,
                CustomerName = x.Customer != null ? x.Customer.CustomerName : string.Empty,
                InvoiceTotal = x.InvoiceTotal,
                DiscountPct = x.DiscountPct,
                InvoiceDate = x.InvoiceDate,
                DueDate = x.DueDate
            })
            .ToListAsync();
    }
}
