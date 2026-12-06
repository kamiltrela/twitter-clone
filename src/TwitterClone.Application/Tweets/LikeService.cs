using TwitterClone.Application.Abstractions.Persistence;
using TwitterClone.Application.Common;
using TwitterClone.Domain.Tweets;

namespace TwitterClone.Application.Tweets;

public interface ILikeService
{
    Task<Result<TweetDto>> LikeAsync(Guid tweetId, Guid userId, CancellationToken ct = default);
    Task<Result<TweetDto>> UnlikeAsync(Guid tweetId, Guid userId, CancellationToken ct = default);
}

/// <summary>Like and unlike are idempotent and return the tweet's new state.</summary>
public sealed class LikeService(
    ITweetRepository tweets,
    ILikeRepository likes,
    ITweetPageAssembler assembler,
    IUnitOfWork unitOfWork,
    TimeProvider clock) : ILikeService
{
    public async Task<Result<TweetDto>> LikeAsync(Guid tweetId, Guid userId, CancellationToken ct = default)
    {
        var tweet = await tweets.GetByIdAsync(tweetId, ct);
        if (tweet is null) return Error.NotFound("Tweet not found.");

        if (await likes.GetAsync(tweetId, userId, ct) is null)
        {
            likes.Add(Like.Create(tweetId, userId, clock.GetUtcNow().UtcDateTime));
            tweet.RegisterLike();
            await unitOfWork.SaveChangesAsync(ct);
        }
        return (await assembler.ToDtosAsync([tweet], userId, ct))[0];
    }

    public async Task<Result<TweetDto>> UnlikeAsync(Guid tweetId, Guid userId, CancellationToken ct = default)
    {
        var tweet = await tweets.GetByIdAsync(tweetId, ct);
        if (tweet is null) return Error.NotFound("Tweet not found.");

        if (await likes.GetAsync(tweetId, userId, ct) is { } like)
        {
            likes.Remove(like);
            tweet.RegisterUnlike();
            await unitOfWork.SaveChangesAsync(ct);
        }
        return (await assembler.ToDtosAsync([tweet], userId, ct))[0];
    }
}
