using TwitterClone.Application.Abstractions.Persistence;
using TwitterClone.Application.Common;
using TwitterClone.Domain.Common;
using TwitterClone.Domain.Tweets;

namespace TwitterClone.Application.Tweets;

public interface ITweetService
{
    Task<Result<TweetDto>> PostAsync(Guid authorId, PostTweetRequest request, CancellationToken ct = default);
    Task<Result<TweetDto>> GetAsync(Guid tweetId, Guid? viewerId, CancellationToken ct = default);
    Task<Result> DeleteAsync(Guid tweetId, Guid requesterId, CancellationToken ct = default);
    Task<Result<CursorPage<TweetDto>>> GetByUserAsync(string username, Guid? viewerId, string? cursor, int? pageSize, CancellationToken ct = default);
}

public sealed class TweetService(
    IUserRepository users,
    ITweetRepository tweets,
    ILikeRepository likes,
    ITweetPageAssembler assembler,
    IUnitOfWork unitOfWork,
    TimeProvider clock) : ITweetService
{
    public async Task<Result<TweetDto>> PostAsync(Guid authorId, PostTweetRequest request, CancellationToken ct = default)
    {
        var author = await users.GetByIdAsync(authorId, ct);
        if (author is null) return Error.Unauthorized("Unknown user.");

        Tweet tweet;
        try
        {
            tweet = Tweet.Create(author.Id, author.Username, author.DisplayName, request.Content, clock.GetUtcNow().UtcDateTime);
        }
        catch (DomainException ex)
        {
            return Error.Validation(ex.Message);
        }

        tweets.Add(tweet);
        await unitOfWork.SaveChangesAsync(ct);
        return (await assembler.ToDtosAsync([tweet], authorId, ct))[0];
    }

    public async Task<Result<TweetDto>> GetAsync(Guid tweetId, Guid? viewerId, CancellationToken ct = default)
    {
        var tweet = await tweets.GetByIdAsync(tweetId, ct);
        if (tweet is null) return Error.NotFound("Tweet not found.");
        return (await assembler.ToDtosAsync([tweet], viewerId, ct))[0];
    }

    public async Task<Result> DeleteAsync(Guid tweetId, Guid requesterId, CancellationToken ct = default)
    {
        var tweet = await tweets.GetByIdAsync(tweetId, ct);
        if (tweet is null) return Error.NotFound("Tweet not found.");
        if (!tweet.IsAuthoredBy(requesterId)) return Error.Forbidden("You can only delete your own tweets.");

        likes.RemoveRange(await likes.GetByTweetAsync(tweetId, ct));
        tweets.Remove(tweet);
        await unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result<CursorPage<TweetDto>>> GetByUserAsync(string username, Guid? viewerId, string? cursor, int? pageSize, CancellationToken ct = default)
    {
        var user = await users.GetByUsernameAsync(username, ct);
        if (user is null) return Error.NotFound("User not found.");

        var size = Cursor.ClampPageSize(pageSize);
        var items = await tweets.GetByAuthorsAsync([user.Id], Cursor.Decode(cursor), size + 1, ct);
        return await assembler.ToPageAsync(items, size, viewerId, ct);
    }
}
