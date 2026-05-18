using GaragePro.DTOs.Requests;
using GaragePro.Helpers;
using GaragePro.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GaragePro.Controllers.Customer;

[ApiController]
[Authorize(Roles = "Customer")]
[Route("api/customers/part-requests")]
public class PartRequestsController : ControllerBase
{
    private readonly IUnavailablePartRequestService _partRequestService;

    public PartRequestsController(IUnavailablePartRequestService partRequestService)
    {
        _partRequestService = partRequestService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? customerId)
    {
        var data = await _partRequestService.GetAllAsync(customerId);
        return Ok(ApiResponse.Ok("Unavailable part requests retrieved successfully.", data));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUnavailablePartRequest request)
    {
        var result = await _partRequestService.CreateAsync(request);
        if (!result.Success)
        {
            return BadRequest(ApiResponse.Fail(result.Message));
        }

        return StatusCode(StatusCodes.Status201Created, ApiResponse.Ok(result.Message, result.Data));
    }
}
