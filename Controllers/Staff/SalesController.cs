using GaragePro.DTOs.Requests;
using GaragePro.Helpers;
using GaragePro.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GaragePro.Controllers.Staff;

[ApiController]
[Authorize(Roles = "Staff")]
[Route("api/staff/sales")]
public class SalesController : ControllerBase
{
    private readonly ISalesService _salesService;

    public SalesController(ISalesService salesService)
    {
        _salesService = salesService;
    }

    [HttpGet]
    public async Task<IActionResult> GetHistory([FromQuery] PagedQuery query)
    {
        var data = await _salesService.GetSalesHistoryAsync(query);
        return Ok(ApiResponse.Ok("Sales history retrieved successfully.", data));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateSaleRequest request)
    {
        var result = await _salesService.CreateSaleAsync(request, User.FindFirstValue(ClaimTypes.Email));
        if (!result.Success)
        {
            return BadRequest(ApiResponse.Fail(result.Message));
        }

        return Created(string.Empty, ApiResponse.Ok(result.Message, result.Data));
    }
}
