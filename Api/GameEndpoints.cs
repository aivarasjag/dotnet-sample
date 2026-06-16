using MinimalSample.Application.Abstractions;
using MinimalSample.Application.Games;

namespace MinimalSample.Api;

public static class GameEndpoints
{
    public static IEndpointRouteBuilder MapGameEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/games", (
            string? query,
            string? genre,
            string? tags,
            bool? availableOnly,
            string? sort,
            int? page,
            int? pageSize,
            GameSearchService searchService) =>
        {
            var request = new GameSearchRequest(
                query,
                genre,
                tags,
                availableOnly ?? false,
                string.IsNullOrWhiteSpace(sort) ? "rating" : sort,
                page.GetValueOrDefault() <= 0 ? 1 : page.GetValueOrDefault(),
                pageSize.GetValueOrDefault() <= 0 ? 10 : pageSize.GetValueOrDefault());

            return Results.Ok(searchService.Search(request));
        });

        app.MapGet("/api/games/{id:guid}", (Guid id, IGameCatalog catalog) =>
        {
            var game = catalog.Find(id);
            return game is null ? Results.NotFound() : Results.Ok(game);
        });

        return app;
    }
}
