using GaragePro.Data;
using GaragePro.DTOs.Requests;
using GaragePro.DTOs.Responses;
using GaragePro.Helpers;
using GaragePro.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Net.Mail;

namespace GaragePro.Services.Implementations;

public class InvoiceService : IInvoiceService
{
    private readonly AppDbContext _context;
    private readonly IEmailService _emailService;

    public InvoiceService(AppDbContext context, IEmailService emailService)
    {
        _context = context;
        _emailService = emailService;
    }

    public async Task<InvoiceDetailResponse?> GetByIdAsync(int invoiceId)
    {
        var invoice = await _context.Invoices
            .Include(x => x.Customer)
            .Include(x => x.Staff)
            .Include(x => x.OrderPartInvoices)
            .ThenInclude(x => x.OrderPart!)
            .ThenInclude(x => x.Part)
            .Include(x => x.OrderPartInvoices)
            .ThenInclude(x => x.OrderPart!)
            .ThenInclude(x => x.Order)
            .FirstOrDefaultAsync(x => x.InvoiceId == invoiceId);

        if (invoice is null) return null;

        var firstOrderPart = invoice.OrderPartInvoices.FirstOrDefault()?.OrderPart;

        return new InvoiceDetailResponse
        {
            InvoiceId = invoice.InvoiceId,
            InvoiceDate = invoice.InvoiceDate,
            InvoiceTotal = invoice.InvoiceTotal,
            DiscountPct = invoice.DiscountPct,
            IsPaid = invoice.IsPaid,
            InvoiceEmailed = invoice.InvoiceEmailed,
            DueDate = invoice.DueDate,
            CustomerId = invoice.CustomerId,
            CustomerName = invoice.Customer?.CustomerName ?? string.Empty,
            CustomerEmail = invoice.Customer?.CustomerEmail ?? string.Empty,
            StaffName = invoice.Staff?.StaffName ?? string.Empty,
            OrderId = invoice.OrderPartInvoices.Select(x => x.OrderId).FirstOrDefault(),
            VehiclePlate = firstOrderPart?.Order?.VehiclePlate ?? string.Empty,
            Items = invoice.OrderPartInvoices
                .Where(x => x.OrderPart != null)
                .Select(x => new InvoiceLineItemResponse
                {
                    PartId = x.PartId,
                    PartName = x.OrderPart!.Part?.PartName ?? string.Empty,
                    Quantity = x.OrderPart.QtyOrdered,
                    UnitPrice = x.OrderPart.QtyOrdered > 0
                        ? x.OrderPart.LineTotal / x.OrderPart.QtyOrdered
                        : 0,
                    LineTotal = x.OrderPart.LineTotal
                })
                .ToList()
        };
    }

    public async Task<PagedResult<SaleListItemResponse>> GetInvoicesAsync(PagedQuery query)
    {
        var page = query.SafePage;
        var pageSize = query.SafePageSize;

        var source = _context.Invoices
            .Include(x => x.Customer)
            .Include(x => x.Staff)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLowerInvariant();
            source = source.Where(x =>
                x.InvoiceId.ToString().Contains(term) ||
                (x.Customer != null && x.Customer.CustomerName.ToLower().Contains(term)));
        }

        source = query.SortAscending
            ? source.OrderBy(x => x.InvoiceDate)
            : source.OrderByDescending(x => x.InvoiceDate);

        var totalCount = await source.CountAsync();
        var items = await source
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new SaleListItemResponse
            {
                InvoiceId = x.InvoiceId,
                CustomerId = x.CustomerId ?? 0,
                CustomerName = x.Customer != null ? x.Customer.CustomerName : string.Empty,
                StaffName = x.Staff != null ? x.Staff.StaffName : string.Empty,
                FinalTotal = x.InvoiceTotal,
                DiscountPct = x.DiscountPct,
                IsPaid = x.IsPaid,
                InvoiceDate = x.InvoiceDate
            })
            .ToListAsync();

        return new PagedResult<SaleListItemResponse>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<ApiResponse> SendInvoiceEmailAsync(int invoiceId, SendInvoiceEmailRequestDto request)
    {
        var invoice = await _context.Invoices
            .Include(x => x.Customer)
            .FirstOrDefaultAsync(x => x.InvoiceId == invoiceId);

        if (invoice is null)
        {
            return ApiResponse.Fail("Invoice not found.");
        }

        if (invoice.Customer is null || string.IsNullOrWhiteSpace(invoice.Customer.CustomerEmail))
        {
            return ApiResponse.Fail("Customer email was not found for this invoice.");
        }

        var fullMessage =
            $"{request.Message}{Environment.NewLine}{Environment.NewLine}" +
            $"Invoice ID: {invoice.InvoiceId}{Environment.NewLine}" +
            $"Invoice Date: {invoice.InvoiceDate:yyyy-MM-dd}{Environment.NewLine}" +
            $"Invoice Total: {invoice.InvoiceTotal}{Environment.NewLine}" +
            $"Paid: {(invoice.IsPaid ? "Yes" : "No")}";

        try
        {
            await _emailService.SendEmailAsync(invoice.Customer.CustomerEmail, request.Subject, fullMessage);
        }
        catch (SmtpException)
        {
            return ApiResponse.Fail("Failed to send email. Check Gmail SMTP settings, app password, and recipient email format.");
        }
        catch (FormatException)
        {
            return ApiResponse.Fail("Failed to send email because one of the email addresses is not in a valid format.");
        }
        catch (InvalidOperationException ex)
        {
            return ApiResponse.Fail(ex.Message);
        }

        invoice.InvoiceEmailed = true;
        await _context.SaveChangesAsync();

        return ApiResponse.Ok("Invoice email processed successfully.", new InvoiceEmailResponseDto
        {
            InvoiceId = invoice.InvoiceId,
            InvoiceEmailed = invoice.InvoiceEmailed,
            DeliveryMode = "SMTP",
            RecipientEmail = invoice.Customer.CustomerEmail
        });
    }
}
