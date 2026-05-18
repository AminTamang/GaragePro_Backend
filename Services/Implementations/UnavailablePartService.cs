using GaragePro.Data;
using GaragePro.Models;
using GaragePro.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GaragePro.Services.Implementations;

public class UnavailablePartService : IUnavailablePartService
{
    private readonly AppDbContext _db;
    public UnavailablePartService(AppDbContext db) => _db = db;

    public async Task<PartRequestResult> RequestAsync(int customerId, PartRequestDto dto)
    {
        var exists = await _db.Customers.AnyAsync(c => c.CustomerId == customerId);
        if (!exists) throw new KeyNotFoundException($"Customer {customerId} not found.");

        var entity = new UnavailablePartRequest
        {
            CustomerId  = customerId,
            PartName    = dto.PartName,
            Description = dto.Description,
            RequestDate = DateTime.UtcNow,
            Status      = "Pending",
        };

        _db.UnavailablePartRequests.Add(entity);
        await _db.SaveChangesAsync();
        return Map(entity);
    }

    public async Task<List<PartRequestResult>> GetByCustomerAsync(int customerId)
    {
        var list = await _db.UnavailablePartRequests
            .Where(u => u.CustomerId == customerId)
            .OrderByDescending(u => u.RequestDate)
            .ToListAsync();

        return list.Select(Map).ToList();
    }

    private static PartRequestResult Map(UnavailablePartRequest u) =>
        new(u.RequestId, u.PartName, u.Description, u.RequestDate, u.Status);
}
