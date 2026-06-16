using MinimalSample.Application.Abstractions;

namespace MinimalSample.Application.Games;

public sealed class GameSearchService(IGameCatalog catalog)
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

        var requestedTags = ParseTags(request.Tags);
        if (requestedTags.Count > 0)
        {
            query = query.Where(game => requestedTags.All(requestedTag =>
                game.Tags.Any(gameTag => string.Equals(
                    gameTag,
                    requestedTag,
                    StringComparison.OrdinalIgnoreCase))));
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

    private static IReadOnlyList<string> ParseTags(string? tags) =>
        string.IsNullOrWhiteSpace(tags)
            ? []
            : tags.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
}
