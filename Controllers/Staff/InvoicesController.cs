using GaragePro.DTOs.Requests;
using GaragePro.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace GaragePro.Controllers.Staff;

[ApiController]
[Authorize(Roles = "Staff")]
[Route("api/staff/invoices")]
public class InvoicesController : ControllerBase
{
    private readonly IInvoiceService _invoiceService;

    public InvoicesController(IInvoiceService invoiceService)
    {
        _invoiceService = invoiceService;
    }

    [HttpPost("{invoiceId:int}/email")]
    public async Task<IActionResult> SendInvoiceEmail(int invoiceId, [FromBody] SendInvoiceEmailRequestDto request)
    {
        var response = await _invoiceService.SendInvoiceEmailAsync(invoiceId, request);

        if (!response.Success && response.Message == "Invoice not found.")
        {
            return NotFound(response);
        }

        return response.Success ? Ok(response) : BadRequest(response);
    }
}
