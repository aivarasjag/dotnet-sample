namespace MinimalSample.Application.Games;

public sealed record GameSearchRequest(
    string? Query,
    string? Genre,
    string? Tags,
    bool AvailableOnly,
    string Sort,
    int Page,
    int PageSize);
