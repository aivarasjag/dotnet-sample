using MinimalSample.Data;
using MinimalSample.Domain;

namespace MinimalSample.Services;

public sealed class GameSearchService(GameCatalog catalog)
{
    public GameSearchResult Search(GameSearchRequest request)
    {
        var query = catalog.All().AsEnumerable();

        if (!string.IsNullOrWhiteSpace(request.Query))
        {
            query = query.Where(game =>
                Contains(game.Title, request.Query) ||
                Contains(game.Studio, request.Query) ||
                Contains(game.Genre, request.Query) ||
                game.Tags.Any(tag => Contains(tag, request.Query)));
        }

        if (!string.IsNullOrWhiteSpace(request.Genre))
        {
            query = query.Where(game => string.Equals(
                game.Genre,
                request.Genre,
                StringComparison.OrdinalIgnoreCase));
        }

        if (request.AvailableOnly)
        {
            query = query.Where(game => game.IsAvailable);
        }

        query = request.Sort.ToLowerInvariant() switch
        {
            "price" => query.OrderBy(game => game.Price),
            "release" => query.OrderByDescending(game => game.ReleaseDate),
            "title" => query.OrderBy(game => game.Title),
            _ => query.OrderByDescending(game => game.Rating)
        };

        var total = query.Count();
        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize, 1, 50);

        var items = query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return new GameSearchResult(items, total, page, pageSize);
    }

    private static bool Contains(string value, string expected) =>
        value.Contains(expected, StringComparison.OrdinalIgnoreCase);
}
