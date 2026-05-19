using GaragePro.DTOs.Requests;
using GaragePro.Helpers;
using GaragePro.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GaragePro.Controllers.Admin;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/admin/parts")]
public class PartsController : ControllerBase
{
    private readonly IPartService _partService;

    public PartsController(IPartService partService)
    {
        _partService = partService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PagedQuery? query)
    {
        if (query is not null && (query.Page > 0 || !string.IsNullOrWhiteSpace(query.Search) || !string.IsNullOrWhiteSpace(query.SortBy)))
        {
            var paged = await _partService.GetPagedAsync(query);
            return Ok(ApiResponse.Ok("Parts retrieved successfully.", paged));
        }

        var data = await _partService.GetAllAsync();
        return Ok(ApiResponse.Ok("Parts retrieved successfully.", data));
    }

    [HttpGet("{id:int}/stock-history")]
    public async Task<IActionResult> GetStockHistory(int id, [FromQuery] PagedQuery query, [FromServices] IStockMovementService stockMovementService)
    {
        var part = await _partService.GetByIdAsync(id);
        if (part is null)
        {
            return NotFound(ApiResponse.Fail("Part not found."));
        }

        var data = await stockMovementService.GetByPartIdAsync(id, query);
        return Ok(ApiResponse.Ok("Stock history retrieved successfully.", data));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var data = await _partService.GetByIdAsync(id);
        return data is null
            ? NotFound(ApiResponse.Fail("Part not found."))
            : Ok(ApiResponse.Ok("Part retrieved successfully.", data));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePartRequest request)
    {
        var result = await _partService.CreateAsync(request);
        if (!result.Success)
        {
            return Conflict(ApiResponse.Fail(result.Message));
        }

        return CreatedAtAction(nameof(GetById), new { id = result.Data!.PartId }, ApiResponse.Ok(result.Message, result.Data));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdatePartRequest request)
    {
        var result = await _partService.UpdateAsync(id, request);
        if (!result.Success)
        {
            return result.Message == "Part not found."
                ? NotFound(ApiResponse.Fail(result.Message))
                : Conflict(ApiResponse.Fail(result.Message));
        }

        return Ok(ApiResponse.Ok(result.Message, result.Data));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _partService.DeleteAsync(id);
        if (!result.Success)
        {
            return result.Message == "Part not found."
                ? NotFound(ApiResponse.Fail(result.Message))
                : BadRequest(ApiResponse.Fail(result.Message));
        }

        return Ok(ApiResponse.Ok(result.Message));
    }
}
