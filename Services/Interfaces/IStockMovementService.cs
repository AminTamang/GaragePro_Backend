using GaragePro.DTOs.Responses;
using GaragePro.Helpers;

namespace GaragePro.Services.Interfaces;

public interface IStockMovementService
{
    Task RecordMovementAsync(int partId, string movementType, int quantityChange, int quantityAfter, int? referenceId, string? notes);
    Task<PagedResult<StockMovementResponse>> GetByPartIdAsync(int partId, PagedQuery query);
}
