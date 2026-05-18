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
