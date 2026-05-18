using GaragePro.Helpers;
using GaragePro.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GaragePro.Controllers.Customer;

[ApiController]
[Route("api/loyalty")]
public class LoyaltyController : ControllerBase
{
    private readonly ILoyaltyService _svc;
    public LoyaltyController(ILoyaltyService svc) => _svc = svc;

    // GET api/loyalty/preview?purchaseTotal=6000
    [HttpGet("preview")]
    public IActionResult Preview([FromQuery] decimal purchaseTotal)
    {
        if (purchaseTotal < 0)
            return BadRequest(ApiResponse.Fail("Purchase total cannot be negative."));

        var result = _svc.GetPreview(purchaseTotal);
        return Ok(ApiResponse.Ok("Loyalty preview calculated.", result));
    }
}
