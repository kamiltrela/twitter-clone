using TwitterClone.Application.Abstractions.Persistence;
using TwitterClone.Application.Common;
using TwitterClone.Domain.Common;
using TwitterClone.Domain.Users;

namespace TwitterClone.Application.Users;

public interface IFollowService
{
    Task<Result> FollowAsync(Guid followerId, string followeeUsername, CancellationToken ct = default);
    Task<Result> UnfollowAsync(Guid followerId, string followeeUsername, CancellationToken ct = default);
}

/// <summary>Follow and unfollow are idempotent: repeating either succeeds without changes.</summary>
public sealed class FollowService(
    IUserRepository users,
    IFollowRepository follows,
    IUnitOfWork unitOfWork,
    TimeProvider clock) : IFollowService
{
    public async Task<Result> FollowAsync(Guid followerId, string followeeUsername, CancellationToken ct = default)
    {
        var followee = await users.GetByUsernameAsync(followeeUsername, ct);
        if (followee is null) return Error.NotFound("User not found.");
        if (await follows.GetAsync(followerId, followee.Id, ct) is not null) return Result.Success();

        try
        {
            follows.Add(Follow.Create(followerId, followee.Id, clock.GetUtcNow().UtcDateTime));
        }
        catch (DomainException ex)
        {
            return Error.Validation(ex.Message);
        }
        await unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> UnfollowAsync(Guid followerId, string followeeUsername, CancellationToken ct = default)
    {
        var followee = await users.GetByUsernameAsync(followeeUsername, ct);
        if (followee is null) return Error.NotFound("User not found.");

        var follow = await follows.GetAsync(followerId, followee.Id, ct);
        if (follow is null) return Result.Success();

        follows.Remove(follow);
        await unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }
}
