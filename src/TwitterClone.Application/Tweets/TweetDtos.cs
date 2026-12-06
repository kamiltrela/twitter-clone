namespace TwitterClone.Application.Tweets;

public sealed record PostTweetRequest(string Content);

public sealed record TweetDto(
    Guid Id,
    Guid AuthorId,
    string AuthorUsername,
    string AuthorDisplayName,
    string Content,
    DateTime CreatedAt,
    int LikeCount,
    bool LikedByMe);
