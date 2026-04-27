using GaragePro.DTOs.Requests;
using GaragePro.Helpers;
using GaragePro.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GaragePro.Controllers.Staff;

[ApiController]
[Route("api/staff/sales")]
public class SalesController : ControllerBase
{
    private readonly ISalesService _salesService;

    public SalesController(ISalesService salesService)
    {
        _salesService = salesService;
    }

    [HttpGet("{orderId:int}")]
    public async Task<IActionResult> GetByOrderId(int orderId)
    {
        var data = await _salesService.GetByOrderIdAsync(orderId);
        if (data is null)
        {
            return NotFound(ApiResponse.Fail("Sale not found."));
        }

        return Ok(ApiResponse.Ok("Sale retrieved successfully.", data));
    }

    [HttpPost]
    public async Task<IActionResult> CreateSale([FromBody] CreateSaleRequest request)
    {
        var result = await _salesService.CreateAsync(request);
        if (!result.Success)
        {
            return BadRequest(ApiResponse.Fail(result.Message));
        }

        return CreatedAtAction(nameof(GetByOrderId), new { orderId = result.Data!.OrderId }, ApiResponse.Ok(result.Message, result.Data));
    }
}
