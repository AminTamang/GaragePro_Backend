using GaragePro.Helpers;
using GaragePro.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GaragePro.Controllers.Staff;

[ApiController]
[Authorize(Roles = "Staff")]
[Route("api/staff/lookup")]
public class LookupController : ControllerBase
{
    private readonly IPartService _partService;
    private readonly IVendorService _vendorService;
    private readonly ICustomerService _customerService;

    public LookupController(IPartService partService, IVendorService vendorService, ICustomerService customerService)
    {
        _partService = partService;
        _vendorService = vendorService;
        _customerService = customerService;
    }

    [HttpGet("parts")]
    public async Task<IActionResult> GetParts()
    {
        var data = await _partService.GetAllAsync();
        return Ok(ApiResponse.Ok("Parts retrieved successfully.", data));
    }

    [HttpGet("vendors")]
    public async Task<IActionResult> GetVendors()
    {
        var response = await _vendorService.GetAllAsync();
        return response.Success ? Ok(response) : BadRequest(response);
    }

    [HttpGet("customers")]
    public async Task<IActionResult> GetCustomers()
    {
        var data = await _customerService.GetHighSpendersAsync();
        return Ok(ApiResponse.Ok("Customers retrieved successfully.", data));
    }
}
