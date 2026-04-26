using GaragePro.Data;
using GaragePro.DTOs.Responses;
using GaragePro.Models;
using GaragePro.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GaragePro.Services.Implementations;

public class NotificationService : INotificationService
{
    private readonly AppDbContext _context;
    private readonly IEmailService _emailService;

    public NotificationService(AppDbContext context, IEmailService emailService)
    {
        _context = context;
        _emailService = emailService;
    }

    public async Task<List<NotificationResponse>> GetAllAsync()
    {
        return await _context.Notifications
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new NotificationResponse
            {
                Id = x.NotificationId,
                NotificationType = x.NotifType,
                RecipientRole = x.CustomerId.HasValue ? "Customer" : "Admin",
                CustomerId = x.CustomerId,
                PartId = x.PartId,
                InvoiceId = x.InvoiceId,
                Message = x.NotifMessage,
                IsSent = x.NotifSent,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<(bool Success, string Message, int CreatedCount)> CheckLowStockAsync()
    {
        var lowStockParts = await _context.Parts
            .Where(x => x.PartStockQty < 10)
            .ToListAsync();

        var createdCount = 0;

        foreach (var part in lowStockParts)
        {
            var notificationExists = await _context.Notifications.AnyAsync(x =>
                x.NotifType == "LowStock" &&
                x.PartId == part.PartId &&
                !x.NotifSent);

            if (notificationExists)
            {
                continue;
            }

            _context.Notifications.Add(new Notification
            {
                NotifType = "LowStock",
                PartId = part.PartId,
                NotifMessage = $"Part '{part.PartName}' is low in stock. Remaining quantity: {part.PartStockQty}.",
                NotifSent = false
            });

            createdCount++;
        }

        await _context.SaveChangesAsync();

        return (true, "Low stock check completed.", createdCount);
    }

    public async Task<(bool Success, string Message, int SentCount)> SendOverdueCreditRemindersAsync()
    {
        var overdueDate = DateTime.UtcNow.AddMonths(-1);

        var overdueInvoices = await _context.Invoices
            .Include(x => x.Customer)
            .Where(x => !x.IsPaid && x.DueDate.HasValue && x.DueDate.Value < overdueDate)
            .ToListAsync();

        var sentCount = 0;

        foreach (var invoice in overdueInvoices)
        {
            if (invoice.Customer is null || string.IsNullOrWhiteSpace(invoice.Customer.CustomerEmail))
            {
                continue;
            }

            var notificationExists = await _context.Notifications.AnyAsync(x =>
                x.NotifType == "OverdueCreditReminder" &&
                x.InvoiceId == invoice.InvoiceId &&
                x.CustomerId == invoice.CustomerId);

            if (!notificationExists)
            {
                _context.Notifications.Add(new Notification
                {
                    NotifType = "OverdueCreditReminder",
                    CustomerId = invoice.CustomerId,
                    InvoiceId = invoice.InvoiceId,
                    NotifMessage = $"Invoice {invoice.InvoiceId} is overdue. Please clear the unpaid amount.",
                    NotifSent = true
                });
            }

            await _emailService.SendEmailAsync(
                invoice.Customer.CustomerEmail,
                "Overdue Credit Reminder",
                $"Dear {invoice.Customer.CustomerName}, your invoice {invoice.InvoiceId} is overdue. Please make payment as soon as possible.");

            sentCount++;
        }

        await _context.SaveChangesAsync();

        return (true, "Overdue credit reminders processed.", sentCount);
    }
}
