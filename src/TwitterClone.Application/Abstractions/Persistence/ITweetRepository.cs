using TwitterClone.Domain.Tweets;

namespace TwitterClone.Application.Abstractions.Persistence;

public interface ITweetRepository
{
    Task<Tweet?> GetByIdAsync(Guid id, CancellationToken ct = default);

    /// <summary>Newest first, by any of <paramref name="authorIds"/>, created strictly before <paramref name="before"/> when given.</summary>
    Task<IReadOnlyList<Tweet>> GetByAuthorsAsync(IReadOnlyCollection<Guid> authorIds, DateTime? before, int take, CancellationToken ct = default);

    void Add(Tweet tweet);
    void Remove(Tweet tweet);
}
