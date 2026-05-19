using GaragePro.Data;
using GaragePro.DTOs.Responses;
using GaragePro.Helpers;
using GaragePro.Models;
using GaragePro.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GaragePro.Services.Implementations;

public class StockMovementService : IStockMovementService
{
    private readonly AppDbContext _context;

    public StockMovementService(AppDbContext context)
    {
        _context = context;
    }

    public async Task RecordMovementAsync(int partId, string movementType, int quantityChange, int quantityAfter, int? referenceId, string? notes)
    {
        _context.StockMovements.Add(new StockMovement
        {
            PartId = partId,
            MovementType = movementType,
            QuantityChange = quantityChange,
            QuantityAfter = quantityAfter,
            ReferenceId = referenceId,
            Notes = notes,
            CreatedAt = DateTime.UtcNow
        });
        await Task.CompletedTask;
    }

    public async Task<PagedResult<StockMovementResponse>> GetByPartIdAsync(int partId, PagedQuery query)
    {
        var page = query.SafePage;
        var pageSize = query.SafePageSize;

        var source = _context.StockMovements
            .Include(x => x.Part)
            .Where(x => x.PartId == partId);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLowerInvariant();
            source = source.Where(x =>
                x.MovementType.ToLower().Contains(term) ||
                (x.Notes != null && x.Notes.ToLower().Contains(term)));
        }

        source = ApplySort(source, query);

        var totalCount = await source.CountAsync();
        var items = await source
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new StockMovementResponse
            {
                StockMovementId = x.StockMovementId,
                PartId = x.PartId,
                PartName = x.Part != null ? x.Part.PartName : string.Empty,
                MovementType = x.MovementType,
                QuantityChange = x.QuantityChange,
                QuantityAfter = x.QuantityAfter,
                ReferenceId = x.ReferenceId,
                Notes = x.Notes,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync();

        return new PagedResult<StockMovementResponse>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    private static IQueryable<StockMovement> ApplySort(IQueryable<StockMovement> source, PagedQuery query)
    {
        return (query.SortBy?.ToLowerInvariant()) switch
        {
            "type" => query.SortAscending
                ? source.OrderBy(x => x.MovementType)
                : source.OrderByDescending(x => x.MovementType),
            "quantity" => query.SortAscending
                ? source.OrderBy(x => x.QuantityChange)
                : source.OrderByDescending(x => x.QuantityChange),
            _ => query.SortAscending
                ? source.OrderBy(x => x.CreatedAt)
                : source.OrderByDescending(x => x.CreatedAt)
        };
    }
}
