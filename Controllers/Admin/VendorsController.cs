using GaragePro.DTOs.Requests;
using GaragePro.Helpers;
using GaragePro.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GaragePro.Controllers.Admin;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/admin/vendors")]
public class VendorsController : ControllerBase
{
    private readonly IVendorService _vendorService;

    public VendorsController(IVendorService vendorService)
    {
        _vendorService = vendorService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _vendorService.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var response = await _vendorService.GetByIdAsync(id);
        return response.Success ? Ok(response) : NotFound(response);
    }

    [HttpGet("{id:int}/history")]
    public async Task<IActionResult> GetHistory(int id, [FromQuery] PagedQuery query)
    {
        var response = await _vendorService.GetHistoryAsync(id, query);
        return response.Success ? Ok(response) : NotFound(response);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateVendorRequestDto request)
    {
        var response = await _vendorService.CreateAsync(request);
        return response.Success ? StatusCode(StatusCodes.Status201Created, response) : BadRequest(response);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateVendorRequestDto request)
    {
        var response = await _vendorService.UpdateAsync(id, request);
        if (!response.Success && response.Message == "Vendor not found.")
        {
            return NotFound(response);
        }

        return response.Success ? Ok(response) : BadRequest(response);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var response = await _vendorService.DeleteAsync(id);
        if (!response.Success && response.Message == "Vendor not found.")
        {
            return NotFound(response);
        }

        return response.Success ? Ok(response) : BadRequest(response);
    }
}
