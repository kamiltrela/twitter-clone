using TwitterClone.Domain.Common;

namespace TwitterClone.Domain.Tweets;

/// <summary>
/// A post. Stored as a document (MongoDB). Author name fields are a snapshot
/// taken at posting time, because the document store cannot join to users.
/// </summary>
public sealed class Tweet
{
    public const int MaxLength = 280;

    public Guid Id { get; private set; }
    public Guid AuthorId { get; private set; }
    public string AuthorUsername { get; private set; } = null!;
    public string AuthorDisplayName { get; private set; } = null!;
    public string Content { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }
    public int LikeCount { get; private set; }

    private Tweet() { } // EF Core

    public static Tweet Create(Guid authorId, string authorUsername, string authorDisplayName, string content, DateTime createdAtUtc) =>
        new()
        {
            Id = Guid.NewGuid(),
            AuthorId = authorId,
            AuthorUsername = authorUsername,
            AuthorDisplayName = authorDisplayName,
            Content = Guard.NotBlank(content, "Tweet", MaxLength),
            CreatedAt = createdAtUtc,
        };

    public bool IsAuthoredBy(Guid userId) => AuthorId == userId;

    public void RegisterLike() => LikeCount++;

    public void RegisterUnlike()
    {
        if (LikeCount > 0) LikeCount--;
    }
}
