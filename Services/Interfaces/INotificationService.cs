using GaragePro.DTOs.Responses;
using GaragePro.Helpers;

namespace GaragePro.Services.Interfaces;

public interface INotificationService
{
    Task<PagedResult<NotificationResponse>> GetPagedAsync(PagedQuery query, string role, int? customerId);
    Task<List<NotificationResponse>> GetAllAsync();
    Task<(bool Success, string Message)> MarkReadAsync(int notificationId, string role, int? customerId);
    Task<(bool Success, string Message)> AcknowledgeAsync(int notificationId, string role, int? customerId);
    Task<(bool Success, string Message, int CreatedCount)> CheckLowStockAsync();
    Task<(bool Success, string Message, int SentCount)> SendOverdueCreditRemindersAsync();
}
