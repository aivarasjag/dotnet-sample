using MinimalSample.Domain;

namespace MinimalSample.Application.Abstractions;

public interface IGameCatalog
{
    IReadOnlyList<Game> All();

    Game? Find(Guid id);
}
