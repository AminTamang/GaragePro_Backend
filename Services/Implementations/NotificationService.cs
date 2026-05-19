using GaragePro.Data;
using GaragePro.DTOs.Responses;
using GaragePro.Helpers;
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

    public async Task<PagedResult<NotificationResponse>> GetPagedAsync(PagedQuery query, string role, int? customerId)
    {
        var page = query.SafePage;
        var pageSize = query.SafePageSize;

        var source = _context.Notifications.AsQueryable();

        if (string.Equals(role, "Customer", StringComparison.OrdinalIgnoreCase) && customerId.HasValue)
        {
            source = source.Where(x => x.CustomerId == customerId.Value);
        }
        else if (string.Equals(role, "Staff", StringComparison.OrdinalIgnoreCase))
        {
            source = source.Where(x => x.CustomerId == null);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLowerInvariant();
            source = source.Where(x =>
                x.NotifType.ToLower().Contains(term) ||
                x.NotifMessage.ToLower().Contains(term));
        }

        source = query.SortAscending
            ? source.OrderBy(x => x.CreatedAt)
            : source.OrderByDescending(x => x.CreatedAt);

        var totalCount = await source.CountAsync();
        var items = await source
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(MapNotification())
            .ToListAsync();

        return new PagedResult<NotificationResponse>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<List<NotificationResponse>> GetAllAsync()
    {
        return await _context.Notifications
            .OrderByDescending(x => x.CreatedAt)
            .Select(MapNotification())
            .ToListAsync();
    }

    public async Task<(bool Success, string Message)> MarkReadAsync(int notificationId, string role, int? customerId)
    {
        var notification = await FindAccessibleNotificationAsync(notificationId, role, customerId);
        if (notification is null)
        {
            return (false, "Notification not found.");
        }

        notification.IsRead = true;
        await _context.SaveChangesAsync();
        return (true, "Notification marked as read.");
    }

    public async Task<(bool Success, string Message)> AcknowledgeAsync(int notificationId, string role, int? customerId)
    {
        var notification = await FindAccessibleNotificationAsync(notificationId, role, customerId);
        if (notification is null)
        {
            return (false, "Notification not found.");
        }

        notification.IsRead = true;
        notification.AcknowledgedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return (true, "Notification acknowledged.");
    }

    private async Task<Notification?> FindAccessibleNotificationAsync(int notificationId, string role, int? customerId)
    {
        var notification = await _context.Notifications.FindAsync(notificationId);
        if (notification is null) return null;

        if (string.Equals(role, "Customer", StringComparison.OrdinalIgnoreCase))
        {
            return notification.CustomerId == customerId ? notification : null;
        }

        if (string.Equals(role, "Staff", StringComparison.OrdinalIgnoreCase))
        {
            return notification.CustomerId is null ? notification : null;
        }

        return notification;
    }

    private static System.Linq.Expressions.Expression<Func<Notification, NotificationResponse>> MapNotification()
    {
        return x => new NotificationResponse
        {
            Id = x.NotificationId,
            NotificationType = x.NotifType,
            RecipientRole = x.CustomerId.HasValue ? "Customer" : "Admin",
            CustomerId = x.CustomerId,
            PartId = x.PartId,
            InvoiceId = x.InvoiceId,
            Message = x.NotifMessage,
            IsSent = x.NotifSent,
            IsRead = x.IsRead,
            AcknowledgedAt = x.AcknowledgedAt,
            CreatedAt = x.CreatedAt
        };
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
