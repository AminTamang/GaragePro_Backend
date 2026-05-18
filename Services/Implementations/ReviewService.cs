using GaragePro.Data;
using GaragePro.Models;
using GaragePro.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GaragePro.Services.Implementations;

public class ReviewService : IReviewService
{
    private readonly AppDbContext _db;
    public ReviewService(AppDbContext db) => _db = db;

    public async Task<ReviewResult> SubmitAsync(int customerId, SubmitReviewDto dto)
    {
        if (dto.Rating < 1 || dto.Rating > 5)
            throw new ArgumentException("Rating must be between 1 and 5.");

        var exists = await _db.Customers.AnyAsync(c => c.CustomerId == customerId);
        if (!exists) throw new KeyNotFoundException($"Customer {customerId} not found.");

        var review = new Review
        {
            CustomerId = customerId,
            Rating     = dto.Rating,
            Comment    = dto.Comment,
            ReviewDate = DateTime.UtcNow,
        };

        _db.Reviews.Add(review);
        await _db.SaveChangesAsync();
        return Map(review);
    }

    public async Task<List<ReviewResult>> GetByCustomerAsync(int customerId)
    {
        var list = await _db.Reviews
            .Where(r => r.CustomerId == customerId)
            .OrderByDescending(r => r.ReviewDate)
            .ToListAsync();

        return list.Select(Map).ToList();
    }

    private static ReviewResult Map(Review r) =>
        new(r.ReviewId, r.Rating, r.Comment, r.ReviewDate);
}
