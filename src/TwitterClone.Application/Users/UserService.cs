using TwitterClone.Application.Abstractions.Persistence;
using TwitterClone.Application.Common;
using TwitterClone.Domain.Common;
using TwitterClone.Domain.Users;

namespace TwitterClone.Application.Users;

public interface IUserService
{
    Task<Result<UserProfileDto>> GetProfileAsync(string username, Guid? viewerId, CancellationToken ct = default);
    Task<Result<UserProfileDto>> UpdateProfileAsync(Guid userId, UpdateProfileRequest request, CancellationToken ct = default);
}

public sealed class UserService(IUserRepository users, IFollowRepository follows, IUnitOfWork unitOfWork) : IUserService
{
    public async Task<Result<UserProfileDto>> GetProfileAsync(string username, Guid? viewerId, CancellationToken ct = default)
    {
        var user = await users.GetByUsernameAsync(username, ct);
        return user is null ? Error.NotFound("User not found.") : await ToProfileAsync(user, viewerId, ct);
    }

    public async Task<Result<UserProfileDto>> UpdateProfileAsync(Guid userId, UpdateProfileRequest request, CancellationToken ct = default)
    {
        var user = await users.GetByIdAsync(userId, ct);
        if (user is null) return Error.NotFound("User not found.");
        try
        {
            user.UpdateProfile(request.DisplayName, request.Bio);
        }
        catch (DomainException ex)
        {
            return Error.Validation(ex.Message);
        }
        await unitOfWork.SaveChangesAsync(ct);
        return await ToProfileAsync(user, userId, ct);
    }

    private async Task<UserProfileDto> ToProfileAsync(User user, Guid? viewerId, CancellationToken ct)
    {
        var followers = await follows.CountFollowersAsync(user.Id, ct);
        var following = await follows.CountFollowingAsync(user.Id, ct);
        var isMe = viewerId == user.Id;
        var followedByMe = viewerId is { } v && !isMe && await follows.GetAsync(v, user.Id, ct) is not null;
        return new UserProfileDto(user.Id, user.Username, user.DisplayName, user.Bio, user.CreatedAt,
            followers, following, followedByMe, isMe);
    }
}
