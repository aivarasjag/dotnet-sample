using MinimalSample.Application.Games;
using MinimalSample.Application.Orders;
using MinimalSample.Infrastructure;

var checks = new List<(string Name, Action Run)>
{
    ("Gold quote excludes pre-order games from loyalty discount", GoldQuoteExcludesPreOrders),
    ("Catalog search supports comma-separated tag filtering", CatalogSearchSupportsTags)
};

var failures = 0;

foreach (var check in checks)
{
    try
    {
        check.Run();
        Console.WriteLine($"PASS {check.Name}");
    }
    catch (Exception ex)
    {
        failures++;
        Console.WriteLine($"FAIL {check.Name}");
        Console.WriteLine($"     {ex.Message}");
    }
}

if (failures > 0)
{
    Console.WriteLine();
    Console.WriteLine($"{failures} practice check(s) failed.");
    Environment.ExitCode = 1;
}
else
{
    Console.WriteLine();
    Console.WriteLine("All practice checks pass.");
}

static void GoldQuoteExcludesPreOrders()
{
    var catalog = new InMemoryGameCatalog();
    var service = new OrderQuoteService(catalog);

    var releasedGame = Guid.Parse("a6ef57f2-a1f5-4f4b-8d1d-fbd7f5b35731");
    var preOrderGame = Guid.Parse("301f1a0a-16c5-4a55-92b5-a2338c7108df");

    var result = service.Calculate(new OrderQuoteRequest(
        "customer-42",
        LoyaltyTier.Gold,
        [
            new OrderLineRequest(releasedGame, 1),
            new OrderLineRequest(preOrderGame, 1)
        ]));

    AssertEqual(99.98m, result.Subtotal, "Subtotal");
    AssertEqual(4.00m, result.Discount, "Discount");
    AssertEqual(95.98m, result.Total, "Total");
}

static void CatalogSearchSupportsTags()
{
    var service = new GameSearchService(new InMemoryGameCatalog());

    var result = service.Search(new GameSearchRequest(
        Query: null,
        Genre: null,
        Tags: "rpg,search",
        AvailableOnly: true,
        Sort: "rating",
        Page: 1,
        PageSize: 10));

    AssertEqual(1, result.Total, "Total");
    AssertEqual("Lucene Legends", result.Items.Single().Title, "Matched title");
}

static void AssertEqual<T>(T expected, T actual, string name)
{
    if (!EqualityComparer<T>.Default.Equals(expected, actual))
    {
        throw new InvalidOperationException($"{name}: expected {expected}, actual {actual}");
    }
}
