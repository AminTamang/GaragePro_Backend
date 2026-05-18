namespace GaragePro.Services.Interfaces;

public interface IUnavailablePartService
{
    Task<PartRequestResult>       RequestAsync(int customerId, PartRequestDto dto);
    Task<List<PartRequestResult>> GetByCustomerAsync(int customerId);
}

public class PartRequestDto
{
    public string PartName { get; set; } = string.Empty;
    public string? Description { get; set; }
}
public record PartRequestResult(int RequestId, string PartName, string? Description, DateTime RequestDate, string Status);
