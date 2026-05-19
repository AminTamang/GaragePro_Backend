using GaragePro.DTOs.Requests;
using GaragePro.Helpers;
using GaragePro.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GaragePro.Controllers.Staff;

[ApiController]
[Authorize(Roles = "Admin,Staff")]
[Route("api/staff/customers")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _customerService;

    public CustomersController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            return BadRequest(ApiResponse.Fail("Keyword is required."));
        }

        var customers = await _customerService.SearchCustomersAsync(keyword);
        return Ok(ApiResponse.Ok(
            customers.Count == 0 ? $"No customers matched '{keyword.Trim()}'." : "Customers searched successfully.",
            customers));
    }

    [HttpPost("register-with-vehicle")]
    public async Task<IActionResult> RegisterWithVehicle([FromBody] StaffRegisterCustomerWithVehicleRequest request)
    {
        var result = await _customerService.RegisterWithVehicleAsync(request);
        if (!result.Success)
        {
            return BadRequest(ApiResponse.Fail(result.Message));
        }

        return CreatedAtAction(nameof(GetDetails), new { id = result.Data!.Id }, ApiResponse.Ok(result.Message, result.Data));
    }

    [HttpGet("{id:int}/details")]
    public async Task<IActionResult> GetDetails(int id)
    {
        var data = await _customerService.GetCustomerDetailAsync(id);
        return data is null
            ? NotFound(ApiResponse.Fail("Customer not found."))
            : Ok(ApiResponse.Ok("Customer details retrieved successfully.", data));
    }

    [HttpGet("reports/regulars")]
    public async Task<IActionResult> GetRegulars()
    {
        var data = await _customerService.GetRegularCustomersAsync();
        return Ok(ApiResponse.Ok("Regular customer report generated successfully.", data));
    }

    [HttpGet("reports/high-spenders")]
    public async Task<IActionResult> GetHighSpenders()
    {
        var data = await _customerService.GetHighSpendersAsync();
        return Ok(ApiResponse.Ok("High spender report generated successfully.", data));
    }

    [HttpGet("reports/pending-credits")]
    public async Task<IActionResult> GetPendingCredits()
    {
        var data = await _customerService.GetPendingCreditsAsync();
        return Ok(ApiResponse.Ok("Pending credit report generated successfully.", data));
    }
}
