using GaragePro.Data;
using GaragePro.DTOs.Requests;
using GaragePro.DTOs.Responses;
using GaragePro.Helpers;
using GaragePro.Models;
using GaragePro.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GaragePro.Services.Implementations;

public class PartService : IPartService
{
    private readonly AppDbContext _context;

    public PartService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<PartResponse>> GetPagedAsync(PagedQuery query)
    {
        var page = query.SafePage;
        var pageSize = query.SafePageSize;

        var source = _context.Parts.AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLowerInvariant();
            source = source.Where(x =>
                x.PartName.ToLower().Contains(term) ||
                (x.PartSku != null && x.PartSku.ToLower().Contains(term)) ||
                (x.PartCategory != null && x.PartCategory.ToLower().Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(query.Category))
        {
            var cat = query.Category.Trim().ToLowerInvariant();
            source = source.Where(x => x.PartCategory != null && x.PartCategory.ToLower() == cat);
        }

        if (!string.IsNullOrWhiteSpace(query.StockLevel))
        {
            var level = query.StockLevel.Trim().ToLowerInvariant();
            var threshold = query.Threshold ?? 10;
            if (level == "low")
                source = source.Where(x => x.PartStockQty > 0 && x.PartStockQty < threshold);
            else if (level == "out")
                source = source.Where(x => x.PartStockQty <= 0);
            else if (level == "in")
                source = source.Where(x => x.PartStockQty > 0);
        }

        source = (query.SortBy?.ToLowerInvariant()) switch
        {
            "name" => query.SortAscending ? source.OrderBy(x => x.PartName) : source.OrderByDescending(x => x.PartName),
            "stock" => query.SortAscending ? source.OrderBy(x => x.PartStockQty) : source.OrderByDescending(x => x.PartStockQty),
            "price" => query.SortAscending ? source.OrderBy(x => x.PartUnitPrice) : source.OrderByDescending(x => x.PartUnitPrice),
            _ => query.SortAscending ? source.OrderBy(x => x.PartId) : source.OrderByDescending(x => x.PartId)
        };

        var totalCount = await source.CountAsync();
        var items = await source
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(MapPartResponse())
            .ToListAsync();

        return new PagedResult<PartResponse>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<List<PartResponse>> GetAllAsync()
    {
        return await _context.Parts
            .OrderBy(x => x.PartName)
            .Select(MapPartResponse())
            .ToListAsync();
    }

    public async Task<PartResponse?> GetByIdAsync(int id)
    {
        return await _context.Parts
            .Where(x => x.PartId == id)
            .Select(MapPartResponse())
            .FirstOrDefaultAsync();
    }

    public async Task<(bool Success, string Message, PartResponse? Data)> CreateAsync(CreatePartRequest request)
    {
        if (!string.IsNullOrWhiteSpace(request.PartSku))
        {
            var skuExists = await _context.Parts.AnyAsync(x => x.PartSku == request.PartSku);
            if (skuExists)
            {
                return (false, "A part with this SKU already exists.", null);
            }
        }

        var part = new Part
        {
            PartName = request.PartName.Trim(),
            PartSku = request.PartSku?.Trim(),
            PartCategory = request.PartCategory?.Trim(),
            PartUnitPrice = request.PartUnitPrice,
            PartStockQty = request.PartStockQty
        };

        _context.Parts.Add(part);
        await _context.SaveChangesAsync();

        return (true, "Part created successfully.", await GetByIdAsync(part.PartId));
    }

    public async Task<(bool Success, string Message, PartResponse? Data)> UpdateAsync(int id, UpdatePartRequest request)
    {
        var part = await _context.Parts.FindAsync(id);
        if (part is null)
        {
            return (false, "Part not found.", null);
        }

        if (!string.IsNullOrWhiteSpace(request.PartSku))
        {
            var skuExists = await _context.Parts.AnyAsync(x => x.PartSku == request.PartSku && x.PartId != id);
            if (skuExists)
            {
                return (false, "Another part already uses this SKU.", null);
            }
        }

        part.PartName = request.PartName.Trim();
        part.PartSku = request.PartSku?.Trim();
        part.PartCategory = request.PartCategory?.Trim();
        part.PartUnitPrice = request.PartUnitPrice;
        part.PartStockQty = request.PartStockQty;

        await _context.SaveChangesAsync();

        return (true, "Part updated successfully.", await GetByIdAsync(id));
    }

    public async Task<(bool Success, string Message)> DeleteAsync(int id)
    {
        var part = await _context.Parts.FindAsync(id);
        if (part is null)
        {
            return (false, "Part not found.");
        }

        var isReferenced = await _context.OrderParts.AnyAsync(x => x.PartId == id) ||
                           await _context.OrderPartInvoices.AnyAsync(x => x.PartId == id) ||
                           await _context.OrderPartPurchases.AnyAsync(x => x.PartId == id);

        if (isReferenced)
        {
            return (false, "This part cannot be deleted because it is linked to existing transactions.");
        }

        _context.Parts.Remove(part);
        await _context.SaveChangesAsync();

        return (true, "Part deleted successfully.");
    }

    private static System.Linq.Expressions.Expression<Func<Part, PartResponse>> MapPartResponse()
    {
        return part => new PartResponse
        {
            PartId = part.PartId,
            PartName = part.PartName,
            PartSku = part.PartSku,
            PartCategory = part.PartCategory,
            PartUnitPrice = part.PartUnitPrice,
            PartStockQty = part.PartStockQty
        };
    }
}
