using GaragePro.DTOs.Requests;
using GaragePro.Helpers;
using GaragePro.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GaragePro.Controllers.Customer;

[ApiController]
[Route("api/customers")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _customerService;

    public CustomersController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _customerService.GetAllAsync();
        return Ok(ApiResponse.Ok("Customer list retrieved successfully.", data));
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
    public async Task<IActionResult> GetById(int id)
    {
        var data = await _customerService.GetByIdAsync(id);
        if (data is null)
        {
            return NotFound(ApiResponse.Fail("Customer not found."));
        }

        return Ok(ApiResponse.Ok("Customer details retrieved successfully.", data));
    }

    [HttpGet("{customerId:int}/history/purchases")]
    public async Task<IActionResult> GetPurchaseHistory(int customerId)
    {
        var customer = await _customerService.GetByIdAsync(customerId);
        if (customer is null)
        {
            return NotFound(ApiResponse.Fail("Customer not found."));
        }

        var data = await _customerService.GetPurchaseHistoryAsync(customerId);
        return Ok(ApiResponse.Ok("Purchase history retrieved successfully.", data));
    }

    [HttpGet("{customerId:int}/history/services")]
    public async Task<IActionResult> GetServiceHistory(int customerId)
    {
        var customer = await _customerService.GetByIdAsync(customerId);
        if (customer is null)
        {
            return NotFound(ApiResponse.Fail("Customer not found."));
        }

        var data = await _customerService.GetServiceHistoryAsync(customerId);
        return Ok(ApiResponse.Ok("Service history retrieved successfully.", data));
    }

    [HttpPut("{id:int}")]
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
    public async Task<IActionResult> UpdateVehicle(int customerId, string vehiclePlate, [FromBody] UpdateVehicleRequest request)
    {
        var result = await _customerService.UpdateVehicleAsync(customerId, vehiclePlate, request);
        if (!result.Success)
        {
            return NotFound(ApiResponse.Fail(result.Message));
        }

        return Ok(ApiResponse.Ok(result.Message, result.Data));
    }
}
