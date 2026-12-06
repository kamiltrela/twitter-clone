using TwitterClone.Domain.Common;

namespace TwitterClone.Domain.Users;

/// <summary>A directed edge in the social graph: Follower follows Followee.</summary>
public sealed class Follow
{
    public Guid FollowerId { get; private set; }
    public Guid FolloweeId { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private Follow() { } // EF Core

    public static Follow Create(Guid followerId, Guid followeeId, DateTime createdAtUtc)
    {
        if (followerId == followeeId)
            throw new DomainException("You cannot follow yourself.");
        return new Follow { FollowerId = followerId, FolloweeId = followeeId, CreatedAt = createdAtUtc };
    }
}
