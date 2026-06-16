namespace MinimalSample.Application.Orders;

public sealed record OrderQuoteRequest(
    string CustomerId,
    LoyaltyTier LoyaltyTier,
    IReadOnlyList<OrderLineRequest> Lines);

public sealed record OrderLineRequest(Guid GameId, int Quantity);

public enum LoyaltyTier
{
    Standard,
    Silver,
    Gold
}
