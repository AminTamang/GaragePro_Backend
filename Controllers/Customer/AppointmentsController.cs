using GaragePro.Helpers;
using GaragePro.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GaragePro.Controllers.Customer;

[ApiController]
[Route("api/customers/{customerId:int}/appointments")]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _svc;
    public AppointmentsController(IAppointmentService svc) => _svc = svc;

    // POST api/customers/1/appointments
    [HttpPost]
    public async Task<IActionResult> Book(int customerId, [FromBody] BookAppointmentDto dto)
    {
        try
        {
            var result = await _svc.BookAsync(customerId, dto);
            return StatusCode(201, ApiResponse.Ok("Appointment booked.", result));
        }
        catch (KeyNotFoundException ex) { return NotFound(ApiResponse.Fail(ex.Message)); }
    }

    // GET api/customers/1/appointments
    [HttpGet]
    public async Task<IActionResult> GetAll(int customerId)
    {
        var list = await _svc.GetByCustomerAsync(customerId);
        return Ok(ApiResponse.Ok($"{list.Count} appointment(s) found.", list));
    }

    // PATCH api/customers/1/appointments/3/cancel
    [HttpPatch("{appointmentId:int}/cancel")]
    public async Task<IActionResult> Cancel(int customerId, int appointmentId)
    {
        var ok = await _svc.CancelAsync(customerId, appointmentId);
        if (!ok) return BadRequest(ApiResponse.Fail("Appointment not found or already completed/cancelled."));
        return Ok(ApiResponse.Ok("Appointment cancelled."));
    }
}
