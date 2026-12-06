using TwitterClone.Application.Abstractions.Persistence;
using TwitterClone.Application.Common;
using TwitterClone.Domain.Tweets;

namespace TwitterClone.Application.Tweets;

/// <summary>Turns tweet entities into DTOs, adding the viewer's like state in one query.</summary>
public interface ITweetPageAssembler
{
    Task<IReadOnlyList<TweetDto>> ToDtosAsync(IReadOnlyList<Tweet> tweets, Guid? viewerId, CancellationToken ct = default);
    Task<CursorPage<TweetDto>> ToPageAsync(IReadOnlyList<Tweet> tweets, int pageSize, Guid? viewerId, CancellationToken ct = default);
}

public sealed class TweetPageAssembler(ILikeRepository likes) : ITweetPageAssembler
{
    public async Task<IReadOnlyList<TweetDto>> ToDtosAsync(IReadOnlyList<Tweet> tweets, Guid? viewerId, CancellationToken ct = default)
    {
        IReadOnlySet<Guid> liked = viewerId is { } v && tweets.Count > 0
            ? await likes.GetLikedTweetIdsAsync(v, tweets.Select(t => t.Id).ToList(), ct)
            : new HashSet<Guid>();

        return tweets
            .Select(t => new TweetDto(t.Id, t.AuthorId, t.AuthorUsername, t.AuthorDisplayName, t.Content,
                t.CreatedAt, t.LikeCount, liked.Contains(t.Id)))
            .ToList();
    }

    /// <param name="tweets">Up to pageSize + 1 items; the extra one only signals that another page exists.</param>
    public async Task<CursorPage<TweetDto>> ToPageAsync(IReadOnlyList<Tweet> tweets, int pageSize, Guid? viewerId, CancellationToken ct = default)
    {
        var hasMore = tweets.Count > pageSize;
        var page = hasMore ? tweets.Take(pageSize).ToList() : tweets;
        var dtos = await ToDtosAsync(page, viewerId, ct);
        return new CursorPage<TweetDto>(dtos, hasMore ? Cursor.Encode(page[^1].CreatedAt) : null);
    }
}
