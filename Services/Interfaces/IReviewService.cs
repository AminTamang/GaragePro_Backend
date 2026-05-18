using GaragePro.DTOs.Requests;
using GaragePro.DTOs.Responses;

namespace GaragePro.Services.Interfaces;

public interface IReviewService
{
    Task<List<ReviewResponse>> GetAllAsync(int? customerId = null);
    Task<(bool Success, string Message, ReviewResponse? Data)> CreateAsync(CreateReviewRequest request);
}
