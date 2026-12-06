using Microsoft.EntityFrameworkCore;
using TwitterClone.Application.Abstractions.Persistence;
using TwitterClone.Domain.Tweets;
using TwitterClone.Infrastructure.Persistence.Mongo;

namespace TwitterClone.Infrastructure.Persistence.Repositories;

internal sealed class LikeRepository(TweetsDbContext db) : ILikeRepository
{
    public Task<Like?> GetAsync(Guid tweetId, Guid userId, CancellationToken ct = default) =>
        db.Likes.FirstOrDefaultAsync(l => l.TweetId == tweetId && l.UserId == userId, ct);

    public async Task<IReadOnlySet<Guid>> GetLikedTweetIdsAsync(Guid userId, IReadOnlyCollection<Guid> tweetIds, CancellationToken ct = default)
    {
        var ids = tweetIds.ToList();
        var liked = await db.Likes
            .Where(l => l.UserId == userId && ids.Contains(l.TweetId))
            .Select(l => l.TweetId)
            .ToListAsync(ct);
        return liked.ToHashSet();
    }

    public async Task<IReadOnlyList<Like>> GetByTweetAsync(Guid tweetId, CancellationToken ct = default) =>
        await db.Likes.Where(l => l.TweetId == tweetId).ToListAsync(ct);

    public void Add(Like like) => db.Likes.Add(like);
    public void Remove(Like like) => db.Likes.Remove(like);
    public void RemoveRange(IEnumerable<Like> likes) => db.Likes.RemoveRange(likes);
}
