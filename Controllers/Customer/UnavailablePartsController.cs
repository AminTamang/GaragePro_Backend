using GaragePro.Helpers;
using GaragePro.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GaragePro.Controllers.Customer;

[ApiController]
[Route("api/customers/{customerId:int}/part-requests")]
public class UnavailablePartsController : ControllerBase
{
    private readonly IUnavailablePartService _svc;
    public UnavailablePartsController(IUnavailablePartService svc) => _svc = svc;

    // POST api/customers/1/part-requests
    [HttpPost]
    public async Task<IActionResult> SubmitRequest(int customerId, [FromBody] PartRequestDto dto)
    {
        try
        {
            var result = await _svc.RequestAsync(customerId, dto);
            return StatusCode(201, ApiResponse.Ok("Part request submitted.", result));
        }
        catch (KeyNotFoundException ex) { return NotFound(ApiResponse.Fail(ex.Message)); }
    }

    // GET api/customers/1/part-requests
    [HttpGet]
    public async Task<IActionResult> GetAll(int customerId)
    {
        var list = await _svc.GetByCustomerAsync(customerId);
        return Ok(ApiResponse.Ok($"{list.Count} request(s) found.", list));
    }
}
