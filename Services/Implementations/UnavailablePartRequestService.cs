using GaragePro.Data;
using GaragePro.DTOs.Requests;
using GaragePro.DTOs.Responses;
using GaragePro.Models;
using GaragePro.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GaragePro.Services.Implementations;

public class UnavailablePartRequestService : IUnavailablePartRequestService
{
    private readonly AppDbContext _context;

    public UnavailablePartRequestService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<UnavailablePartRequestResponse>> GetAllAsync(int? customerId = null)
    {
        var query = _context.UnavailablePartRequests
            .Include(x => x.Customer)
            .AsQueryable();

        if (customerId.HasValue)
        {
            query = query.Where(x => x.CustomerId == customerId.Value);
        }

        return await query
            .OrderByDescending(x => x.CreatedAt)
            .Select(MapResponse())
            .ToListAsync();
    }

    public async Task<(bool Success, string Message, UnavailablePartRequestResponse? Data)> CreateAsync(CreateUnavailablePartRequest request)
    {
        var customer = await _context.Customers.FindAsync(request.CustomerId);
        if (customer is null)
        {
            return (false, "Customer not found.", null);
        }

        if (!string.IsNullOrWhiteSpace(request.VehiclePlate))
        {
            var vehicle = await _context.Vehicles.FirstOrDefaultAsync(x =>
                x.CustomerId == request.CustomerId &&
                x.VehiclePlate == request.VehiclePlate);

            if (vehicle is null)
            {
                return (false, "Vehicle not found for this customer.", null);
            }
        }

        var partRequest = new UnavailablePartRequest
        {
            CustomerId = request.CustomerId,
            VehiclePlate = request.VehiclePlate?.Trim(),
            PartName = request.PartName.Trim(),
            Description = request.Description?.Trim(),
            Status = "Pending",
            CreatedAt = DateTime.UtcNow
        };

        _context.UnavailablePartRequests.Add(partRequest);
        await _context.SaveChangesAsync();

        var response = await _context.UnavailablePartRequests
            .Include(x => x.Customer)
            .Where(x => x.UnavailablePartRequestId == partRequest.UnavailablePartRequestId)
            .Select(MapResponse())
            .FirstOrDefaultAsync();

        return (true, "Unavailable part request created successfully.", response);
    }

    private static System.Linq.Expressions.Expression<Func<UnavailablePartRequest, UnavailablePartRequestResponse>> MapResponse()
    {
        return request => new UnavailablePartRequestResponse
        {
            UnavailablePartRequestId = request.UnavailablePartRequestId,
            CustomerId = request.CustomerId,
            CustomerName = request.Customer != null ? request.Customer.CustomerName : string.Empty,
            VehiclePlate = request.VehiclePlate,
            PartName = request.PartName,
            Description = request.Description,
            Status = request.Status,
            CreatedAt = request.CreatedAt
        };
    }
}
