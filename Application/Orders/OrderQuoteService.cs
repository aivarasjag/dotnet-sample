using MinimalSample.Application.Abstractions;

namespace MinimalSample.Application.Orders;

public sealed class OrderQuoteService(IGameCatalog catalog)
{
    public OrderQuoteResult Calculate(OrderQuoteRequest request)
    {
        if (request.Lines.Count == 0)
        {
            throw new InvalidOperationException("Order must contain at least one line.");
        }

        var lines = request.Lines.Select(CreateLine).ToList();
        var subtotal = lines.Sum(line => line.LineTotal);
        var discountableAmount = lines
            .Where(line => line.DiscountEligible)
            .Sum(line => line.LineTotal);

        var discount = Math.Round(discountableAmount * GetDiscountRate(request.LoyaltyTier), 2, MidpointRounding.AwayFromZero);
        var total = subtotal - discount;

        return new OrderQuoteResult(subtotal, discount, total, lines);
    }

    private OrderQuoteLine CreateLine(OrderLineRequest requestLine)
    {
        if (requestLine.Quantity <= 0)
        {
            throw new InvalidOperationException("Line quantity must be positive.");
        }

        var game = catalog.Find(requestLine.GameId)
            ?? throw new InvalidOperationException($"Game '{requestLine.GameId}' was not found.");

        return new OrderQuoteLine(
            game.Id,
            game.Title,
            requestLine.Quantity,
            game.Price,
            game.Price * requestLine.Quantity,
            !game.IsPreOrder);
    }

    private static decimal GetDiscountRate(LoyaltyTier tier) =>
        tier switch
        {
            LoyaltyTier.Silver => 0.05m,
            LoyaltyTier.Gold => 0.10m,
            _ => 0m
        };
}
