using GaragePro.DTOs.Requests;
using GaragePro.Helpers;
using GaragePro.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GaragePro.Controllers.Admin;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/admin/purchases")]
public class PurchasesController : ControllerBase
{
    private readonly IPurchaseService _purchaseService;

    public PurchasesController(IPurchaseService purchaseService)
    {
        _purchaseService = purchaseService;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePurchaseRequest request)
    {
        var result = await _purchaseService.CreateAsync(request);
        if (!result.Success)
        {
            return BadRequest(ApiResponse.Fail(result.Message));
        }

        return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, ApiResponse.Ok(result.Message, result.Data));
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _purchaseService.GetAllAsync();
        return Ok(ApiResponse.Ok("Purchase list retrieved successfully.", data));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var data = await _purchaseService.GetByIdAsync(id);
        if (data is null)
        {
            return NotFound(ApiResponse.Fail("Purchase not found."));
        }

        return Ok(ApiResponse.Ok("Purchase details retrieved successfully.", data));
    }
}
