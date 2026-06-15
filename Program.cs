using MinimalSample.Data;
using MinimalSample.Domain;
using MinimalSample.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<GameCatalog>();
builder.Services.AddSingleton<GameSearchService>();
builder.Services.AddSingleton<OrderQuoteService>();

var app = builder.Build();

app.UseHttpsRedirection();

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

app.MapGet("/api/games", (
    string? query,
    string? genre,
    string? tags,
    bool availableOnly,
    string? sort,
    int page,
    int pageSize,
    GameSearchService searchService) =>
{
    var request = new GameSearchRequest(
        query,
        genre,
        tags,
        availableOnly,
        string.IsNullOrWhiteSpace(sort) ? "rating" : sort,
        page <= 0 ? 1 : page,
        pageSize <= 0 ? 10 : pageSize);

    return Results.Ok(searchService.Search(request));
});

app.MapGet("/api/games/{id:guid}", (Guid id, GameCatalog catalog) =>
{
    var game = catalog.Find(id);
    return game is null ? Results.NotFound() : Results.Ok(game);
});

app.MapPost("/api/orders/quote", (OrderQuoteRequest request, OrderQuoteService quoteService) =>
{
    var quote = quoteService.Calculate(request);
    return Results.Ok(quote);
});

app.Run();
