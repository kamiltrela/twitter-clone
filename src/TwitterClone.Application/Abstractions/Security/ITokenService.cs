using TwitterClone.Domain.Users;

namespace TwitterClone.Application.Abstractions.Security;

public sealed record AccessToken(string Token, DateTime ExpiresAt);

public interface ITokenService
{
    AccessToken CreateToken(User user);
}
