using GaragePro.DTOs.Requests;
using GaragePro.Helpers;
using GaragePro.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace GaragePro.Controllers.Customer;

[ApiController]
[Route("api/customers")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _customerService;
    private readonly IAuthService _authService;

    public CustomersController(ICustomerService customerService, IAuthService authService)
    {
        _customerService = customerService;
        _authService = authService;
    }

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] CustomerRegisterRequest request)
    {
        var result = await _authService.RegisterAsync(new RegisterRequest
        {
            FullName = request.FullName,
            Email = request.Email,
            Password = request.Password,
            ConfirmPassword = request.ConfirmPassword,
            Role = "Customer",
            PhoneNumber = request.PhoneNumber,
            Address = request.Address
        });

        if (!result.Success)
        {
            return BadRequest(ApiResponse.Fail(result.Message, result.Errors));
        }

        return Ok(ApiResponse.Ok(result.Message, result.Data));
    }

    [Authorize(Roles = "Admin,Customer")]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        if (!CanAccessCustomer(id))
        {
            return Forbid();
        }

        var data = await _customerService.GetByIdAsync(id);
        if (data is null)
        {
            return NotFound(ApiResponse.Fail("Customer not found."));
        }

        return Ok(ApiResponse.Ok("Customer details retrieved successfully.", data));
    }

    [Authorize(Roles = "Admin,Customer")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCustomerRequest request)
    {
        if (!CanAccessCustomer(id))
        {
            return Forbid();
        }

        var result = await _customerService.UpdateAsync(id, request);
        if (!result.Success)
        {
            return result.Data is null && result.Message == "Customer not found."
                ? NotFound(ApiResponse.Fail(result.Message))
                : BadRequest(ApiResponse.Fail(result.Message));
        }

        return Ok(ApiResponse.Ok(result.Message, result.Data));
    }

    [Authorize(Roles = "Admin,Customer")]
    [HttpPost("{customerId:int}/vehicles")]
    public async Task<IActionResult> AddVehicle(int customerId, [FromBody] AddVehicleRequest request)
    {
        if (!CanAccessCustomer(customerId))
        {
            return Forbid();
        }

        var result = await _customerService.AddVehicleAsync(customerId, request);
        if (!result.Success)
        {
            return result.Message == "Customer not found."
                ? NotFound(ApiResponse.Fail(result.Message))
                : BadRequest(ApiResponse.Fail(result.Message));
        }

        return StatusCode(StatusCodes.Status201Created, ApiResponse.Ok(result.Message, result.Data));
    }

    [Authorize(Roles = "Admin,Customer")]
    [HttpPut("{customerId:int}/vehicles/{vehiclePlate}")]
    public async Task<IActionResult> UpdateVehicle(int customerId, string vehiclePlate, [FromBody] UpdateVehicleRequest request)
    {
        if (!CanAccessCustomer(customerId))
        {
            return Forbid();
        }

        var result = await _customerService.UpdateVehicleAsync(customerId, vehiclePlate, request);
        if (!result.Success)
        {
            return NotFound(ApiResponse.Fail(result.Message));
        }

        return Ok(ApiResponse.Ok(result.Message, result.Data));
    }

    private bool CanAccessCustomer(int customerId)
    {
        if (User.IsInRole("Admin"))
        {
            return true;
        }

        var claimValue = User.FindFirstValue("customerId");
        return int.TryParse(claimValue, out var authenticatedCustomerId) && authenticatedCustomerId == customerId;
    }
}
