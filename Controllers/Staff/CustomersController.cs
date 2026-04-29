using GaragePro.Helpers;
using GaragePro.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GaragePro.Controllers.Staff;

[ApiController]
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
}
