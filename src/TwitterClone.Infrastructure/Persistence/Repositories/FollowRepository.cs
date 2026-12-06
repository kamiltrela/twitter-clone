using Microsoft.EntityFrameworkCore;
using TwitterClone.Application.Abstractions.Persistence;
using TwitterClone.Domain.Users;
using TwitterClone.Infrastructure.Persistence.Sqlite;

namespace TwitterClone.Infrastructure.Persistence.Repositories;

internal sealed class FollowRepository(SocialGraphDbContext db) : IFollowRepository
{
    public Task<Follow?> GetAsync(Guid followerId, Guid followeeId, CancellationToken ct = default) =>
        db.Follows.FirstOrDefaultAsync(f => f.FollowerId == followerId && f.FolloweeId == followeeId, ct);

    public async Task<IReadOnlyList<Guid>> GetFolloweeIdsAsync(Guid followerId, CancellationToken ct = default) =>
        await db.Follows.Where(f => f.FollowerId == followerId).Select(f => f.FolloweeId).ToListAsync(ct);

    public Task<int> CountFollowersAsync(Guid userId, CancellationToken ct = default) =>
        db.Follows.CountAsync(f => f.FolloweeId == userId, ct);

    public Task<int> CountFollowingAsync(Guid userId, CancellationToken ct = default) =>
        db.Follows.CountAsync(f => f.FollowerId == userId, ct);

    public void Add(Follow follow) => db.Follows.Add(follow);
    public void Remove(Follow follow) => db.Follows.Remove(follow);
}
