using GaragePro.Helpers;
using GaragePro.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GaragePro.Controllers.Admin;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/admin/reports")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet("financial")]
    public async Task<IActionResult> GetFinancialReport([FromQuery] string type, [FromQuery] DateTime? date, [FromQuery] int? year, [FromQuery] int? month)
    {
        var response = await _reportService.GetFinancialReportAsync(type, date, year, month);
        return response.Success ? Ok(response) : BadRequest(response);
    }

    [HttpGet("inventory")]
    public async Task<IActionResult> GetInventoryReport([FromQuery] PagedQuery query)
    {
        var response = await _reportService.GetInventoryReportAsync(query);
        return response.Success ? Ok(response) : BadRequest(response);
    }
}
