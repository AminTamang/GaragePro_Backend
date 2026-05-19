using GaragePro.Helpers;
using GaragePro.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GaragePro.Controllers.System;

[ApiController]
[Authorize(Roles = "Admin,Staff,Customer")]
[Route("api/notifications")]
public class UserNotificationsController : ControllerBase
{
    private readonly INotificationService _notificationService;

    public UserNotificationsController(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    [HttpGet]
    public async Task<IActionResult> GetMine([FromQuery] PagedQuery query)
    {
        var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        int? customerId = null;

        if (role == "Customer")
        {
            var customerIdClaim = User.FindFirstValue("customerId");
            if (!int.TryParse(customerIdClaim, out var parsedId))
            {
                return BadRequest(ApiResponse.Fail("Customer profile is not linked to this account."));
            }

            customerId = parsedId;
        }

        var data = await _notificationService.GetPagedAsync(query, role, customerId);
        return Ok(ApiResponse.Ok("Notifications retrieved successfully.", data));
    }

    [HttpPatch("{id:int}/read")]
    public async Task<IActionResult> MarkRead(int id)
    {
        var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        int? customerId = null;
        if (role == "Customer" && int.TryParse(User.FindFirstValue("customerId"), out var parsedId))
        {
            customerId = parsedId;
        }

        var result = await _notificationService.MarkReadAsync(id, role, customerId);
        return result.Success
            ? Ok(ApiResponse.Ok(result.Message))
            : NotFound(ApiResponse.Fail(result.Message));
    }

    [HttpPatch("{id:int}/acknowledge")]
    public async Task<IActionResult> Acknowledge(int id)
    {
        var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
        int? customerId = null;
        if (role == "Customer" && int.TryParse(User.FindFirstValue("customerId"), out var parsedId))
        {
            customerId = parsedId;
        }

        var result = await _notificationService.AcknowledgeAsync(id, role, customerId);
        return result.Success
            ? Ok(ApiResponse.Ok(result.Message))
            : NotFound(ApiResponse.Fail(result.Message));
    }
}
