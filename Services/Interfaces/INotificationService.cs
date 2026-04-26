using GaragePro.DTOs.Responses;

namespace GaragePro.Services.Interfaces;

public interface INotificationService
{
    Task<List<NotificationResponse>> GetAllAsync();
    Task<(bool Success, string Message, int CreatedCount)> CheckLowStockAsync();
    Task<(bool Success, string Message, int SentCount)> SendOverdueCreditRemindersAsync();
}
