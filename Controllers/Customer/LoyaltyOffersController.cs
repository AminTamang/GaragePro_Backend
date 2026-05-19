using GaragePro.Helpers;
using GaragePro.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GaragePro.Controllers.Customer;

[ApiController]
[Authorize(Roles = "Admin,Staff,Customer")]
[Route("api/customers/loyalty-offers")]
public class LoyaltyOffersController : ControllerBase
{
    private readonly ICustomerService _customerService;

    public LoyaltyOffersController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpGet]
    public async Task<IActionResult> GetLoyaltyOffers()
    {
        var data = await _customerService.GetLoyaltyOffersAsync();
        return Ok(ApiResponse.Ok("Loyalty offers loaded from database reports.", data));
    }
}
