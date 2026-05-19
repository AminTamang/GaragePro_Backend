namespace GaragePro.DTOs.Responses;

public class LoyaltyOfferResponse
{
    public string Offer { get; set; } = string.Empty;
    public string Discount { get; set; } = string.Empty;
    public string Eligibility { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime ValidUntil { get; set; }
}
