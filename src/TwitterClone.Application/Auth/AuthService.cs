using TwitterClone.Application.Abstractions.Persistence;
using TwitterClone.Application.Abstractions.Security;
using TwitterClone.Application.Common;
using TwitterClone.Application.Users;
using TwitterClone.Domain.Common;
using TwitterClone.Domain.Users;

namespace TwitterClone.Application.Auth;

public interface IAuthService
{
    Task<Result<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken ct = default);
    Task<Result<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken ct = default);
}

public sealed class AuthService(
    IUserRepository users,
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher,
    ITokenService tokens,
    TimeProvider clock) : IAuthService
{
    public const int MinPasswordLength = 8;

    public async Task<Result<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(request.Password) || request.Password.Length < MinPasswordLength)
            return Error.Validation($"Password must be at least {MinPasswordLength} characters.");

        User user;
        try
        {
            user = User.Create(request.Username, request.Email, request.DisplayName, clock.GetUtcNow().UtcDateTime);
        }
        catch (DomainException ex)
        {
            return Error.Validation(ex.Message);
        }

        if (await users.UsernameExistsAsync(user.Username, ct))
            return Error.Conflict("That username is taken.");
        if (await users.EmailExistsAsync(user.Email, ct))
            return Error.Conflict("An account with that email already exists.");

        user.SetPasswordHash(passwordHasher.Hash(user, request.Password));
        users.Add(user);
        await unitOfWork.SaveChangesAsync(ct);

        return Issue(user);
    }

    public async Task<Result<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var key = request.UsernameOrEmail?.Trim() ?? string.Empty;
        var user = key.Contains('@')
            ? await users.GetByEmailAsync(key.ToLowerInvariant(), ct)
            : await users.GetByUsernameAsync(key, ct);

        if (user is null || !passwordHasher.Verify(user, request.Password ?? string.Empty))
            return Error.Unauthorized("Wrong username or password.");

        return Issue(user);
    }

    private AuthResponse Issue(User user)
    {
        var token = tokens.CreateToken(user);
        return new AuthResponse(token.Token, token.ExpiresAt, UserSummaryDto.From(user));
    }
}
