using GaragePro.DTOs.Requests;
using GaragePro.Helpers;
using GaragePro.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GaragePro.Controllers.Customer;

[ApiController]
[Authorize(Roles = "Customer")]
[Route("api/customers/appointments")]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _appointmentService;

    public AppointmentsController(IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? customerId)
    {
        var data = await _appointmentService.GetAllAsync(customerId);
        return Ok(ApiResponse.Ok("Appointments retrieved successfully.", data));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var data = await _appointmentService.GetByIdAsync(id);
        return data is null
            ? NotFound(ApiResponse.Fail("Appointment not found."))
            : Ok(ApiResponse.Ok("Appointment retrieved successfully.", data));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAppointmentRequest request)
    {
        var result = await _appointmentService.CreateAsync(request);
        if (!result.Success)
        {
            return BadRequest(ApiResponse.Fail(result.Message));
        }

        return CreatedAtAction(nameof(GetById), new { id = result.Data!.AppointmentId }, ApiResponse.Ok(result.Message, result.Data));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateAppointmentRequest request)
    {
        var result = await _appointmentService.UpdateAsync(id, request);
        if (!result.Success)
        {
            return NotFound(ApiResponse.Fail(result.Message));
        }

        return Ok(ApiResponse.Ok(result.Message, result.Data));
    }

    [HttpPatch("{id:int}")]
    public async Task<IActionResult> Patch(int id, [FromBody] UpdateAppointmentStatusRequest request)
    {
        var result = await _appointmentService.PatchAsync(id, request);
        if (!result.Success)
        {
            return NotFound(ApiResponse.Fail(result.Message));
        }

        return Ok(ApiResponse.Ok(result.Message, result.Data));
    }
}
