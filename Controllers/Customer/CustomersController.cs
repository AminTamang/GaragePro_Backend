using GaragePro.Data;
using GaragePro.DTOs.Requests;
using GaragePro.Helpers;
using GaragePro.Models;
using GaragePro.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GaragePro.Controllers.Customer;

[ApiController]
[Route("api/customers")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _customerService;
    private readonly UserManager<ApplicationUser> _userManager;

    public CustomersController(ICustomerService customerService, UserManager<ApplicationUser> userManager)
    {
        _customerService = customerService;
        _userManager = userManager;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] CustomerRegisterRequest request)
    {
        var result = await _customerService.RegisterAsync(request);
        if (!result.Success)
        {
            return BadRequest(ApiResponse.Fail(result.Message));
        }

        return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, ApiResponse.Ok(result.Message, result.Data));
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> GetById(int id)
    {
        var data = await _customerService.GetByIdAsync(id);
        if (data is null)
        {
            return NotFound(ApiResponse.Fail("Customer not found."));
        }

        return Ok(ApiResponse.Ok("Customer details retrieved successfully.", data));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCustomerRequest request)
    {
        var result = await _customerService.UpdateAsync(id, request);
        if (!result.Success)
        {
            return result.Data is null && result.Message == "Customer not found."
                ? NotFound(ApiResponse.Fail(result.Message))
                : BadRequest(ApiResponse.Fail(result.Message));
        }

        return Ok(ApiResponse.Ok(result.Message, result.Data));
    }

    [HttpPost("{customerId:int}/vehicles")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> AddVehicle(int customerId, [FromBody] AddVehicleRequest request)
    {
        var result = await _customerService.AddVehicleAsync(customerId, request);
        if (!result.Success)
        {
            return result.Message == "Customer not found."
                ? NotFound(ApiResponse.Fail(result.Message))
                : BadRequest(ApiResponse.Fail(result.Message));
        }

        return StatusCode(StatusCodes.Status201Created, ApiResponse.Ok(result.Message, result.Data));
    }

    [HttpPut("{customerId:int}/vehicles/{vehiclePlate}")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> UpdateVehicle(int customerId, string vehiclePlate, [FromBody] UpdateVehicleRequest request)
    {
        var result = await _customerService.UpdateVehicleAsync(customerId, vehiclePlate, request);
        if (!result.Success)
        {
            return NotFound(ApiResponse.Fail(result.Message));
        }

        return Ok(ApiResponse.Ok(result.Message, result.Data));
    }

    [HttpGet("{id:int}/history")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> GetHistory(int id)
    {
        var data = await _customerService.GetCustomerHistoryAsync(id);
        if (data is null)
        {
            return NotFound(ApiResponse.Fail("Customer not found."));
        }

        return Ok(ApiResponse.Ok("Customer history retrieved successfully.", data));
    }

    [HttpDelete("{customerId:int}/vehicles/{vehiclePlate}")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> DeleteVehicle(int customerId, string vehiclePlate,
        [FromServices] Data.AppDbContext db)
    {
        var vehicle = await db.Vehicles
            .FirstOrDefaultAsync(x => x.CustomerId == customerId && x.VehiclePlate == vehiclePlate);

        if (vehicle is null)
        {
            return NotFound(ApiResponse.Fail("Vehicle not found for this customer."));
        }

        db.Vehicles.Remove(vehicle);
        await db.SaveChangesAsync();
        return Ok(ApiResponse.Ok("Vehicle removed successfully."));
    }

    [HttpPut("{id:int}/password")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> ChangePassword(int id, [FromBody] UpdatePasswordRequest request)
    {
        // Find the ASP.NET Identity user linked to this customer
        var user = await _userManager.Users
            .FirstOrDefaultAsync(u => u.CustomerId == id);

        if (user is null)
        {
            return NotFound(ApiResponse.Fail("User account not found."));
        }

        var result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(e => e.Description).ToList();
            return BadRequest(ApiResponse.Fail("Password change failed.", errors));
        }

        return Ok(ApiResponse.Ok("Password changed successfully."));
    }
}
