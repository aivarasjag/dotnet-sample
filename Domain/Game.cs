namespace MinimalSample.Domain;

public sealed record Game(
    Guid Id,
    string Title,
    string Genre,
    string Studio,
    decimal Price,
    decimal Rating,
    DateOnly ReleaseDate,
    bool IsAvailable,
    bool IsPreOrder,
    IReadOnlyList<string> Tags);
