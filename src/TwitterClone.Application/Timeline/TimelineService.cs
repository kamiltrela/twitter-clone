using TwitterClone.Application.Abstractions.Persistence;
using TwitterClone.Application.Common;
using TwitterClone.Application.Tweets;

namespace TwitterClone.Application.Timeline;

public interface ITimelineService
{
    Task<Result<CursorPage<TweetDto>>> GetHomeAsync(Guid userId, string? cursor, int? pageSize, CancellationToken ct = default);
}

/// <summary>
/// Home timeline built on read ("fan-out on read"): the follow graph comes from SQLite,
/// then tweets by those authors (and the user) come from MongoDB, newest first.
/// </summary>
public sealed class TimelineService(
    IFollowRepository follows,
    ITweetRepository tweets,
    ITweetPageAssembler assembler) : ITimelineService
{
    public async Task<Result<CursorPage<TweetDto>>> GetHomeAsync(Guid userId, string? cursor, int? pageSize, CancellationToken ct = default)
    {
        var authorIds = new HashSet<Guid>(await follows.GetFolloweeIdsAsync(userId, ct)) { userId };
        var size = Cursor.ClampPageSize(pageSize);
        var items = await tweets.GetByAuthorsAsync(authorIds, Cursor.Decode(cursor), size + 1, ct);
        return await assembler.ToPageAsync(items, size, userId, ct);
    }
}
