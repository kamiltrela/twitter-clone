using TwitterClone.Domain.Tweets;

namespace TwitterClone.Application.Abstractions.Persistence;

public interface ILikeRepository
{
    Task<Like?> GetAsync(Guid tweetId, Guid userId, CancellationToken ct = default);
    Task<IReadOnlySet<Guid>> GetLikedTweetIdsAsync(Guid userId, IReadOnlyCollection<Guid> tweetIds, CancellationToken ct = default);
    Task<IReadOnlyList<Like>> GetByTweetAsync(Guid tweetId, CancellationToken ct = default);
    void Add(Like like);
    void Remove(Like like);
    void RemoveRange(IEnumerable<Like> likes);
}
