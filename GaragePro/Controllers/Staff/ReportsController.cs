using GaragePro.Helpers;
using GaragePro.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GaragePro.Controllers.Staff;

[ApiController]
[Route("api/staff/reports")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet("high-spenders")]
    public async Task<IActionResult> GetHighSpenders()
    {
        var data = await _reportService.GetHighSpendersAsync();
        return Ok(ApiResponse.Ok("High spender report retrieved successfully.", data));
    }

    [HttpGet("regular-customers")]
    public async Task<IActionResult> GetRegularCustomers()
    {
        var data = await _reportService.GetRegularCustomersAsync();
        return Ok(ApiResponse.Ok("Regular customer report retrieved successfully.", data));
    }

    [HttpGet("pending-credits")]
    public async Task<IActionResult> GetPendingCredits()
    {
        var data = await _reportService.GetPendingCreditsAsync();
        return Ok(ApiResponse.Ok("Pending credit report retrieved successfully.", data));
    }
}
