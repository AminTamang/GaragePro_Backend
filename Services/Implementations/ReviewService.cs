using GaragePro.Data;
using GaragePro.DTOs.Requests;
using GaragePro.DTOs.Responses;
using GaragePro.Models;
using GaragePro.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GaragePro.Services.Implementations;

public class ReviewService : IReviewService
{
    private readonly AppDbContext _context;

    public ReviewService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<ReviewResponse>> GetAllAsync(int? customerId = null)
    {
        var query = _context.Reviews
            .Include(x => x.Customer)
            .AsQueryable();

        if (customerId.HasValue)
        {
            query = query.Where(x => x.CustomerId == customerId.Value);
        }

        return await query
            .OrderByDescending(x => x.ReviewDate)
            .Select(MapReviewResponse())
            .ToListAsync();
    }

    public async Task<(bool Success, string Message, ReviewResponse? Data)> CreateAsync(CreateReviewRequest request)
    {
        var customer = await _context.Customers.FindAsync(request.CustomerId);
        if (customer is null)
        {
            return (false, "Customer not found.", null);
        }

        if (request.AppointmentId.HasValue)
        {
            var appointment = await _context.Appointments.FirstOrDefaultAsync(x =>
                x.AppointmentId == request.AppointmentId.Value &&
                x.CustomerId == request.CustomerId);

            if (appointment is null)
            {
                return (false, "Appointment not found for this customer.", null);
            }
        }

        if (!string.IsNullOrWhiteSpace(request.VehiclePlate))
        {
            var vehicle = await _context.Vehicles.FirstOrDefaultAsync(x =>
                x.VehiclePlate == request.VehiclePlate &&
                x.CustomerId == request.CustomerId);

            if (vehicle is null)
            {
                return (false, "Vehicle not found for this customer.", null);
            }
        }

        var review = new Review
        {
            CustomerId = request.CustomerId,
            AppointmentId = request.AppointmentId,
            VehiclePlate = request.VehiclePlate?.Trim(),
            Rating = request.Rating,
            Comment = request.Comment?.Trim(),
            ReviewDate = DateTime.UtcNow
        };

        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();

        var response = await _context.Reviews
            .Include(x => x.Customer)
            .Where(x => x.ReviewId == review.ReviewId)
            .Select(MapReviewResponse())
            .FirstOrDefaultAsync();

        return (true, "Review created successfully.", response);
    }

    private static System.Linq.Expressions.Expression<Func<Review, ReviewResponse>> MapReviewResponse()
    {
        return review => new ReviewResponse
        {
            ReviewId = review.ReviewId,
            CustomerId = review.CustomerId,
            CustomerName = review.Customer != null ? review.Customer.CustomerName : string.Empty,
            AppointmentId = review.AppointmentId,
            VehiclePlate = review.VehiclePlate,
            Rating = review.Rating,
            Comment = review.Comment,
            ReviewDate = review.ReviewDate
        };
    }
}
