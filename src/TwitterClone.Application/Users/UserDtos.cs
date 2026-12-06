using TwitterClone.Domain.Users;

namespace TwitterClone.Application.Users;

public sealed record UserSummaryDto(Guid Id, string Username, string DisplayName)
{
    public static UserSummaryDto From(User u) => new(u.Id, u.Username, u.DisplayName);
}

public sealed record UserProfileDto(
    Guid Id,
    string Username,
    string DisplayName,
    string Bio,
    DateTime CreatedAt,
    int FollowersCount,
    int FollowingCount,
    bool IsFollowedByMe,
    bool IsMe);

public sealed record UpdateProfileRequest(string DisplayName, string? Bio);
