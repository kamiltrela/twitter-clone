namespace TwitterClone.Domain.Tweets;

/// <summary>A user's like of a tweet. Stored as a document (MongoDB).</summary>
public sealed class Like
{
    public Guid Id { get; private set; }
    public Guid TweetId { get; private set; }
    public Guid UserId { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private Like() { } // EF Core

    public static Like Create(Guid tweetId, Guid userId, DateTime createdAtUtc) =>
        new() { Id = Guid.NewGuid(), TweetId = tweetId, UserId = userId, CreatedAt = createdAtUtc };
}
