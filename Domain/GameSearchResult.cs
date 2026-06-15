namespace MinimalSample.Domain;

public sealed record GameSearchResult(
    IReadOnlyList<Game> Items,
    int Total,
    int Page,
    int PageSize);
