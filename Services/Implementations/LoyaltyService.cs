using GaragePro.Services.Interfaces;

namespace GaragePro.Services.Implementations;

public class LoyaltyService : ILoyaltyService
{
    private const decimal Threshold   = 5000m;
    private const decimal DiscountPct = 10m;

    public LoyaltyResult GetPreview(decimal purchaseTotal)
    {
        bool    eligible    = purchaseTotal > Threshold;
        decimal discountAmt = eligible ? Math.Round(purchaseTotal * DiscountPct / 100, 2) : 0m;

        return new LoyaltyResult(
            PurchaseTotal: purchaseTotal,
            IsEligible:    eligible,
            DiscountPct:   eligible ? DiscountPct : 0m,
            DiscountAmt:   discountAmt,
            FinalTotal:    purchaseTotal - discountAmt
        );
    }
}
