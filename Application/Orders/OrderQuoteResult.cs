namespace MinimalSample.Application.Orders;

public sealed record OrderQuoteResult(
    decimal Subtotal,
    decimal Discount,
    decimal Total,
    IReadOnlyList<OrderQuoteLine> Lines);

public sealed record OrderQuoteLine(
    Guid GameId,
    string Title,
    int Quantity,
    decimal UnitPrice,
    decimal LineTotal,
    bool DiscountEligible);
