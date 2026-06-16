namespace MinimalSample.Api;

public static class RootEndpoint
{
    public static IEndpointRouteBuilder MapRootEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/", () => Results.Ok(new
        {
            Service = "Game Store API",
            Endpoints = new[]
            {
                "GET /api/games",
                "GET /api/games/{id}",
                "POST /api/orders/quote"
            }
        }));

        return app;
    }
}
