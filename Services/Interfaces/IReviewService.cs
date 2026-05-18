namespace GaragePro.Services.Interfaces;

public interface IReviewService
{
    Task<ReviewResult>       SubmitAsync(int customerId, SubmitReviewDto dto);
    Task<List<ReviewResult>> GetByCustomerAsync(int customerId);
}

public class SubmitReviewDto
{
    public byte Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
}
public record ReviewResult(int ReviewId, byte Rating, string? Comment, DateTime ReviewDate);
