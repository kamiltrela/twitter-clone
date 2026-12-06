using Microsoft.EntityFrameworkCore;
using TwitterClone.Application.Abstractions.Persistence;
using TwitterClone.Domain.Tweets;
using TwitterClone.Infrastructure.Persistence.Mongo;

namespace TwitterClone.Infrastructure.Persistence.Repositories;

internal sealed class TweetRepository(TweetsDbContext db) : ITweetRepository
{
    public Task<Tweet?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        db.Tweets.FirstOrDefaultAsync(t => t.Id == id, ct);

    public async Task<IReadOnlyList<Tweet>> GetByAuthorsAsync(IReadOnlyCollection<Guid> authorIds, DateTime? before, int take, CancellationToken ct = default)
    {
        var ids = authorIds.ToList();
        var query = db.Tweets.Where(t => ids.Contains(t.AuthorId));
        if (before is { } b) query = query.Where(t => t.CreatedAt < b);
        return await query.OrderByDescending(t => t.CreatedAt).Take(take).ToListAsync(ct);
    }

    public void Add(Tweet tweet) => db.Tweets.Add(tweet);
    public void Remove(Tweet tweet) => db.Tweets.Remove(tweet);
}
