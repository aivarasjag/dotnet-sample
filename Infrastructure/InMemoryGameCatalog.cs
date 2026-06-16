using MinimalSample.Application.Abstractions;
using MinimalSample.Domain;

namespace MinimalSample.Infrastructure;

public sealed class InMemoryGameCatalog : IGameCatalog
{
    private static readonly IReadOnlyList<Game> SeedGames =
    [
        new Game(
            Guid.Parse("a6ef57f2-a1f5-4f4b-8d1d-fbd7f5b35731"),
            "Star Forge Tactics",
            "Strategy",
            "North Pixel",
            39.99m,
            4.7m,
            new DateOnly(2025, 11, 14),
            true,
            false,
            ["turn-based", "sci-fi", "co-op"]),

        new Game(
            Guid.Parse("6c2db88f-1792-4104-9ff3-7f3c4b9f1f02"),
            "Ledger Run",
            "Action",
            "Addendum Arcade",
            29.99m,
            4.2m,
            new DateOnly(2024, 6, 3),
            true,
            false,
            ["fintech", "runner", "leaderboards"]),

        new Game(
            Guid.Parse("301f1a0a-16c5-4a55-92b5-a2338c7108df"),
            "Azure Depths",
            "RPG",
            "Baltic Worlds",
            59.99m,
            4.9m,
            new DateOnly(2026, 9, 18),
            true,
            true,
            ["rpg", "cloud-save", "open-world"]),

        new Game(
            Guid.Parse("db1b02bc-6573-4cc0-a6e3-063f8e04e818"),
            "Packet Raiders",
            "Puzzle",
            "Telco Games",
            19.99m,
            4.4m,
            new DateOnly(2023, 10, 9),
            true,
            false,
            ["networking", "puzzle", "offline"]),

        new Game(
            Guid.Parse("60d60f69-8a61-4ebf-a4d5-dc7a8f5a4db2"),
            "Kubernetes Kart",
            "Racing",
            "Cluster Labs",
            34.99m,
            4.1m,
            new DateOnly(2025, 2, 21),
            false,
            false,
            ["racing", "multiplayer", "chaos"]),

        new Game(
            Guid.Parse("9b8aa4d8-7d47-46df-91b3-61a29d05ff43"),
            "Lucene Legends",
            "RPG",
            "Index Interactive",
            44.99m,
            4.6m,
            new DateOnly(2025, 8, 7),
            true,
            false,
            ["rpg", "search", "single-player"])
    ];

    public IReadOnlyList<Game> All() => SeedGames;

    public Game? Find(Guid id) => SeedGames.SingleOrDefault(game => game.Id == id);
}
