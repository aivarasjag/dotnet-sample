using MinimalSample.Domain;

namespace MinimalSample.Application.Games;

public sealed record GameSearchResult(
    IReadOnlyList<Game> Items,
    int Total,
    int Page,
    int PageSize);
