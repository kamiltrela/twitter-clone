using TwitterClone.Application.Abstractions.Persistence;
using TwitterClone.Application.Abstractions.Security;
using TwitterClone.Domain.Tweets;
using TwitterClone.Domain.Users;

namespace TwitterClone.Application.Tests.Fakes;

/// <summary>Hand-written in-memory implementations of the Application ports.</summary>
public sealed class InMemoryStore : IUserRepository, IFollowRepository, ITweetRepository, ILikeRepository, IUnitOfWork
{
    public List<User> Users { get; } = [];
    public List<Follow> Follows { get; } = [];
    public List<Tweet> Tweets { get; } = [];
    public List<Like> Likes { get; } = [];
    public int SaveCount { get; private set; }

    // Users
    public Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default) => Task.FromResult(Users.FirstOrDefault(u => u.Id == id));
    public Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default) =>
        Task.FromResult(Users.FirstOrDefault(u => string.Equals(u.Username, username, StringComparison.OrdinalIgnoreCase)));
    public Task<User?> GetByEmailAsync(string email, CancellationToken ct = default) =>
        Task.FromResult(Users.FirstOrDefault(u => string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase)));
    public async Task<bool> UsernameExistsAsync(string username, CancellationToken ct = default) => await GetByUsernameAsync(username, ct) is not null;
    public async Task<bool> EmailExistsAsync(string email, CancellationToken ct = default) => await GetByEmailAsync(email, ct) is not null;
    public void Add(User user) => Users.Add(user);

    // Follows
    public Task<Follow?> GetAsync(Guid followerId, Guid followeeId, CancellationToken ct = default) =>
        Task.FromResult(Follows.FirstOrDefault(f => f.FollowerId == followerId && f.FolloweeId == followeeId));
    public Task<IReadOnlyList<Guid>> GetFolloweeIdsAsync(Guid followerId, CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<Guid>>(Follows.Where(f => f.FollowerId == followerId).Select(f => f.FolloweeId).ToList());
    public Task<int> CountFollowersAsync(Guid userId, CancellationToken ct = default) => Task.FromResult(Follows.Count(f => f.FolloweeId == userId));
    public Task<int> CountFollowingAsync(Guid userId, CancellationToken ct = default) => Task.FromResult(Follows.Count(f => f.FollowerId == userId));
    public void Add(Follow follow) => Follows.Add(follow);
    public void Remove(Follow follow) => Follows.Remove(follow);

    // Tweets
    Task<Tweet?> ITweetRepository.GetByIdAsync(Guid id, CancellationToken ct) => Task.FromResult(Tweets.FirstOrDefault(t => t.Id == id));
    public Task<IReadOnlyList<Tweet>> GetByAuthorsAsync(IReadOnlyCollection<Guid> authorIds, DateTime? before, int take, CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<Tweet>>(Tweets
            .Where(t => authorIds.Contains(t.AuthorId) && (before == null || t.CreatedAt < before))
            .OrderByDescending(t => t.CreatedAt).Take(take).ToList());
    public void Add(Tweet tweet) => Tweets.Add(tweet);
    public void Remove(Tweet tweet) => Tweets.Remove(tweet);

    // Likes
    public Task<Like?> GetAsync(Guid tweetId, Guid userId) => Task.FromResult(Likes.FirstOrDefault(l => l.TweetId == tweetId && l.UserId == userId));
    Task<Like?> ILikeRepository.GetAsync(Guid tweetId, Guid userId, CancellationToken ct) => GetAsync(tweetId, userId);
    public Task<IReadOnlySet<Guid>> GetLikedTweetIdsAsync(Guid userId, IReadOnlyCollection<Guid> tweetIds, CancellationToken ct = default) =>
        Task.FromResult<IReadOnlySet<Guid>>(Likes.Where(l => l.UserId == userId && tweetIds.Contains(l.TweetId)).Select(l => l.TweetId).ToHashSet());
    public Task<IReadOnlyList<Like>> GetByTweetAsync(Guid tweetId, CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<Like>>(Likes.Where(l => l.TweetId == tweetId).ToList());
    public void Add(Like like) => Likes.Add(like);
    public void Remove(Like like) => Likes.Remove(like);
    public void RemoveRange(IEnumerable<Like> likes) { foreach (var l in likes.ToList()) Likes.Remove(l); }

    public Task SaveChangesAsync(CancellationToken ct = default) { SaveCount++; return Task.CompletedTask; }
}

public sealed class FakePasswordHasher : IPasswordHasher
{
    public string Hash(User user, string password) => "hashed:" + password;
    public bool Verify(User user, string password) => user.PasswordHash == "hashed:" + password;
}

public sealed class FakeTokenService : ITokenService
{
    public AccessToken CreateToken(User user) => new("token-" + user.Username, DateTime.UtcNow.AddHours(1));
}

/// <summary>A clock that moves one second forward each time it is read, so items get distinct timestamps.</summary>
public sealed class SteppingClock : TimeProvider
{
    private DateTimeOffset _now = new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);
    public override DateTimeOffset GetUtcNow() => _now = _now.AddSeconds(1);
}
