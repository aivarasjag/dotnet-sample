using MinimalSample.Application.Orders;

namespace MinimalSample.Api;

public static class OrderEndpoints
{
    public static IEndpointRouteBuilder MapOrderEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/orders/quote", (OrderQuoteRequest request, OrderQuoteService quoteService) =>
        {
            var quote = quoteService.Calculate(request);
            return Results.Ok(quote);
        });

        return app;
    }
}
