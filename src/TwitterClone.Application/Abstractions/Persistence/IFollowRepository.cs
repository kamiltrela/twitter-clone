using TwitterClone.Domain.Users;

namespace TwitterClone.Application.Abstractions.Persistence;

public interface IFollowRepository
{
    Task<Follow?> GetAsync(Guid followerId, Guid followeeId, CancellationToken ct = default);
    Task<IReadOnlyList<Guid>> GetFolloweeIdsAsync(Guid followerId, CancellationToken ct = default);
    Task<int> CountFollowersAsync(Guid userId, CancellationToken ct = default);
    Task<int> CountFollowingAsync(Guid userId, CancellationToken ct = default);
    void Add(Follow follow);
    void Remove(Follow follow);
}
