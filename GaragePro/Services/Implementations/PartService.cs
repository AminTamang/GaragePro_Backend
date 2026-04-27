using GaragePro.Data;
using GaragePro.DTOs.Requests;
using GaragePro.DTOs.Responses;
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
        // Keep the create logic simple so it is easy to test from Swagger.
        var part = new Part
        {
            PartName = request.Name.Trim(),
            PartSku = Clean(request.Sku),
            PartCategory = Clean(request.Category) ?? Clean(request.Description),
            PartUnitPrice = request.Price,
            PartStockQty = request.StockQty
        };

        _context.Parts.Add(part);
        await _context.SaveChangesAsync();

        return (true, "Part created successfully.", await GetByIdAsync(part.PartId));
    }

    public async Task<(bool Success, string Message, PartResponse? Data)> UpdateAsync(int id, CreatePartRequest request)
    {
        var part = await _context.Parts.FindAsync(id);
        if (part is null)
        {
            return (false, "Part not found.", null);
        }

        part.PartName = request.Name.Trim();
        part.PartSku = Clean(request.Sku);
        part.PartCategory = Clean(request.Category) ?? Clean(request.Description);
        part.PartUnitPrice = request.Price;
        part.PartStockQty = request.StockQty;

        await _context.SaveChangesAsync();

        return (true, "Part updated successfully.", await GetByIdAsync(part.PartId));
    }

    public async Task<(bool Success, string Message)> DeleteAsync(int id)
    {
        var part = await _context.Parts.FindAsync(id);
        if (part is null)
        {
            return (false, "Part not found.");
        }

        var isUsedInSales = await _context.OrderParts.AnyAsync(x => x.PartId == id);
        if (isUsedInSales)
        {
            return (false, "This part has sales records, so it cannot be deleted.");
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
            Name = part.PartName,
            Sku = part.PartSku,
            Category = part.PartCategory,
            Price = part.PartUnitPrice,
            StockQty = part.PartStockQty
        };
    }

    private static string? Clean(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
