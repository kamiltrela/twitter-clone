using TwitterClone.Application.Auth;
using TwitterClone.Application.Tests.Fakes;
using TwitterClone.Application.Timeline;
using TwitterClone.Application.Tweets;
using TwitterClone.Application.Users;

namespace TwitterClone.Application.Tests;

/// <summary>Wires the real Application services to in-memory fakes.</summary>
public sealed class TestApp
{
    public InMemoryStore Store { get; } = new();
    public TimeProvider Clock { get; } = new SteppingClock();

    public IAuthService Auth => new AuthService(Store, Store, new FakePasswordHasher(), new FakeTokenService(), Clock);
    public IUserService Users => new UserService(Store, Store, Store);
    public IFollowService Follows => new FollowService(Store, Store, Store, Clock);
    public ITweetService Tweets => new TweetService(Store, Store, Store, Assembler, Store, Clock);
    public ILikeService Likes => new LikeService(Store, Store, Assembler, Store, Clock);
    public ITimelineService Timeline => new TimelineService(Store, Store, Assembler);
    private TweetPageAssembler Assembler => new(Store);

    public async Task<Guid> RegisterAsync(string username)
    {
        var result = await Auth.RegisterAsync(new RegisterRequest(username, $"{username}@example.com", username, "password123"));
        return result.Value.User.Id;
    }
}
