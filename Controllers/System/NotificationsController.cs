using GaragePro.Helpers;
using GaragePro.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GaragePro.Controllers.System;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/system/notifications")]
public class NotificationsController : ControllerBase
{
    private readonly INotificationService _notificationService;

    public NotificationsController(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    [HttpPost("check-low-stock")]
    public async Task<IActionResult> CheckLowStock()
    {
        var result = await _notificationService.CheckLowStockAsync();
        return Ok(ApiResponse.Ok(result.Message, new { createdNotifications = result.CreatedCount }));
    }

    [HttpPost("send-overdue-credit-reminders")]
    public async Task<IActionResult> SendOverdueCreditReminders()
    {
        var result = await _notificationService.SendOverdueCreditRemindersAsync();
        return Ok(ApiResponse.Ok(result.Message, new { processedReminders = result.SentCount }));
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PagedQuery? query)
    {
        if (query is not null && (query.Page > 0 || !string.IsNullOrWhiteSpace(query.Search)))
        {
            var paged = await _notificationService.GetPagedAsync(query, "Admin", null);
            return Ok(ApiResponse.Ok("Notifications retrieved successfully.", paged));
        }

        var data = await _notificationService.GetAllAsync();
        return Ok(ApiResponse.Ok("Notifications retrieved successfully.", data));
    }

    [HttpPatch("{id:int}/read")]
    public async Task<IActionResult> MarkRead(int id)
    {
        var result = await _notificationService.MarkReadAsync(id, "Admin", null);
        return result.Success ? Ok(ApiResponse.Ok(result.Message)) : NotFound(ApiResponse.Fail(result.Message));
    }

    [HttpPatch("{id:int}/acknowledge")]
    public async Task<IActionResult> Acknowledge(int id)
    {
        var result = await _notificationService.AcknowledgeAsync(id, "Admin", null);
        return result.Success ? Ok(ApiResponse.Ok(result.Message)) : NotFound(ApiResponse.Fail(result.Message));
    }
}
