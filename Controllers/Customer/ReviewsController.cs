using GaragePro.Helpers;
using GaragePro.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GaragePro.Controllers.Customer;

[ApiController]
[Route("api/customers/{customerId:int}/reviews")]
public class ReviewsController : ControllerBase
{
    private readonly IReviewService _svc;
    public ReviewsController(IReviewService svc) => _svc = svc;

    // POST api/customers/1/reviews
    [HttpPost]
    public async Task<IActionResult> Submit(int customerId, [FromBody] SubmitReviewDto dto)
    {
        try
        {
            var result = await _svc.SubmitAsync(customerId, dto);
            return StatusCode(201, ApiResponse.Ok("Review submitted.", result));
        }
        catch (KeyNotFoundException ex)  { return NotFound(ApiResponse.Fail(ex.Message)); }
        catch (ArgumentException ex)     { return BadRequest(ApiResponse.Fail(ex.Message)); }
    }

    // GET api/customers/1/reviews
    [HttpGet]
    public async Task<IActionResult> GetAll(int customerId)
    {
        var list = await _svc.GetByCustomerAsync(customerId);
        return Ok(ApiResponse.Ok($"{list.Count} review(s) found.", list));
    }
}
