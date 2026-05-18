namespace GaragePro.Services.Interfaces;

public interface ILoyaltyService
{
    LoyaltyResult GetPreview(decimal purchaseTotal);
}

public record LoyaltyResult(decimal PurchaseTotal, bool IsEligible, decimal DiscountPct, decimal DiscountAmt, decimal FinalTotal);
