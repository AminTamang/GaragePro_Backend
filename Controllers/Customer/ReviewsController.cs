using GaragePro.DTOs.Requests;
using GaragePro.Helpers;
using GaragePro.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GaragePro.Controllers.Customer;

[ApiController]
[Authorize(Roles = "Customer")]
[Route("api/customers/reviews")]
public class ReviewsController : ControllerBase
{
    private readonly IReviewService _reviewService;

    public ReviewsController(IReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? customerId)
    {
        var data = await _reviewService.GetAllAsync(customerId);
        return Ok(ApiResponse.Ok("Reviews retrieved successfully.", data));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateReviewRequest request)
    {
        var result = await _reviewService.CreateAsync(request);
        if (!result.Success)
        {
            return BadRequest(ApiResponse.Fail(result.Message));
        }

        return StatusCode(StatusCodes.Status201Created, ApiResponse.Ok(result.Message, result.Data));
    }
}
